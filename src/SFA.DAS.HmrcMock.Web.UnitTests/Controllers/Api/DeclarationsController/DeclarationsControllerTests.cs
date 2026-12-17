using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Handlers.GetLevyDeclarations;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Web.Controllers.API;

namespace SFA.DAS.HmrcMock.Web.UnitTests.Controllers.Api;

public class DeclarationsControllerTests
{
    private const string TestEmpRef = "123/ABC";

    [Test]
    public async Task LevyDeclarations_ShouldReturnBadRequest_WhenHandlerReturnsNull()
    {
        var handler = new Mock<IGetLevyDeclarationsHandler>();
        handler.Setup(h => h.HandleAsync(It.IsAny<string?>(), TestEmpRef, null, null))
            .ReturnsAsync((LevyDeclarationResponse?)null);

        var controller = CreateController("Bearer testToken");

        var result = await controller.LevyDeclarations(TestEmpRef, null, null, handler.Object);

        result.Should().BeOfType<BadRequestResult>();
    }

    [Test]
    public async Task LevyDeclarations_ShouldPassNoToken_WhenAuthorizationHeaderIsMissing()
    {
        var handler = new Mock<IGetLevyDeclarationsHandler>();
        handler.Setup(h => h.HandleAsync(null, TestEmpRef, null, null))
            .ReturnsAsync((LevyDeclarationResponse?)null)
            .Verifiable();

        var controller = CreateController(authorization: null);

        var result = await controller.LevyDeclarations(TestEmpRef, null, null, handler.Object);

        result.Should().BeOfType<BadRequestResult>();
        handler.Verify();
    }

    [Test]
    public async Task LevyDeclarations_ShouldReturnOk_WhenHandlerReturnsAnEmptyList()
    {
        var empty = new LevyDeclarationResponse { EmpRef = TestEmpRef, Declarations = [] };
        var handler = new Mock<IGetLevyDeclarationsHandler>();
        handler.Setup(h => h.HandleAsync(It.IsAny<string?>(), TestEmpRef, null, null)).ReturnsAsync(empty);

        var controller = CreateController("Bearer testToken");

        var result = await controller.LevyDeclarations(TestEmpRef, null, null, handler.Object);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(empty);
        empty.Declarations.Should().BeEmpty();
    }

    [Test]
    public async Task LevyDeclarations_ShouldDecodeEmpRefAndPassDates()
    {
        var from = new DateTime(2024, 1, 1);
        var to = new DateTime(2025, 1, 1);
        var handler = new Mock<IGetLevyDeclarationsHandler>();
        handler.Setup(h => h.HandleAsync("testToken", "123/ABC", from, to))
            .ReturnsAsync(new LevyDeclarationResponse { EmpRef = "123/ABC", Declarations = [] })
            .Verifiable();

        var controller = CreateController("Bearer testToken");

        await controller.LevyDeclarations("123%2FABC", from, to, handler.Object);

        handler.Verify();
    }

    private static DeclarationsController CreateController(string? authorization)
    {
        var httpContext = new DefaultHttpContext();
        if (authorization != null)
        {
            httpContext.Request.Headers.Authorization = authorization;
        }

        return new DeclarationsController
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }
}
