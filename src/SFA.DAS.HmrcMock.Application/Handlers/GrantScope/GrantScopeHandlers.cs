using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Polly;
using SFA.DAS.HmrcMock.Application.Helpers;
using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.GrantScope;

public interface IGrantScopeHandler
{
    Task<HandlerResult<string>> HandleAsync(string authId);
}

public class GrantScopeHandler(
    IAuthRequestService authRequestService,
    IAuthCodeService authCodeService,
    IDistributedCache cache,
    ILogger<GrantScopeHandler> logger) : IGrantScopeHandler
{
    private const string ValidatedUserKey = "ValidatedUserKey";
    private const int AuthCodeExpirySeconds = 4 * 60 * 60;

    private static readonly IAsyncPolicy<string> ValidatedUserRetryPolicy = Policy<string>
        .HandleResult(result => result == null)
        .WaitAndRetryAsync(2, retryAttempt => TimeSpan.FromMilliseconds(100 * retryAttempt));

    public async Task<HandlerResult<string>> HandleAsync(string authId)
    {
        logger.LogInformation("GrantScope - {AuthId}", JsonSerializer.Serialize(authId));

        var auth = await authRequestService.Delete(authId);
        if (auth == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown auth id");

        var validatedUser = await GetValidatedUserFromCacheAsync();
        if (validatedUser == null)
        {
            logger.LogInformation("Unable to retrieve validated user from cache after retries.");
            return HandlerResult<string>.Fail(HandlerOutcome.InternalError);
        }

        logger.LogInformation("GrantScope validated user - {User}", JsonSerializer.Serialize(validatedUser));

        var authCode = new AuthCodeRow
        {
            AuthorizationCode = TokenService.GenerateToken(),
            GatewayUserId = validatedUser,
            ClientId = auth.ClientId,
            IssueDateTime = DateTime.UtcNow,
            Scope = auth.Scope,
            ExpirationSeconds = AuthCodeExpirySeconds,
            RedirectUri = ""
        };

        logger.LogInformation("GrantScope inserting authcode - {AuthCode}", JsonSerializer.Serialize(authCode));
        await authCodeService.Insert(authCode);

        var uri = $"{auth.RedirectUri}?code={authCode.AuthorizationCode}";

        logger.LogInformation("GrantScope removing cache item");
        await cache.RemoveAsync(ValidatedUserKey);

        return HandlerResult<string>.Ok(uri);
    }

    private async Task<string?> GetValidatedUserFromCacheAsync()
    {
        return await ValidatedUserRetryPolicy.ExecuteAsync(async () => await cache.GetStringAsync(ValidatedUserKey));
    }
}

public interface IShowGrantScopeHandler
{
    Task<HandlerResult<string>> HandleAsync(string authId);
}

public class ShowGrantScopeHandler(
    IAuthRequestService authRequestService,
    IScopeService scopeService,
    IGrantScopeHandler grantScopeHandler) : IShowGrantScopeHandler
{
    public async Task<HandlerResult<string>> HandleAsync(string authId)
    {
        var auth = await authRequestService.Get(authId);
        if (auth == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown auth id");

        var scope = await scopeService.GetByName(auth.Scope);
        if (scope == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown scope");

        return await grantScopeHandler.HandleAsync(auth.Id.ToString());
    }
}

public interface ICancelGrantScopeHandler
{
    Task<HandlerResult<string>> HandleAsync(string authId);
}

public class CancelGrantScopeHandler(IAuthRequestService authRequestService, ILogger<CancelGrantScopeHandler> logger) : ICancelGrantScopeHandler
{
    public async Task<HandlerResult<string>> HandleAsync(string authId)
    {
        logger.LogInformation("Cancel - {AuthId}", JsonSerializer.Serialize(authId));

        var auth = await authRequestService.Delete(authId);
        if (auth == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown auth id");

        return HandlerResult<string>.Ok(
            $"{auth.RedirectUri}?error=access_denied&error_description=user+denied+the+authorization&error_code=USER_DENIED_AUTHORIZATION");
    }
}

public interface IGetGrantScopeSignInRedirectHandler
{
    string Handle(string authId);
}

public class GetGrantScopeSignInRedirectHandler(ILogger<GetGrantScopeSignInRedirectHandler> logger) : IGetGrantScopeSignInRedirectHandler
{
    public string Handle(string authId)
    {
        var redirectUri = $"/gg/sign-in?continue=/oauth/grantscope?auth_id={authId}&origin=oauth-frontend";

        logger.LogInformation("API_Show - {RedirectUri}", redirectUri);
        return redirectUri;
    }
}
