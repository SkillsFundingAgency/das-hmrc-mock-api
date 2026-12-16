using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.GrantScope;

namespace SFA.DAS.HmrcMock.Web.Controllers;

[Route("api/[controller]")]
public class GrantScopeController : Controller
{
    [HttpGet("{authId}")]
    public IActionResult Show([FromRoute] string authId, [FromServices] IGetGrantScopeSignInRedirectHandler handler)
    {
        return Redirect(handler.Handle(authId));
    }
}
