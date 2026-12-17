using Microsoft.EntityFrameworkCore;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;

namespace SFA.DAS.HmrcMock.Infrastructure.Sql.Services;

public class EfTestDataSeeder(HmrcMockDbContext db) : ITestDataSeeder
{
    private const string Region = "England";

    public async Task SeedEmpRefAsync(SeedEmpRefRequest request)
    {
        var linkBase = $"/epaye/{request.EmpRef.Replace("/", "%2")}";

        db.GatewayUsers.Add(new GatewayUserEntity
        {
            GatewayId = request.GatewayId,
            Password = request.Password,
            EmpRef = request.EmpRef,
            Name = request.Name,
            Require2SV = false
        });

        db.EmpRefs.Add(new EmpRefEntity
        {
            EmpRef = request.EmpRef,
            NameLine1 = request.Name,
            LinkSelf = linkBase,
            LinkDeclarations = $"{linkBase}/declarations",
            LinkFractions = $"{linkBase}/fractions",
            LinkEmploymentCheck = $"{linkBase}/employed"
        });

        await db.SaveChangesAsync();
    }

    public async Task SeedDeclarationsAsync(SeedDeclarationsRequest request)
    {
        var idBase = DateTime.UtcNow.Ticks;

        for (var i = 0; i < request.Declarations.Count; i++)
        {
            var declaration = request.Declarations[i];
            db.Declarations.Add(new DeclarationEntity
            {
                EmpRef = request.EmpRef,
                DeclarationId = idBase + i,
                SubmissionTime = declaration.SubmissionDate.Date.AddHours(12),
                PayrollYear = declaration.PayrollYear,
                PayrollMonth = declaration.PayrollMonth,
                LevyDueYtd = declaration.LevyDueYtd,
                LevyAllowanceForFullYear = declaration.LevyAllowanceForFullYear
            });
        }

        if (request.Fraction != null)
        {
            db.Fractions.Add(new FractionEntity
            {
                EmpRef = request.EmpRef,
                CalculatedAt = request.Fraction.CalculatedAt.Date,
                Region = Region,
                Value = request.Fraction.Value
            });
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteByEmpRefAsync(string empRef)
    {
        db.GatewayUsers.RemoveRange(await db.GatewayUsers.Where(x => x.EmpRef == empRef).ToListAsync());
        db.EmpRefs.RemoveRange(await db.EmpRefs.Where(x => x.EmpRef == empRef).ToListAsync());
        db.Declarations.RemoveRange(await db.Declarations.Where(x => x.EmpRef == empRef).ToListAsync());
        db.Fractions.RemoveRange(await db.Fractions.Where(x => x.EmpRef == empRef).ToListAsync());

        await db.SaveChangesAsync();
    }
}
