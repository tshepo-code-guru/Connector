using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class FollowsController(ApiClient api) : ConnectController(api)
{
    [HttpPost]
    public async Task<IActionResult> Follow(int hostId)
    {
        var result = await Api.FollowHostAsync(hostId);
        return result.Success ? Ok() : BadRequest(new { error = result.Error });
    }

    [HttpDelete]
    public async Task<IActionResult> Unfollow(int hostId)
    {
        var result = await Api.UnfollowHostAsync(hostId);
        return result.Success ? Ok() : BadRequest(new { error = result.Error });
    }
}
