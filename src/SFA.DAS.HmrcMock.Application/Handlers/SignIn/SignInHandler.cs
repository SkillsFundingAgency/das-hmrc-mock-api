using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using SFA.DAS.HmrcMock.Application.Services;

namespace SFA.DAS.HmrcMock.Application.Handlers.SignIn;

public interface ISignInHandler
{
    Task<GatewayUserResponse?> HandleAsync(string userId, string userPassword);
}

public class SignInHandler(
    IGatewayUserService gatewayUserService,
    IFractionService fractionService,
    ILevyDeclarationService levyDeclarationService,
    IEmpRefService empRefService,
    IDistributedCache cache,
    ILogger<SignInHandler> logger) : ISignInHandler
{
    private const string LevyAccountIdentifier = "LE";
    private const string ValidatedUserKey = "ValidatedUserKey";
    private const string ShortConventionPattern = @"^(NL|LE)_[1-9][0-9]?_[0-9]{1,9}$";

    public async Task<GatewayUserResponse?> HandleAsync(string userId, string userPassword)
    {
        var validationResult = await CheckOrCreate(userId, userPassword);

        logger.LogInformation("SignIn - ValidationResult: {ValidationResult}", JsonSerializer.Serialize(validationResult));

        if (validationResult == null) return null;

        await cache.SetStringAsync(ValidatedUserKey, validationResult.GatewayID);
        logger.LogInformation("Set Cache entry: {GatewayId}", JsonSerializer.Serialize(validationResult.GatewayID));

        return validationResult;
    }

    private async Task<GatewayUserResponse?> CheckOrCreate(string userId, string userPassword)
    {
        var validUser = await gatewayUserService.ValidateAsync(userId, userPassword);
        if (validUser != null)
        {
            return validUser;
        }

        if (!Regex.IsMatch(userId, ShortConventionPattern, RegexOptions.None, TimeSpan.FromSeconds(10)))
        {
            return null;
        }

        var splitDetails = userId.Split("_");
        var shouldCreateDeclarations = splitDetails[0] == LevyAccountIdentifier;
        _ = int.TryParse(splitDetails[1], out var numberOfDeclarations);
        _ = long.TryParse(splitDetails[2], out var declarationAmount);

        var gatewayId = userId + DateTime.UtcNow.Ticks;
        await gatewayUserService.CreateGatewayUserAsync(gatewayId, userPassword);

        validUser = await gatewayUserService.ValidateAsync(gatewayId, userPassword);

        await fractionService.CreateFractionAsync(validUser!.Empref);
        await empRefService.CreateEmpRefAsync(validUser.Empref);

        if (shouldCreateDeclarations)
        {
            await levyDeclarationService.CreateDeclarationsAsync(
                validUser.Empref,
                numberOfDeclarations,
                declarationAmount);
        }

        return validUser;
    }
}
