using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace SFA.DAS.HmrcMock.Web.Extensions;

public static class HttpContextAccessTokenExtensions
{
    public static string? GetAccessToken(this HttpContext httpContext)
    {
        if (!httpContext.Request.Headers.TryGetValue("Authorization", out var authHeader)) return null;
        return AuthenticationHeaderValue.TryParse(authHeader, out var header) ? header.Parameter : null;
    }
}
