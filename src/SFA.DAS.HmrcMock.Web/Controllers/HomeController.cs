using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.SignIn;
using SFA.DAS.HmrcMock.Web.Models;

namespace SFA.DAS.HmrcMock.Web.Controllers;

[Route("gg")]
public class HomeController : Controller
{
    [HttpGet]
    [Route("sign-in")]
    public IActionResult SignIn(
        [FromQuery(Name = "continue")] string? redirectUrl,
        [FromQuery] string? origin,
        [FromServices] IShowSignInHandler handler)
    {
        var page = handler.Handle(redirectUrl, origin);
        return View(new SigninViewModel { Continue = page.Continue, Origin = page.Origin });
    }

    [HttpPost]
    [Route("sign-in")]
    [SuppressMessage("RoslynSonarAnalyzer.Security", "S5146:Critical security vulnerability", Justification = "Stub code")]
    public async Task<IActionResult> SignIn(
        SigninViewModel userData,
        [FromServices] ISignInHandler handler)
    {
        if (!ModelState.IsValid)
        {
            return View("SignIn", userData);
        }

        var validatedUser = await handler.HandleAsync(userData.UserId!, userData.Password!);

        if (validatedUser != null)
        {
            return Redirect(userData.Continue);
        }

        ModelState.AddModelError(nameof(SigninViewModel.UserId), "Bad user name or password");
        return View("SignIn", userData);
    }
}
