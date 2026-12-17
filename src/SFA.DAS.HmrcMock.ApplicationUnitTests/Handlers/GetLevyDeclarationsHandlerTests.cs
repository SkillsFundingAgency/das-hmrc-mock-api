using FluentAssertions;
using Moq;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Handlers;
using SFA.DAS.HmrcMock.Application.Handlers.GetLevyDeclarations;
using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.UnitTests.Handlers;

[TestFixture]
public class GetLevyDeclarationsHandlerTests
{
    private const string EmpRef = "123/ABC";
    private const string Token = "token";
    private const string GatewayId = "LE_1_1000";

    private Mock<IAuthRecordService> _authRecords = null!;
    private Mock<IGatewayUserService> _users = null!;
    private Mock<ILevyDeclarationService> _declarations = null!;
    private GetLevyDeclarationsHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _authRecords = new Mock<IAuthRecordService>();
        _users = new Mock<IGatewayUserService>();
        _declarations = new Mock<ILevyDeclarationService>();
        _handler = new GetLevyDeclarationsHandler(new AccessTokenUserResolver(_authRecords.Object, _users.Object), _declarations.Object);
    }

    [Test]
    public async Task ReturnsNull_WhenTokenIsMissing()
    {
        var result = await _handler.HandleAsync(null, EmpRef, null, null);

        result.Should().BeNull();
        _authRecords.VerifyNoOtherCalls();
    }

    [Test]
    public async Task ReturnsNull_WhenTokenDoesNotResolveToAUser()
    {
        _authRecords.Setup(a => a.Find(Token)).ReturnsAsync(new AuthRecord { GatewayId = GatewayId });
        _users.Setup(u => u.GetByGatewayIdAsync(GatewayId)).ReturnsAsync((GatewayUserResponse)null!);

        var result = await _handler.HandleAsync(Token, EmpRef, null, null);

        result.Should().BeNull();
    }

    [Test]
    public async Task ReturnsEmptyList_WhenEmpRefHasNoDeclarations()
    {
        SetUpAuthenticatedUser();
        _declarations.Setup(d => d.GetByEmpRef(EmpRef)).ReturnsAsync((LevyDeclarationResponse)null!);

        var result = await _handler.HandleAsync(Token, EmpRef, null, null);

        result.Should().NotBeNull();
        result!.EmpRef.Should().Be(EmpRef);
        result.Declarations.Should().NotBeNull().And.BeEmpty();
    }

    [Test]
    public async Task FiltersBySubmissionTimeAndOrdersNewestFirst()
    {
        SetUpAuthenticatedUser();
        _declarations.Setup(d => d.GetByEmpRef(EmpRef)).ReturnsAsync(new LevyDeclarationResponse
        {
            EmpRef = EmpRef,
            Declarations =
            [
                new DeclarationResponse { DeclarationId = 1, SubmissionTime = new DateTime(2023, 6, 1) },
                new DeclarationResponse { DeclarationId = 2, SubmissionTime = new DateTime(2024, 6, 1) },
                new DeclarationResponse { DeclarationId = 3, SubmissionTime = new DateTime(2024, 9, 1) },
                new DeclarationResponse { DeclarationId = 4, SubmissionTime = new DateTime(2025, 9, 1) }
            ]
        });

        var result = await _handler.HandleAsync(Token, EmpRef, new DateTime(2024, 1, 1), new DateTime(2025, 1, 1));

        result!.Declarations.Select(d => d.DeclarationId).Should().Equal(3, 2);
    }

    private void SetUpAuthenticatedUser()
    {
        _authRecords.Setup(a => a.Find(Token)).ReturnsAsync(new AuthRecord { GatewayId = GatewayId });
        _users.Setup(u => u.GetByGatewayIdAsync(GatewayId)).ReturnsAsync(new GatewayUserResponse { GatewayID = GatewayId, Empref = EmpRef });
    }
}
