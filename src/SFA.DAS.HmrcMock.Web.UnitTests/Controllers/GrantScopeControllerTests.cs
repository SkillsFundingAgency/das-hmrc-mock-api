using AutoFixture.NUnit3;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Handlers.GrantScope;
using SFA.DAS.HmrcMock.Web.Controllers;
using SFA.DAS.Testing.AutoFixture;

namespace SFA.DAS.HmrcMock.Web.UnitTests.Controllers;

public class GrantScopeControllerTests
{
    [Test, MoqAutoData]
    public void Get_Show_Redirect_With_AuthId(
        [Greedy] GetGrantScopeSignInRedirectHandler handler,
        [Greedy] GrantScopeController controller)
    {
        const string authId = "c29tZS1hdXRoLWlk";

        var actual = controller.Show(authId, handler);

        actual.Should().NotBeNull();
        var redirectResult = actual.Should().BeAssignableTo<RedirectResult>();
        redirectResult.Subject.Url.Should()
            .Be("/gg/sign-in?continue=/oauth/grantscope?auth_id=c29tZS1hdXRoLWlk&origin=oauth-frontend");
    }
}
