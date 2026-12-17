using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.HmrcMock.Application.Handlers;

namespace SFA.DAS.HmrcMock.Web.Extensions;

public static class HandlerResultExtensions
{
    public static IActionResult ToActionResult<T>(this HandlerResult<T> result, Func<T, IActionResult> onOk)
    {
        return result.Outcome switch
        {
            HandlerOutcome.Ok => onOk(result.Value!),
            HandlerOutcome.BadRequest => result.Error == null ? new BadRequestResult() : new BadRequestObjectResult(result.Error),
            HandlerOutcome.NotFound => new NotFoundResult(),
            HandlerOutcome.Unavailable => new ObjectResult(result.Error) { StatusCode = StatusCodes.Status503ServiceUnavailable },
            HandlerOutcome.InternalError => new StatusCodeResult(StatusCodes.Status500InternalServerError),
            HandlerOutcome.NoContent => new NoContentResult(),
            _ => throw new InvalidOperationException($"Unhandled handler outcome {result.Outcome}")
        };
    }
}
