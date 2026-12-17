using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Infrastructure.Sql;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Services;

namespace SFA.DAS.HmrcMock.Infrastructure.UnitTests.Sql;

[TestFixture]
public class EfStoreTests
{
    private HmrcMockDbContext _db = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<HmrcMockDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new HmrcMockDbContext(options);
    }

    [TearDown]
    public void TearDown() => _db.Dispose();

    [Test]
    public async Task GatewayUser_ValidatesOnlyWithTheStoredPassword()
    {
        var service = new EfGatewayUserService(_db);
        await service.CreateGatewayUserAsync("LE_2_5000", "pw");
        var gatewayId = (await _db.GatewayUsers.SingleAsync()).GatewayId;

        (await service.ValidateAsync(gatewayId, "pw")).Should().NotBeNull();
        (await service.ValidateAsync(gatewayId, "wrong")).Should().BeNull();
    }

    [Test]
    public async Task GatewayUser_ContainingReservedId_GetsReservedEmpRef()
    {
        var service = new EfGatewayUserService(_db);
        await service.CreateGatewayUserAsync("LE_6_6666_123", "pw");

        var user = await service.GetByGatewayIdAsync((await _db.GatewayUsers.SingleAsync()).GatewayId);

        user.Empref.Should().Be("666/X6666");
    }

    [Test]
    public async Task GatewayUser_WithNullGatewayId_ReturnsNull()
    {
        var service = new EfGatewayUserService(_db);

        (await service.GetByGatewayIdAsync(null!)).Should().BeNull();
    }

    [Test]
    public async Task LevyDeclarations_ReturnsNull_WhenEmpRefHasNoRows()
    {
        var service = new EfLevyDeclarationService(_db);

        (await service.GetByEmpRef("999/NONE")).Should().BeNull();
    }

    [Test]
    public async Task LevyDeclarations_CreatesRowsThatReadBack()
    {
        var service = new EfLevyDeclarationService(_db);

        await service.CreateDeclarationsAsync("123/ABC", 3, 1000);
        var result = await service.GetByEmpRef("123/ABC");

        result.Should().NotBeNull();
        result!.EmpRef.Should().Be("123/ABC");
        result.Declarations.Should().HaveCount(3);
        result.Declarations.Should().OnlyContain(d => d.LevyAllowanceForFullYear == 15000);
    }

    [Test]
    public async Task EmpRef_CreatesEncodedLinks()
    {
        var service = new EfEmpRefService(_db);

        await service.CreateEmpRefAsync("123/ABC");
        var result = await service.GetByEmpRef("123/ABC");

        result.Should().NotBeNull();
        result.Links.Self.Href.Should().Be("/epaye/123%2ABC");
        result.Links.Declarations.Href.Should().Be("/epaye/123%2ABC/declarations");
        result.Employer.Name.NameLine1.Should().Be("123/ABC");
    }

    [Test]
    public async Task Fractions_CreatesOneEnglishRowAndReadsItBack()
    {
        var service = new EfFractionService(_db);

        await service.CreateFractionAsync("123/ABC");
        var result = await service.GetByEmpRef("123/ABC");

        result.Should().NotBeNull();
        result.FractionCalcResponses.Should().ContainSingle();
        result.FractionCalcResponses[0].Fractions.Should().ContainSingle()
            .Which.Region.Should().Be("England");
    }

    [Test]
    public async Task AuthCode_InsertFindAndDelete()
    {
        var service = new EfAuthCodeService(_db);
        await service.Insert(new AuthCodeRow { AuthorizationCode = "code-1", GatewayUserId = "pa-user", RedirectUri = "https://x", Scope = "read:apprenticeship-levy", ExpirationSeconds = 60 });

        (await service.Find("code-1")).GatewayUserId.Should().Be("pa-user");
        (await service.Delete("code-1")).Should().Be(1);
        (await service.Find("code-1")).Should().BeNull();
    }

    [Test]
    public async Task AuthRecord_InsertFindUpdate()
    {
        var service = new EfAuthRecordService(_db);
        var record = new AuthRecord
        {
            AccessToken = "access-1",
            RefreshToken = "refresh-1",
            GatewayId = "LE_1_1000",
            Scope = "read:apprenticeship-levy",
            ExpiresIn = 40,
            CreatedAt = DateTime.UtcNow,
            Privileged = false
        };
        await service.Insert(record);

        var found = await service.Find("access-1");
        found.Should().NotBeNull();
        found.Id.Should().Be(record.Id);

        found.AccessToken = "access-2";
        found.RefreshToken = "refresh-2";
        (await service.Update(found)).Should().Be(1);

        (await service.Find("access-2")).Should().NotBeNull();
        (await service.Find("access-1")).Should().BeNull();
        (await service.FindByRefreshToken("refresh-2")).Should().NotBeNull();
    }

    [Test]
    public async Task Client_FindsByClientId_WithPrivilegeFlag()
    {
        _db.Applications.Add(new ApplicationEntity { Name = "privileged", ApplicationId = "pa", ClientId = "pa-client", ClientSecret = "", ServerToken = "", PrivilegedAccess = true });
        await _db.SaveChangesAsync();
        var service = new EfClientService(_db);

        var client = await service.GetById("pa-client");

        client.Should().NotBeNull();
        client.PrivilegedAccess.Should().BeTrue();
        (await service.GetById("unknown")).Should().BeNull();
    }

    [Test]
    public async Task Scope_FindsByName()
    {
        _db.Scopes.Add(new ScopeEntity { Name = "read:apprenticeship-levy" });
        await _db.SaveChangesAsync();

        (await new EfScopeService(_db).GetByName("read:apprenticeship-levy")).Should().NotBeNull();
    }

    [Test]
    public async Task TestData_SeedsOneEmpRef_ThenDeleteRemovesEveryRowForIt()
    {
        var seeder = new EfTestDataSeeder(_db);
        await seeder.SeedEmpRefAsync(new SeedEmpRefRequest { GatewayId = "LE_1_1000", Password = "pw", EmpRef = "123/ABC", Name = "Scenario" });
        await seeder.SeedDeclarationsAsync(new SeedDeclarationsRequest
        {
            EmpRef = "123/ABC",
            Declarations = [new SeedDeclaration { PayrollYear = "23-24", PayrollMonth = 10, LevyDueYtd = 1000, LevyAllowanceForFullYear = 15000, SubmissionDate = new DateTime(2024, 1, 15) }],
            Fraction = new SeedFraction { CalculatedAt = new DateTime(2019, 1, 15), Value = "1.00" }
        });

        (await new EfGatewayUserService(_db).GetByGatewayIdAsync("LE_1_1000")).Should().NotBeNull();
        (await new EfEmpRefService(_db).GetByEmpRef("123/ABC")).Links.Self.Href.Should().Be("/epaye/123%2ABC");
        (await new EfLevyDeclarationService(_db).GetByEmpRef("123/ABC")).Declarations.Should().ContainSingle();
        (await new EfFractionService(_db).GetByEmpRef("123/ABC")).FractionCalcResponses.Should().ContainSingle();

        await seeder.DeleteByEmpRefAsync("123/ABC");

        (await new EfGatewayUserService(_db).GetByGatewayIdAsync("LE_1_1000")).Should().BeNull();
        (await new EfEmpRefService(_db).GetByEmpRef("123/ABC")).Should().BeNull();
        (await new EfLevyDeclarationService(_db).GetByEmpRef("123/ABC")).Should().BeNull();
        (await new EfFractionService(_db).GetByEmpRef("123/ABC")).Should().BeNull();
    }

    [Test]
    public async Task AuthRequest_SaveGetAndDelete()
    {
        var service = new EfAuthRequestService(_db);
        var request = new AuthRequest { Scope = "read:apprenticeship-levy", ClientId = "c", RedirectUri = "https://x", CreationDate = DateTime.UtcNow };

        var id = await service.Save(request);

        (await service.Get(id)).Should().NotBeNull();
        (await service.Delete(id)).Should().NotBeNull();
        (await service.Get(id)).Should().BeNull();
    }
}
