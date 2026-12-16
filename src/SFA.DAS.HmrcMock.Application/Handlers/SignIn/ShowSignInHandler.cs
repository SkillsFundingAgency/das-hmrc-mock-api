using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace SFA.DAS.HmrcMock.Application.Handlers.SignIn;

public interface IShowSignInHandler
{
    SignInPage Handle(string? redirectUrl, string? origin);
}

public sealed record SignInPage(string? Continue, string? Origin);

public class ShowSignInHandler(ILogger<ShowSignInHandler> logger) : IShowSignInHandler
{
    public SignInPage Handle(string? redirectUrl, string? origin)
    {
        logger.LogInformation("SignIn - {Request}", JsonSerializer.Serialize(new { redirectUrl, origin }));
        return new SignInPage(redirectUrl, origin);
    }
}
