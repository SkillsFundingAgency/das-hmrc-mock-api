using System.Text.Json;
using Microsoft.Extensions.Logging;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Application.TokenHandlers;

namespace SFA.DAS.HmrcMock.Application.Handlers.OAuth;

public interface IAuthorizeHandler
{
    Task<HandlerResult<string>> HandleAsync(string scopeName, string? clientId, string redirectUri);
}

public class AuthorizeHandler(
    IClientService clientService,
    IScopeService scopeService,
    IAuthRequestService authRequestService,
    ILogger<AuthorizeHandler> logger) : IAuthorizeHandler
{
    public async Task<HandlerResult<string>> HandleAsync(string scopeName, string? clientId, string redirectUri)
    {
        logger.LogInformation("Authorize - {Request}", JsonSerializer.Serialize(new { scopeName, clientId, redirectUri }));

        var client = await clientService.GetById(clientId);
        if (client == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown client id");

        var scope = await scopeService.GetByName(scopeName);
        if (scope == null) return HandlerResult<string>.Fail(HandlerOutcome.BadRequest, "Unknown scope");

        var authRequest = new AuthRequest
        {
            Scope = scopeName,
            ClientId = clientId,
            RedirectUri = redirectUri,
            CreationDate = DateTime.Now
        };

        var id = await authRequestService.Save(authRequest);
        return HandlerResult<string>.Ok(id);
    }
}

public interface IIssueAccessTokenHandler
{
    Task<HandlerResult<AccessToken>> HandleAsync(string grantType, string? clientId, string? clientSecret, string? code, string? refreshToken);
}

public class IssueAccessTokenHandler(
    ICreateAccessTokenHandler createAccessTokenHandler,
    IAuthCodeService authCodeService,
    IClientService clientService,
    ILogger<IssueAccessTokenHandler> logger) : IIssueAccessTokenHandler
{
    private const string Scope = "read:apprenticeship-levy";
    private const string PaUserId = "pa-user";
    private const int AuthCodeExpirySeconds = 4 * 60 * 60;

    public async Task<HandlerResult<AccessToken>> HandleAsync(string grantType, string? clientId, string? clientSecret, string? code, string? refreshToken)
    {
        logger.LogInformation("AccessToken - grant_type {GrantType}", grantType);

        return grantType switch
        {
            "authorization_code" => await HandleAuthorizationCodeAsync(code),
            "refresh_token" => await HandleRefreshTokenAsync(refreshToken),
            "client_credentials" => await HandleClientCredentialsAsync(clientId, clientSecret),
            _ => HandlerResult<AccessToken>.Fail(HandlerOutcome.BadRequest, new { error = "unsupported_grant_type" })
        };
    }

    private async Task<HandlerResult<AccessToken>> HandleAuthorizationCodeAsync(string? code)
    {
        if (string.IsNullOrEmpty(code))
        {
            return HandlerResult<AccessToken>.Fail(HandlerOutcome.BadRequest, "Invalid request. Code is missing.");
        }

        var authCodeRecord = await authCodeService.Find(code);
        if (authCodeRecord == null)
        {
            return HandlerResult<AccessToken>.Fail(HandlerOutcome.BadRequest, "Invalid code.");
        }

        var accessToken = await createAccessTokenHandler.CreateAccessTokenAsync(authCodeRecord);
        return HandlerResult<AccessToken>.Ok(accessToken);
    }

    private async Task<HandlerResult<AccessToken>> HandleRefreshTokenAsync(string? refreshToken)
    {
        if (refreshToken == null) return HandlerResult<AccessToken>.Fail(HandlerOutcome.NoContent);

        var accessToken = await createAccessTokenHandler.RefreshAccessTokenAsync(refreshToken);
        return HandlerResult<AccessToken>.Ok(accessToken);
    }

    private async Task<HandlerResult<AccessToken>> HandleClientCredentialsAsync(string? clientId, string? clientSecret)
    {
        if (clientId == null || clientSecret == null) return HandlerResult<AccessToken>.Fail(HandlerOutcome.NoContent);

        var client = await clientService.GetById(clientId);
        if (client is not { PrivilegedAccess: true }) return HandlerResult<AccessToken>.Fail(HandlerOutcome.NoContent);

        var authCodeRecord = new AuthCodeRow
        {
            ClientId = client.ClientId,
            Scope = Scope,
            GatewayUserId = PaUserId
        };

        var accessToken = await createAccessTokenHandler.CreateAccessTokenAsync(authCodeRecord);

        logger.LogInformation("Creating auth code {AccessToken}", accessToken.Token);
        var authCode = new AuthCodeRow
        {
            AuthorizationCode = accessToken.Token,
            GatewayUserId = PaUserId,
            ClientId = client.ClientId,
            IssueDateTime = DateTime.UtcNow,
            Scope = Scope,
            ExpirationSeconds = AuthCodeExpirySeconds,
            RedirectUri = ""
        };

        await authCodeService.Insert(authCode);
        return HandlerResult<AccessToken>.Ok(accessToken);
    }
}
