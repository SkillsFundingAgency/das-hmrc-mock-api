using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers.TestData;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("api/test-data")]
[ApiController]
public class TestDataController : ControllerBase
{
    [HttpPost("emprefs")]
    public async Task<IActionResult> SeedEmpRef([FromBody] SeedEmpRefRequest request, [FromServices] ISeedEmpRefHandler handler)
    {
        var result = await handler.HandleAsync(request);
        return result.ToActionResult(_ => NoContent());
    }

    [HttpPost("declarations")]
    public async Task<IActionResult> SeedDeclarations([FromBody] SeedDeclarationsRequest request, [FromServices] ISeedDeclarationsHandler handler)
    {
        var result = await handler.HandleAsync(request);
        return result.ToActionResult(_ => NoContent());
    }

    [HttpDelete("emprefs")]
    public async Task<IActionResult> DeleteSeededEmpRef([FromQuery] string empRef, [FromServices] IDeleteSeededEmpRefHandler handler)
    {
        var result = await handler.HandleAsync(empRef);
        return result.ToActionResult(_ => NoContent());
    }
}
