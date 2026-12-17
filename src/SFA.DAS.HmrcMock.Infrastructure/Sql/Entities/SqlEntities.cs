using System.Diagnostics.CodeAnalysis;

namespace SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;

[ExcludeFromCodeCoverage]
public class GatewayUserEntity
{
    public string GatewayId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string EmpRef { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool? Require2SV { get; set; }
}

[ExcludeFromCodeCoverage]
public class ApplicationEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ApplicationId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string ServerToken { get; set; } = string.Empty;
    public bool PrivilegedAccess { get; set; }
}

[ExcludeFromCodeCoverage]
public class ScopeEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

[ExcludeFromCodeCoverage]
public class EmpRefEntity
{
    public string EmpRef { get; set; } = string.Empty;
    public string NameLine1 { get; set; } = string.Empty;
    public string LinkSelf { get; set; } = string.Empty;
    public string LinkDeclarations { get; set; } = string.Empty;
    public string LinkFractions { get; set; } = string.Empty;
    public string LinkEmploymentCheck { get; set; } = string.Empty;
}

[ExcludeFromCodeCoverage]
public class DeclarationEntity
{
    public int Id { get; set; }
    public string EmpRef { get; set; } = string.Empty;
    public long DeclarationId { get; set; }
    public DateTime SubmissionTime { get; set; }
    public string PayrollYear { get; set; } = string.Empty;
    public int PayrollMonth { get; set; }
    public long LevyDueYtd { get; set; }
    public long LevyAllowanceForFullYear { get; set; }
}

[ExcludeFromCodeCoverage]
public class FractionEntity
{
    public int Id { get; set; }
    public string EmpRef { get; set; } = string.Empty;
    public DateTime CalculatedAt { get; set; }
    public string Region { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

[ExcludeFromCodeCoverage]
public class FractionCalculationDateEntity
{
    public int Id { get; set; }
    public DateTime LastCalculationDate { get; set; }
}

[ExcludeFromCodeCoverage]
public class AuthRequestEntity
{
    public string Id { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public string? ClientId { get; set; }
    public string RedirectUri { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; }
}

[ExcludeFromCodeCoverage]
public class AuthCodeEntity
{
    public int Id { get; set; }
    public string AuthorizationCode { get; set; } = string.Empty;
    public string GatewayId { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? ClientId { get; set; }
    public long ExpiresIn { get; set; }
}

[ExcludeFromCodeCoverage]
public class AuthRecordEntity
{
    public string Id { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string GatewayId { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public long ExpiresIn { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RefreshedAt { get; set; }
    public string? ClientId { get; set; }
    public bool Privileged { get; set; }
}
