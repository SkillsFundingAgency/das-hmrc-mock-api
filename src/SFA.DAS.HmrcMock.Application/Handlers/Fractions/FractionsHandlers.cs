using SFA.DAS.HmrcMock.Application.Helpers;
using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.Fractions;

public interface IGetFractionsHandler
{
    Task<HandlerResult<EnglishFractionDeclarationsResponse>> HandleAsync(string? accessToken, string empRef, DateTime? fromDate, DateTime? toDate);
}

public class GetFractionsHandler(
    AccessTokenUserResolver users,
    IFractionService fractionService) : IGetFractionsHandler
{
    public const string UnavailableEmpRef = EmpRefAssignment.UnavailableEmpRef;

    public async Task<HandlerResult<EnglishFractionDeclarationsResponse>> HandleAsync(string? accessToken, string empRef, DateTime? fromDate, DateTime? toDate)
    {
        var user = await users.ResolveAsync(accessToken);
        if (user == null) return HandlerResult<EnglishFractionDeclarationsResponse>.Fail(HandlerOutcome.BadRequest);

        if (empRef == UnavailableEmpRef)
        {
            return HandlerResult<EnglishFractionDeclarationsResponse>.Fail(
                HandlerOutcome.Unavailable,
                "The service is temporarily unavailable for this scheme.");
        }

        var response = await fractionService.GetByEmpRef(empRef);
        if (response == null) return HandlerResult<EnglishFractionDeclarationsResponse>.Fail(HandlerOutcome.NotFound);

        IEnumerable<FractionCalcResponse> filteredFractions = response.FractionCalcResponses;

        if (fromDate != null)
        {
            filteredFractions = filteredFractions.Where(x => x.CalculatedAt.Date >= fromDate);
        }

        if (toDate != null)
        {
            filteredFractions = filteredFractions.Where(x => x.CalculatedAt <= toDate);
        }

        response.FractionCalcResponses = filteredFractions.OrderBy(x => x.CalculatedAt).ToList();
        return HandlerResult<EnglishFractionDeclarationsResponse>.Ok(response);
    }
}

public interface IGetFractionCalculationDateHandler
{
    Task<HandlerResult<DateTime>> HandleAsync();
}

public class GetFractionCalculationDateHandler(IFractionCalcService fractionCalcService) : IGetFractionCalculationDateHandler
{
    public async Task<HandlerResult<DateTime>> HandleAsync()
    {
        var lastCalculationDate = await fractionCalcService.LastCalculationDate();
        return lastCalculationDate != null
            ? HandlerResult<DateTime>.Ok(lastCalculationDate.LastCalculationDate)
            : HandlerResult<DateTime>.Fail(HandlerOutcome.NotFound);
    }
}
