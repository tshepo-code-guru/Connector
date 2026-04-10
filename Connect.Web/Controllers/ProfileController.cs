using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class ProfileController(ApiClient api) : ConnectController(api)
{
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        var profile = await Api.GetProfileAsync();
        var photos  = await Api.GetPhotosAsync();
        ViewBag.Photos = photos.Data ?? [];
        return View(profile.Data);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDisplayName([FromBody] string displayName)
    {
        var result = await Api.UpdateDisplayNameAsync(displayName);
        return result.Success ? Ok() : BadRequest(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> SetAnonymous([FromBody] bool isAnonymous)
    {
        var result = await Api.SetAnonymousAsync(isAnonymous);
        return result.Success ? Ok() : BadRequest(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> UploadPhoto(IFormFile file, bool isProfilePhoto = false)
    {
        if (file is null) return BadRequest();
        await using var stream = file.OpenReadStream();
        var result = await Api.UploadPhotoAsync(stream, file.ContentType, isProfilePhoto);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpDelete]
    public async Task<IActionResult> DeletePhoto(int id)
    {
        var result = await Api.DeletePhotoAsync(id);
        return result.Success ? Ok() : BadRequest(result.Error);
    }
}
