using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers;

public class AccessTokenUserResolver(
    IAuthRecordService authRecordService,
    IGatewayUserService gatewayUserService)
{
    public async Task<GatewayUserResponse?> ResolveAsync(string? accessToken)
    {
        if (string.IsNullOrEmpty(accessToken)) return null;

        var authRecord = await authRecordService.Find(accessToken);
        if (authRecord == null) return null;

        return await gatewayUserService.GetByGatewayIdAsync(authRecord.GatewayId);
    }
}
