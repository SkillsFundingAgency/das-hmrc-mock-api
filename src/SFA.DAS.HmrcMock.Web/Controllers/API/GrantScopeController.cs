using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.GrantScope;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("oauth/[controller]")]
[ApiController]
public class GrantScopeController : Controller
{
    [HttpGet]
    public async Task<IActionResult> Show(
        [FromQuery(Name = "auth_id")] string authId,
        [FromServices] IShowGrantScopeHandler handler)
    {
        var result = await handler.HandleAsync(authId);
        return result.ToActionResult(uri => Redirect(uri));
    }

    [HttpGet("cancel")]
    public async Task<IActionResult> Cancel(string authId, [FromServices] ICancelGrantScopeHandler handler)
    {
        var result = await handler.HandleAsync(authId);
        return result.ToActionResult(uri => Redirect(uri));
    }

    [HttpPost]
    public async Task<IActionResult> GrantScope(string authId, [FromServices] IGrantScopeHandler handler)
    {
        var result = await handler.HandleAsync(authId);
        return result.ToActionResult(uri => Redirect(uri));
    }
}
