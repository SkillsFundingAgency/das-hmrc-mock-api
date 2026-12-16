namespace SFA.DAS.HmrcMock.Application.Services;

public interface ITestDataSeeder
{
    Task SeedEmpRefAsync(SeedEmpRefRequest request);
    Task SeedDeclarationsAsync(SeedDeclarationsRequest request);
    Task DeleteByEmpRefAsync(string empRef);
}

public class SeedEmpRefRequest
{
    public string GatewayId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string EmpRef { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class SeedDeclarationsRequest
{
    public string EmpRef { get; set; } = string.Empty;
    public List<SeedDeclaration> Declarations { get; set; } = [];
    public SeedFraction? Fraction { get; set; }
}

public class SeedDeclaration
{
    public string PayrollYear { get; set; } = string.Empty;
    public int PayrollMonth { get; set; }
    public long LevyDueYtd { get; set; }
    public long LevyAllowanceForFullYear { get; set; }
    public DateTime SubmissionDate { get; set; }
}

public class SeedFraction
{
    public DateTime CalculatedAt { get; set; }
    public string Value { get; set; } = string.Empty;
}
