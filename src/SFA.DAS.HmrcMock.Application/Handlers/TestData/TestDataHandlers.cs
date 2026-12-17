using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.TestData;

public interface ISeedEmpRefHandler
{
    Task<HandlerResult<string>> HandleAsync(SeedEmpRefRequest request);
}

public class SeedEmpRefHandler(ITestDataSeeder seeder) : ISeedEmpRefHandler
{
    public async Task<HandlerResult<string>> HandleAsync(SeedEmpRefRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.GatewayId)) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "GatewayId is required");
        if (string.IsNullOrWhiteSpace(request.EmpRef)) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "EmpRef is required");

        await seeder.SeedEmpRefAsync(request);
        return HandlerResult<string>.Ok(request.EmpRef);
    }
}

public interface ISeedDeclarationsHandler
{
    Task<HandlerResult<string>> HandleAsync(SeedDeclarationsRequest request);
}

public class SeedDeclarationsHandler(ITestDataSeeder seeder) : ISeedDeclarationsHandler
{
    public async Task<HandlerResult<string>> HandleAsync(SeedDeclarationsRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.EmpRef)) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "EmpRef is required");

        await seeder.SeedDeclarationsAsync(request);
        return HandlerResult<string>.Ok(request.EmpRef);
    }
}

public interface IDeleteSeededEmpRefHandler
{
    Task<HandlerResult<string>> HandleAsync(string empRef);
}

public class DeleteSeededEmpRefHandler(ITestDataSeeder seeder) : IDeleteSeededEmpRefHandler
{
    public async Task<HandlerResult<string>> HandleAsync(string empRef)
    {
        if (string.IsNullOrWhiteSpace(empRef)) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "EmpRef is required");

        await seeder.DeleteByEmpRefAsync(empRef);
        return HandlerResult<string>.Ok(empRef);
    }
}
