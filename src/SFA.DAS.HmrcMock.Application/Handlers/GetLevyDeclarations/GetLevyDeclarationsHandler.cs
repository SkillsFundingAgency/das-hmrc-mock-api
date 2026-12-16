using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.GetLevyDeclarations;

public interface IGetLevyDeclarationsHandler
{
    Task<LevyDeclarationResponse?> HandleAsync(string? accessToken, string empRef, DateTime? fromDate, DateTime? toDate);
}

public class GetLevyDeclarationsHandler(
    AccessTokenUserResolver users,
    ILevyDeclarationService levyDeclarationService) : IGetLevyDeclarationsHandler
{
    public async Task<LevyDeclarationResponse?> HandleAsync(string? accessToken, string empRef, DateTime? fromDate, DateTime? toDate)
    {
        var user = await users.ResolveAsync(accessToken);
        if (user == null) return null;

        var response = await levyDeclarationService.GetByEmpRef(empRef)
                       ?? new LevyDeclarationResponse { EmpRef = empRef, Declarations = [] };

        IEnumerable<DeclarationResponse> filtered = response.Declarations ?? [];

        if (fromDate != null)
        {
            filtered = filtered.Where(x => x.SubmissionTime > fromDate);
        }

        if (toDate != null)
        {
            filtered = filtered.Where(x => x.SubmissionTime < toDate);
        }

        response.Declarations = filtered.OrderByDescending(o => o.Id).ToList();
        return response;
    }
}
