using System.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.ApprenticeshipLevy;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("api/apprenticeship-levy")]
[AllowAnonymous]
[ApiController]
public class ApprenticeshipLevyController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Root([FromServices] IGetRootHandler handler)
    {
        var result = await handler.HandleAsync(HttpContext.GetAccessToken());
        return result.ToActionResult(emprefs => Ok(new RootResponse { Emprefs = emprefs }));
    }

    [HttpGet("epaye/{empRef}")]
    public async Task<IActionResult> EPaye([FromRoute] string empRef, [FromServices] IGetEmpRefHandler handler)
    {
        empRef = HttpUtility.UrlDecode(empRef);

        var result = await handler.HandleAsync(HttpContext.GetAccessToken(), empRef);
        return result.ToActionResult(response => Ok(response));
    }
}

public class RootResponse
{
    public List<string> Emprefs { get; set; } = [];
}
