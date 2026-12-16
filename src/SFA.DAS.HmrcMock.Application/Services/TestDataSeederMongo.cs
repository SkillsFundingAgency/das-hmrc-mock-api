using MongoDB.Bson;
using MongoDB.Driver;

namespace SFA.DAS.HmrcMock.Application.Services;

public class MongoTestDataSeeder(IMongoDatabase database) : ITestDataSeeder
{
    private const string GatewayUsers = "gateway_users";
    private const string EmpRefs = "emprefs";
    private const string Declarations = "declarations";
    private const string Fractions = "fractions";

    public async Task SeedEmpRefAsync(SeedEmpRefRequest request)
    {
        var linkBase = $"/epaye/{request.EmpRef.Replace("/", "%2")}";

        await database.GetCollection<BsonDocument>(GatewayUsers).InsertOneAsync(new BsonDocument
        {
            { "gatewayID", request.GatewayId },
            { "password", request.Password },
            { "empref", request.EmpRef },
            { "name", request.Name },
            { "require2SV", false }
        });

        await database.GetCollection<BsonDocument>(EmpRefs).InsertOneAsync(new BsonDocument
        {
            {
                "_links", new BsonDocument
                {
                    { "self", new BsonDocument { { "href", linkBase } } },
                    { "declarations", new BsonDocument { { "href", $"{linkBase}/declarations" } } },
                    { "fractions", new BsonDocument { { "href", $"{linkBase}/fractions" } } },
                    { "employment-check", new BsonDocument { { "href", $"{linkBase}/employed" } } }
                }
            },
            { "empref", request.EmpRef },
            { "employer", new BsonDocument { { "name", new BsonDocument { { "nameLine1", request.Name } } } } }
        });
    }

    public async Task SeedDeclarationsAsync(SeedDeclarationsRequest request)
    {
        var declarations = new BsonArray();
        var idBase = DateTime.UtcNow.Ticks;

        for (var i = 0; i < request.Declarations.Count; i++)
        {
            var declaration = request.Declarations[i];
            declarations.Add(new BsonDocument
            {
                { "id", idBase + i },
                { "submissionTime", $"{declaration.SubmissionDate:yyyy-MM-dd}T12:00:00.000" },
                {
                    "payrollPeriod", new BsonDocument
                    {
                        { "year", declaration.PayrollYear },
                        { "month", declaration.PayrollMonth }
                    }
                },
                { "levyDueYTD", declaration.LevyDueYtd },
                { "levyAllowanceForFullYear", declaration.LevyAllowanceForFullYear }
            });
        }

        await database.GetCollection<BsonDocument>(Declarations).InsertOneAsync(new BsonDocument
        {
            { "empref", request.EmpRef },
            { "declarations", declarations }
        });

        if (request.Fraction == null) return;

        await database.GetCollection<BsonDocument>(Fractions).InsertOneAsync(new BsonDocument
        {
            { "empref", request.EmpRef },
            {
                "fractionCalculations", new BsonArray
                {
                    new BsonDocument
                    {
                        { "calculatedAt", request.Fraction.CalculatedAt.ToString("yyyy-MM-dd") },
                        {
                            "fractions", new BsonArray
                            {
                                new BsonDocument { { "region", "England" }, { "value", request.Fraction.Value } }
                            }
                        }
                    }
                }
            }
        });
    }

    public async Task DeleteByEmpRefAsync(string empRef)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("empref", empRef);

        foreach (var collection in new[] { GatewayUsers, EmpRefs, Declarations, Fractions })
        {
            await database.GetCollection<BsonDocument>(collection).DeleteManyAsync(filter);
        }
    }
}
