using System.Web;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.GetLevyDeclarations;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("api/apprenticeship-levy/epaye/{empRef}")]
[ApiController]
public class DeclarationsController : ControllerBase
{
    [HttpGet("declarations")]
    public async Task<IActionResult> LevyDeclarations(
        [FromRoute] string empRef,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromServices] IGetLevyDeclarationsHandler handler)
    {
        empRef = HttpUtility.UrlDecode(empRef);

        var response = await handler.HandleAsync(HttpContext.GetAccessToken(), empRef, fromDate, toDate);

        return response == null ? BadRequest() : Ok(response);
    }
}
