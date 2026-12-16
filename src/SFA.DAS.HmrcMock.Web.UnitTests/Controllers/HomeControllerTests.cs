using AutoFixture.NUnit3;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Handlers.SignIn;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Web.Controllers;
using SFA.DAS.HmrcMock.Web.Models;
using SFA.DAS.Testing.AutoFixture;

namespace SFA.DAS.HmrcMock.Web.UnitTests.Controllers;

public class HomeControllerTests
{
    [Test, MoqAutoData]
    public void Get_SignIn_Then_The_View_Is_Returned(
        [Greedy] ShowSignInHandler showHandler,
        [Greedy] HomeController controller)
    {
        var actual = controller.SignIn(null, null, showHandler);

        actual.Should().NotBeNull();
        actual.Should().BeAssignableTo<ViewResult>();
    }

    [Test, MoqAutoData]
    public void Get_SignIn_Then_The_View_Is_Returned_With_ViewModel_Properties(
        string redirectUrl,
        string origin,
        [Greedy] ShowSignInHandler showHandler,
        [Greedy] HomeController controller)
    {
        var actual = controller.SignIn(redirectUrl, origin, showHandler);

        actual.Should().NotBeNull();
        var viewResult = actual.Should().BeAssignableTo<ViewResult>();
        var viewModel = viewResult.Subject.Model.Should().BeAssignableTo<SigninViewModel>();
        viewModel.Subject.Continue.Should().Be(redirectUrl);
        viewModel.Subject.Origin.Should().Be(origin);
    }

    [Test, MoqAutoData]
    public async Task Post_SignIn_Invalid_ModelState_Return_To_SignIn(
        SigninViewModel viewModel,
        [Greedy] SignInHandler handler,
        [NoAutoProperties] HomeController controller)
    {
        viewModel = viewModel with
        {
            Password = string.Empty
        };
        controller.ModelState.AddModelError("Password", "Password is required");

        var actual = await controller.SignIn(viewModel, handler);

        actual.Should().NotBeNull();
        var viewResult = actual.Should().BeAssignableTo<ViewResult>();
        var resultViewModel = viewResult.Subject.Model.Should().BeAssignableTo<SigninViewModel>();
        resultViewModel.Subject.Should().BeEquivalentTo(viewModel);
    }

    [Test]
    [MoqInlineAutoData("some-string")]
    [MoqInlineAutoData("LE_11")]
    [MoqInlineAutoData("NL_22")]
    [MoqInlineAutoData("LE_AB_9999")]
    [MoqInlineAutoData("NL_CD_8888")]
    [MoqInlineAutoData("LE_1Z_9999")]
    [MoqInlineAutoData("NL_00_8888")]
    public async Task Post_SignIn_Invalid_UserId_Format_Return_Error(
        string userId,
        SigninViewModel viewModel,
        [Frozen] Mock<IGatewayUserService> gatewayUserService,
        [Greedy] SignInHandler handler,
        [NoAutoProperties] HomeController controller)
    {
        viewModel = viewModel with
        {
            UserId = userId
        };

        gatewayUserService
            .Setup(g => g.ValidateAsync(viewModel.UserId!, viewModel.Password!))
            .ReturnsAsync((GatewayUserResponse?)null)
            .Verifiable();

        var actual = await controller.SignIn(viewModel, handler);

        actual.Should().NotBeNull();
        actual.Should().BeAssignableTo<ViewResult>();
        controller.ModelState.Should().ContainKey(nameof(SigninViewModel.UserId));
        gatewayUserService.Verify();
        gatewayUserService.VerifyNoOtherCalls();
    }

    [Test]
    [MoqAutoData]
    public async Task Post_SignIn_With_ConventionPlusTicks_Finds_Existing_User_And_Does_Not_Create(
        SigninViewModel viewModel,
        GatewayUserResponse existingUser,
        [Frozen] Mock<IGatewayUserService> gatewayUserService,
        [Greedy] SignInHandler handler,
        [NoAutoProperties] HomeController controller)
    {
        var conventionPlusTicks = "LE_1_1000" + DateTime.UtcNow.Ticks;
        viewModel = viewModel with { UserId = conventionPlusTicks, Continue = "https://example.com/callback" };
        existingUser.GatewayID = conventionPlusTicks;
        gatewayUserService
            .Setup(g => g.ValidateAsync(conventionPlusTicks, viewModel.Password!))
            .ReturnsAsync(existingUser);

        var result = await controller.SignIn(viewModel, handler);

        result.Should().BeAssignableTo<RedirectResult>();
        gatewayUserService.Verify(g => g.ValidateAsync(conventionPlusTicks, viewModel.Password!), Times.Once);
        gatewayUserService.Verify(g => g.CreateGatewayUserAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    [MoqInlineAutoData("LE_99_9999")]
    [MoqInlineAutoData("NL_1_8888")]
    public async Task Post_SignIn_Valid_UserId_Format_Create_Gateway_User(
        string userId,
        SigninViewModel viewModel,
        [Frozen] Mock<IGatewayUserService> gatewayUserService,
        [Greedy] SignInHandler handler,
        [NoAutoProperties] HomeController controller)
    {
        viewModel = viewModel with
        {
            UserId = userId,
            Continue = "some-base.apprenticeships.education.gov.uk"
        };

        gatewayUserService
            .Setup(g => g.ValidateAsync(viewModel.UserId!, viewModel.Password!))
            .ReturnsAsync((GatewayUserResponse?)null)
            .Verifiable();

        var result = await controller.SignIn(viewModel, handler);

        result.Should().BeAssignableTo<RedirectResult>();
        gatewayUserService.Verify(x => x.CreateGatewayUserAsync(It.Is<string>(s => s.StartsWith(viewModel.UserId)), viewModel.Password!));
    }

    [Test]
    [MoqAutoData]
    public async Task Post_SignIn_Valid_LevyUserId_Create_Declarations(
        SigninViewModel viewModel,
        GatewayUserResponse gatewayUserResponse,
        [Frozen] Mock<IGatewayUserService> gatewayUserService,
        [Frozen] Mock<IFractionService> fractionService,
        [Frozen] Mock<IEmpRefService> empRefService,
        [Frozen] Mock<ILevyDeclarationService> levyDeclarationService,
        [Greedy] SignInHandler handler,
        [NoAutoProperties] HomeController controller)
    {
        const string userId = "LE_99_9999";
        viewModel = viewModel with
        {
            UserId = userId,
            Continue = "some-base.apprenticeships.education.gov.uk"
        };

        gatewayUserService
            .Setup(g => g.ValidateAsync(viewModel.UserId!, viewModel.Password!))
            .ReturnsAsync((GatewayUserResponse?)null)
            .Verifiable();

        gatewayUserService
            .Setup(service => service.ValidateAsync(It.Is<string>(u => u != userId && u.StartsWith(userId)), It.IsAny<string>()))
            .ReturnsAsync(gatewayUserResponse);

        var result = await controller.SignIn(viewModel, handler);

        result.Should().BeAssignableTo<RedirectResult>();
        empRefService.Verify(x => x.CreateEmpRefAsync(gatewayUserResponse.Empref));
        fractionService.Verify(x => x.CreateFractionAsync(gatewayUserResponse.Empref));
        levyDeclarationService.Verify(x => x.CreateDeclarationsAsync(gatewayUserResponse.Empref, 99, 9999));
    }
}
