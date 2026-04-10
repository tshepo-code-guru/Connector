using System.Text;
using Scalar.AspNetCore;
using Connect.Api.Services.Admin;
using Connect.Api.Services.Auth;
using Connect.Api.Services.Earnings;
using Connect.Api.Services.Onboarding;
using Connect.Api.Services.Sessions;
using Connect.Api.Services.Storage;
using Connect.Api.Services.Tokens;
using Connect.Api.Services.Video;
using Connect.Core.Interfaces;
using Connect.Data.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Data
builder.Services.AddConnectData(builder.Configuration);

// Auth config
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.Section));

// OAuth validators + AuthService
builder.Services.AddHttpClient();
builder.Services.AddScoped<GoogleTokenValidator>();
builder.Services.AddScoped<AppleTokenValidator>();
builder.Services.AddScoped<FacebookTokenValidator>();
builder.Services.AddScoped<IAuthService, AuthService>();

// JWT bearer
var jwtSection = builder.Configuration.GetSection($"{AuthOptions.Section}:Jwt");
var secret     = jwtSection["Secret"] ?? throw new InvalidOperationException("JWT secret not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        // Force the classic JwtSecurityTokenHandler — JsonWebTokenHandler
        // (new default in .NET 8+) can fail on tokens the old handler generates fine.
        o.UseSecurityTokenValidators = true;

        // Keep JWT claim names as-is (don't remap "role" → ClaimTypes.Role URL,
        // "sub" → ClaimTypes.NameIdentifier URL, etc.).
        // Our policy uses RequireClaim("role", "Admin") and controllers fall back
        // to FindFirstValue("sub") — both work correctly with raw claim names.
        o.MapInboundClaims = false;

        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSection["Issuer"],
            ValidAudience            = jwtSection["Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ClockSkew                = TimeSpan.FromMinutes(5)
        };
        o.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Console.WriteLine($"[JWT] AUTH FAILED: {ctx.Exception.GetType().Name}: {ctx.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });

// PayFast
builder.Services.Configure<PayFastOptions>(builder.Configuration.GetSection(PayFastOptions.Section));
builder.Services.AddScoped<PayFastService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Video + Sessions
builder.Services.Configure<DailyCoOptions>(builder.Configuration.GetSection(DailyCoOptions.Section));
builder.Services.AddScoped<IVideoService, DailyCoService>();
builder.Services.AddScoped<ISessionService, SessionService>();

// Storage + Onboarding
builder.Services.Configure<R2Options>(builder.Configuration.GetSection(R2Options.Section));
builder.Services.AddSingleton<IStorageService, R2StorageService>();
builder.Services.AddScoped<IOnboardingService, OnboardingService>();

// Admin
builder.Services.AddScoped<IAdminService, AdminService>();

// Earnings
builder.Services.AddScoped<IEarningsService, EarningsService>();

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("AdminOnly", p => p.RequireClaim("role", "Admin"));
});
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();  // raw JSON at /openapi/v1.json

    app.MapScalarApiReference(options =>
    {
        options.Title             = "Connect API";
        options.Theme             = ScalarTheme.DeepSpace;
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
        options.Authentication = new ScalarAuthenticationOptions
        {
            PreferredSecuritySchemes = ["Bearer"]
        };
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
