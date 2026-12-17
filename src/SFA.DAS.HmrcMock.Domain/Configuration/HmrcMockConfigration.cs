namespace SFA.DAS.HmrcMock.Domain.Configuration;

public class HmrcMockConfiguration
{
    public string? DataProtectionKeysDatabase { get; set; }
    public string? RedisConnectionString { get; set; }

    public string DatabaseType { get; set; } = StoreType.Mongo;
}

public static class StoreType
{
    public const string Mongo = "Mongo";
    public const string Sql = "Sql";
}
