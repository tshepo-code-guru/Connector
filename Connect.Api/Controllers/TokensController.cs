using System.Security.Claims;
using Connect.Core.Interfaces;
using Connect.Core.Models.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/tokens")]
public class TokensController(ITokenService tokenService) : ControllerBase
{
    private const int DefaultSiteId = 1;

    /// <summary>List all active token packages.</summary>
    [HttpGet("packages")]
    public async Task<IActionResult> GetPackages(CancellationToken ct)
    {
        var packages = await tokenService.GetPackagesAsync(DefaultSiteId, ct);
        return Ok(packages);
    }

    /// <summary>Initiate a token purchase. Returns PayFast form data.</summary>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost("purchase")]
    public async Task<IActionResult> Purchase([FromBody] InitiatePurchaseRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        try
        {
            var result = await tokenService.InitiatePurchaseAsync(userId.Value, request, ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// PayFast ITN (Instant Transaction Notification) webhook.
    /// PayFast POSTs here after a payment completes or fails.
    /// Must return HTTP 200 for PayFast to consider the notification delivered.
    /// </summary>
    [HttpPost("payfast/notify")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> PayFastNotify(
        [FromServices] Connect.Api.Services.Tokens.PayFastService payFastService,
        CancellationToken ct)
    {
        // Read raw form fields from the ITN POST body
        var itnData = Request.Form.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.ToString());

        var requestIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var isValid   = await payFastService.ValidateItnAsync(itnData, requestIp, ct);

        if (!isValid)
            return BadRequest();

        try
        {
            await tokenService.HandleItnAsync(itnData, ct);
        }
        catch (InvalidOperationException)
        {
            // Log and return 200 — PayFast retries on non-200, and we don't want retries
            // for records that don't exist or are already processed.
            return Ok();
        }

        return Ok();
    }

    /// <summary>PayFast redirects the user here after successful payment.</summary>
    [HttpGet("payfast/return")]
    public IActionResult PayFastReturn()
        => Ok(new { message = "Payment successful. Your tokens will appear in your wallet shortly." });

    /// <summary>PayFast redirects the user here if they cancel payment.</summary>
    [HttpGet("payfast/cancel")]
    public IActionResult PayFastCancel()
        => Ok(new { message = "Payment cancelled." });

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
