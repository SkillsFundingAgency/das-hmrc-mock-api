using FluentAssertions;
using Moq;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Handlers;
using SFA.DAS.HmrcMock.Application.Handlers.TestData;
using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.UnitTests.Handlers;

[TestFixture]
public class TestDataHandlersTests
{
    private Mock<ITestDataSeeder> _seeder = null!;

    [SetUp]
    public void SetUp() => _seeder = new Mock<ITestDataSeeder>();

    [Test]
    public async Task SeedEmpRef_ReturnsBadRequest_WhenGatewayIdIsMissing()
    {
        var handler = new SeedEmpRefHandler(_seeder.Object);

        var result = await handler.HandleAsync(new SeedEmpRefRequest { EmpRef = "123/ABC" });

        result.Outcome.Should().Be(HandlerOutcome.BadRequest);
        _seeder.VerifyNoOtherCalls();
    }

    [Test]
    public async Task SeedEmpRef_InsertsThroughTheSeam_WhenValid()
    {
        var handler = new SeedEmpRefHandler(_seeder.Object);
        var request = new SeedEmpRefRequest { GatewayId = "LE_1_1000", EmpRef = "123/ABC" };

        var result = await handler.HandleAsync(request);

        result.Outcome.Should().Be(HandlerOutcome.Ok);
        _seeder.Verify(x => x.SeedEmpRefAsync(request), Times.Once);
    }

    [Test]
    public async Task SeedDeclarations_ReturnsBadRequest_WhenEmpRefIsMissing()
    {
        var handler = new SeedDeclarationsHandler(_seeder.Object);

        var result = await handler.HandleAsync(new SeedDeclarationsRequest());

        result.Outcome.Should().Be(HandlerOutcome.BadRequest);
        _seeder.VerifyNoOtherCalls();
    }

    [Test]
    public async Task DeleteSeededEmpRef_ReturnsBadRequest_WhenEmpRefIsBlank()
    {
        var handler = new DeleteSeededEmpRefHandler(_seeder.Object);

        var result = await handler.HandleAsync(" ");

        result.Outcome.Should().Be(HandlerOutcome.BadRequest);
        _seeder.VerifyNoOtherCalls();
    }

    [Test]
    public async Task DeleteSeededEmpRef_DeletesByEmpRef_WhenValid()
    {
        var handler = new DeleteSeededEmpRefHandler(_seeder.Object);

        var result = await handler.HandleAsync("123/ABC");

        result.Outcome.Should().Be(HandlerOutcome.Ok);
        _seeder.Verify(x => x.DeleteByEmpRefAsync("123/ABC"), Times.Once);
    }
}
