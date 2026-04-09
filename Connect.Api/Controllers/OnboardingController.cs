using System.Security.Claims;
using Connect.Core.Interfaces;
using Connect.Core.Models.Onboarding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/onboarding")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class OnboardingController(IOnboardingService onboardingService) : ControllerBase
{
    private const long MaxImageBytes = 5 * 1024 * 1024;  // 5 MB
    private const long MaxDocBytes   = 10 * 1024 * 1024; // 10 MB

    /// <summary>Complete onboarding: set DOB, gender, and confirm age.</summary>
    [HttpPost("complete")]
    public async Task<IActionResult> Complete([FromBody] CompleteOnboardingRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await onboardingService.CompleteOnboardingAsync(userId.Value, request, ct);
            return Ok(new { message = "Onboarding complete." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>Upload a profile photo (max 5 MB, JPEG/PNG/WebP).</summary>
    [HttpPost("photos")]
    [RequestSizeLimit(MaxImageBytes)]
    public async Task<IActionResult> UploadPhoto(
        IFormFile file,
        [FromQuery] bool isProfilePhoto = false,
        CancellationToken ct = default)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        if (file is null || file.Length == 0)
            return BadRequest(new { error = "No file provided." });

        if (file.Length > MaxImageBytes)
            return BadRequest(new { error = "File exceeds 5 MB limit." });

        try
        {
            await using var stream = file.OpenReadStream();
            await onboardingService.UploadPhotoAsync(userId.Value, stream, file.ContentType, isProfilePhoto, ct);
            return Ok(new { message = "Photo uploaded and pending approval." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>Delete one of the caller's photos.</summary>
    [HttpDelete("photos/{photoId:int}")]
    public async Task<IActionResult> DeletePhoto(int photoId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await onboardingService.DeletePhotoAsync(userId.Value, photoId, ct);
            return Ok(new { message = "Photo deleted." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>Apply to become a host — sets role to Host (pending admin approval).</summary>
    [HttpPost("host/apply")]
    public async Task<IActionResult> ApplyForHost([FromBody] ApplyForHostRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await onboardingService.ApplyForHostAsync(userId.Value, request, ct);
            return Ok(new { message = "Host application submitted. An admin will review your account." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>Upload ID document for host verification (max 10 MB, JPEG/PNG/PDF).</summary>
    [HttpPost("host/id-document")]
    [RequestSizeLimit(MaxDocBytes)]
    public async Task<IActionResult> UploadIdDocument(IFormFile file, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        if (file is null || file.Length == 0)
            return BadRequest(new { error = "No file provided." });

        if (file.Length > MaxDocBytes)
            return BadRequest(new { error = "File exceeds 10 MB limit." });

        try
        {
            await using var stream = file.OpenReadStream();
            await onboardingService.UploadIdDocumentAsync(userId.Value, stream, file.ContentType, ct);
            return Ok(new { message = "ID document uploaded and pending review." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
