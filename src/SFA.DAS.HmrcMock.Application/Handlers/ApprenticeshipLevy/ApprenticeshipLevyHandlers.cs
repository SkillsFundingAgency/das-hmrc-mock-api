using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.ApprenticeshipLevy;

public interface IGetRootHandler
{
    Task<HandlerResult<List<string>>> HandleAsync(string? accessToken);
}

public class GetRootHandler(AccessTokenUserResolver users) : IGetRootHandler
{
    public async Task<HandlerResult<List<string>>> HandleAsync(string? accessToken)
    {
        var user = await users.ResolveAsync(accessToken);
        if (user == null) return HandlerResult<List<string>>.Fail(HandlerOutcome.BadRequest);

        var empRefs = user.Empref != null ? new List<string> { user.Empref } : new List<string>();
        return HandlerResult<List<string>>.Ok(empRefs);
    }
}

public interface IGetEmpRefHandler
{
    Task<HandlerResult<EmpRefResponse>> HandleAsync(string? accessToken, string empRef);
}

public class GetEmpRefHandler(
    AccessTokenUserResolver users,
    IEmpRefService empRefService) : IGetEmpRefHandler
{
    public async Task<HandlerResult<EmpRefResponse>> HandleAsync(string? accessToken, string empRef)
    {
        var user = await users.ResolveAsync(accessToken);
        if (user == null) return HandlerResult<EmpRefResponse>.Fail(HandlerOutcome.BadRequest);

        var response = await empRefService.GetByEmpRef(empRef);
        return response != null
            ? HandlerResult<EmpRefResponse>.Ok(response)
            : HandlerResult<EmpRefResponse>.Fail(HandlerOutcome.NotFound);
    }
}
