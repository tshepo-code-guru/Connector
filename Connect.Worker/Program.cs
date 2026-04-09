using Connect.Data.Extensions;
using Connect.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddConnectData(builder.Configuration);
builder.Services.AddHttpClient();   // used by RecordingCleanupWorker for Daily.co API
builder.Services.AddHostedService<TokenDrainWorker>();
builder.Services.AddHostedService<RecordingCleanupWorker>();

var host = builder.Build();
host.Run();
