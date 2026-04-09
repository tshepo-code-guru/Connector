using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class OnboardingController(ApiClient api) : ConnectController(api)
{
    [HttpGet]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Complete([FromBody] OnboardingRequest request)
    {
        var result = await Api.CompleteOnboardingAsync(new
        {
            dateOfBirth  = request.DateOfBirth,
            gender       = request.Gender,
            ageVerified  = request.AgeVerified
        });

        return result.Success
            ? Json(new { success = true, redirect = "/" })
            : Json(new { success = false, error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> UploadPhoto(IFormFile file, bool isProfilePhoto = false)
    {
        if (file is null) return BadRequest();
        await using var stream = file.OpenReadStream();
        var result = await Api.UploadPhotoAsync(stream, file.ContentType, isProfilePhoto);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> ApplyHost([FromBody] HostApplyRequest request)
    {
        var result = await Api.ApplyForHostAsync(new
        {
            bio = request.Bio,
            tokenRatePerMinute = request.TokenRatePerMinute
        });
        return result.Success
            ? Json(new { success = true })
            : Json(new { success = false, error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> UploadId(IFormFile file)
    {
        if (file is null) return BadRequest();
        await using var stream = file.OpenReadStream();
        var result = await Api.UploadIdDocumentAsync(stream, file.ContentType);
        return result.Success ? Ok() : BadRequest(result.Error);
    }
}

public record OnboardingRequest(string DateOfBirth, int Gender, bool AgeVerified);
public record HostApplyRequest(string Bio, int TokenRatePerMinute);
