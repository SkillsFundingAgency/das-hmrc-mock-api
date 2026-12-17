using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SFA.DAS.HmrcMock.Application.Handlers.OAuth;
using SFA.DAS.HmrcMock.Web.Extensions;

namespace SFA.DAS.HmrcMock.Web.Controllers.API;

[Route("api/[controller]")]
[ApiController]
public class OAuthController : Controller
{
    [HttpGet("authorize")]
    public async Task<IActionResult> Authorize(
        [FromQuery(Name = "scope")] string scopeName,
        [FromQuery(Name = "client_id")] string? clientId,
        [FromQuery(Name = "redirect_uri")] string redirectUri,
        [FromServices] IAuthorizeHandler handler)
    {
        var result = await handler.HandleAsync(scopeName, clientId, redirectUri);
        return result.ToActionResult(authId => Redirect($"/api/GrantScope/{authId}"));
    }

    [HttpPost("authorize")]
    public async Task<IActionResult> AuthorizePost(
        [FromBody] AuthorizePostParams parameters,
        [FromServices] IAuthorizeHandler handler)
    {
        var result = await handler.HandleAsync(parameters.ScopeName, parameters.ClientId, parameters.RedirectUri);
        return result.ToActionResult(authId => Redirect($"/api/GrantScope/{authId}"));
    }

    [HttpPost("token")]
    public async Task<IActionResult> AccessToken(
        [FromBody] TokenRequestModel tokenRequest,
        [FromServices] IIssueAccessTokenHandler handler)
    {
        var result = await handler.HandleAsync(
            tokenRequest.GrantType,
            tokenRequest.ClientId,
            tokenRequest.ClientSecret,
            tokenRequest.Code,
            tokenRequest.RefreshToken);

        return result.ToActionResult(accessToken => Ok(accessToken));
    }
}

public class TokenRequestModel
{
    [JsonProperty("client_secret")]
    public string ClientSecret { get; set; }

    [JsonProperty("client_id")]
    public string ClientId { get; set; }

    [JsonProperty("grant_type")]
    public string GrantType { get; set; }

    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("refresh_token")]
    public string? RefreshToken { get; set; }
}

public class AuthorizePostParams
{
    public string ScopeName { get; set; }
    public string? ClientId { get; set; }
    public string RedirectUri { get; set; }
}
