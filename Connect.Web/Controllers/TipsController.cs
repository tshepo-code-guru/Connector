using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class TipsController(ApiClient api) : ConnectController(api)
{
    public record SendTipRequest(int HostUserId, int TokensAmount, int? SessionId, string? Message);

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendTipRequest request)
    {
        var result = await Api.SendTipAsync(
            request.HostUserId, request.TokensAmount, request.SessionId, request.Message);

        if (result.Success)
            return Ok(new { message = result.Data?.Message, newBalance = result.Data?.NewBalance });

        return BadRequest(new { error = result.Error });
    }
}
