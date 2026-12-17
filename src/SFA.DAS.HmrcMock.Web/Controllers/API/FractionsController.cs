using System.Web;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.Fractions;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("api/apprenticeship-levy")]
[ApiController]
public class FractionsController : Controller
{
    [HttpGet("epaye/{empRef}/fractions")]
    public async Task<IActionResult> Fractions(
        [FromRoute] string empRef,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromServices] IGetFractionsHandler handler)
    {
        empRef = HttpUtility.UrlDecode(empRef);

        var result = await handler.HandleAsync(HttpContext.GetAccessToken(), empRef, fromDate, toDate);
        return result.ToActionResult(response => Ok(response));
    }

    [HttpGet("fraction-calculation-date")]
    public async Task<IActionResult> CalculationDate([FromServices] IGetFractionCalculationDateHandler handler)
    {
        var result = await handler.HandleAsync();
        return result.ToActionResult(date => Ok(date));
    }
}
