using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SFA.DAS.HmrcMock.Application.Helpers;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;

namespace SFA.DAS.HmrcMock.Infrastructure.Sql.Services;

[ExcludeFromCodeCoverage]
public class EfGatewayUserService(HmrcMockDbContext db) : IGatewayUserService
{
    public async Task<GatewayUserResponse?> ValidateAsync(string gatewayId, string password)
    {
        var user = await db.GatewayUsers.AsNoTracking()
            .FirstOrDefaultAsync(u => u.GatewayId == gatewayId && u.Password == password);
        return user == null ? null : Map(user);
    }

    public async Task<GatewayUserResponse> GetByGatewayIdAsync(string gatewayId)
    {
        if (gatewayId == null) return null!;
        var user = await db.GatewayUsers.AsNoTracking().FirstOrDefaultAsync(u => u.GatewayId == gatewayId);
        return user == null ? null! : Map(user);
    }

    public async Task CreateGatewayUserAsync(string userId, string password)
    {
        db.GatewayUsers.Add(new GatewayUserEntity
        {
            GatewayId = userId,
            Name = userId,
            Password = password,
            EmpRef = EmpRefAssignment.For(userId)
        });
        await db.SaveChangesAsync();
    }

    private static GatewayUserResponse Map(GatewayUserEntity user) => new()
    {
        GatewayID = user.GatewayId,
        Password = user.Password,
        Empref = user.EmpRef,
        Name = user.Name,
        Require2SV = user.Require2SV
    };
}

[ExcludeFromCodeCoverage]
public class EfEmpRefService(HmrcMockDbContext db) : IEmpRefService
{
    public async Task<EmpRefResponse> GetByEmpRef(string empRef)
    {
        var row = await db.EmpRefs.AsNoTracking().FirstOrDefaultAsync(e => e.EmpRef == empRef);
        return row == null ? null! : Map(row);
    }

    public async Task CreateEmpRefAsync(string empRef)
    {
        var encodedEmpRef = empRef.Replace("/", "%2");
        var linkBase = $"/epaye/{encodedEmpRef}";

        db.EmpRefs.Add(new EmpRefEntity
        {
            EmpRef = empRef,
            NameLine1 = empRef,
            LinkSelf = linkBase,
            LinkDeclarations = $"{linkBase}/declarations",
            LinkFractions = $"{linkBase}/fractions",
            LinkEmploymentCheck = $"{linkBase}/employed"
        });
        await db.SaveChangesAsync();
    }

    private static EmpRefResponse Map(EmpRefEntity row) => new()
    {
        EmpRef = row.EmpRef,
        Links = new Links
        {
            Self = new LinkObject { Href = row.LinkSelf },
            Declarations = new LinkObject { Href = row.LinkDeclarations },
            Fractions = new LinkObject { Href = row.LinkFractions },
            EmploymentCheck = new LinkObject { Href = row.LinkEmploymentCheck }
        },
        Employer = new Employer { Name = new Name { NameLine1 = row.NameLine1 } }
    };
}

[ExcludeFromCodeCoverage]
public class EfLevyDeclarationService(HmrcMockDbContext db) : ILevyDeclarationService
{
    public async Task<LevyDeclarationResponse> GetByEmpRef(string empRef)
    {
        var rows = await db.Declarations.AsNoTracking()
            .Where(d => d.EmpRef == empRef)
            .OrderBy(d => d.SubmissionTime)
            .ToListAsync();

        if (rows.Count == 0) return null!;

        return new LevyDeclarationResponse
        {
            EmpRef = empRef,
            Declarations = rows.Select(Map).ToList()
        };
    }

    public async Task CreateDeclarationsAsync(string empRef, int numberOfDeclarations, long amount)
    {
        var seeds = PayrollPeriodHelper.BuildHistoricalDeclarations(DateTime.Now, numberOfDeclarations, amount);

        db.Declarations.AddRange(seeds.Select(seed => new DeclarationEntity
        {
            EmpRef = empRef,
            DeclarationId = seed.DeclarationId,
            SubmissionTime = seed.SubmissionDate,
            PayrollYear = seed.PayrollYear,
            PayrollMonth = seed.PayrollMonth,
            LevyDueYtd = seed.LevyDueYtd,
            LevyAllowanceForFullYear = 15000
        }));
        await db.SaveChangesAsync();
    }

    private static DeclarationResponse Map(DeclarationEntity row) => new()
    {
        DeclarationId = row.DeclarationId,
        SubmissionTime = row.SubmissionTime,
        LevyDueYTD = row.LevyDueYtd,
        LevyAllowanceForFullYear = row.LevyAllowanceForFullYear,
        PayrollPeriod = new PayrollPeriodResponse { Year = row.PayrollYear, Month = row.PayrollMonth }
    };
}

[ExcludeFromCodeCoverage]
public class EfFractionService(HmrcMockDbContext db) : IFractionService
{
    public async Task<EnglishFractionDeclarationsResponse> GetByEmpRef(string empRef)
    {
        var rows = await db.Fractions.AsNoTracking()
            .Where(f => f.EmpRef == empRef)
            .OrderBy(f => f.CalculatedAt)
            .ToListAsync();

        if (rows.Count == 0) return null!;

        var calculations = rows
            .GroupBy(r => r.CalculatedAt)
            .Select(g => new FractionCalcResponse
            {
                CalculatedAt = g.Key,
                Fractions = g.Select(r => new FractionResponse { Region = r.Region, Value = r.Value }).ToList()
            })
            .ToList();

        return new EnglishFractionDeclarationsResponse
        {
            EmpRef = empRef,
            FractionCalcResponses = calculations
        };
    }

    public async Task CreateFractionAsync(string empRef)
    {
        db.Fractions.Add(new FractionEntity
        {
            EmpRef = empRef,
            CalculatedAt = DateTime.UtcNow,
            Region = "England",
            Value = "1.00"
        });
        await db.SaveChangesAsync();
    }
}

[ExcludeFromCodeCoverage]
public class EfFractionCalcService(HmrcMockDbContext db) : IFractionCalcService
{
    public async Task<FractionCalculationResponse?> LastCalculationDate()
    {
        var row = await db.FractionCalculationDates.AsNoTracking().OrderBy(r => r.Id).FirstOrDefaultAsync();
        return row == null
            ? null
            : new FractionCalculationResponse { Id = ObjectId.Empty, LastCalculationDate = row.LastCalculationDate };
    }
}
