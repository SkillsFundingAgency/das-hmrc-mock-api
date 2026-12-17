using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SFA.DAS.HmrcMock.Application.Handlers;
using SFA.DAS.HmrcMock.Application.Handlers.ApprenticeshipLevy;
using SFA.DAS.HmrcMock.Application.Handlers.Fractions;
using SFA.DAS.HmrcMock.Application.Handlers.GetLevyDeclarations;
using SFA.DAS.HmrcMock.Application.Handlers.GrantScope;
using SFA.DAS.HmrcMock.Application.Handlers.OAuth;
using SFA.DAS.HmrcMock.Application.Handlers.SignIn;
using SFA.DAS.HmrcMock.Application.Handlers.TestData;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Application.TokenHandlers;
using SFA.DAS.HmrcMock.Domain.Configuration;
using SFA.DAS.HmrcMock.Domain.Interfaces;
using SFA.DAS.HmrcMock.Infrastructure.Sql;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Services;
using SFA.DAS.HmrcMock.Web.Actions;
using SFA.DAS.HmrcMock.Web.Services;

namespace SFA.DAS.HmrcMock.Web.AppStart;

[ExcludeFromCodeCoverage]
public static class AddServiceRegistrationExtension
{
    public static void AddServiceRegistration(this IServiceCollection services, string databaseType)
    {
        services.AddTransient<IDateTimeService, DateTimeService>();
        services.AddScoped<GatewayUserAction>();
        services.AddScoped<ICreateAccessTokenHandler, CreateAccessTokenHandler>();
        services.AddScoped<AccessTokenUserResolver>();
        services.AddScoped<IGetLevyDeclarationsHandler, GetLevyDeclarationsHandler>();
        services.AddScoped<IShowSignInHandler, ShowSignInHandler>();
        services.AddScoped<ISignInHandler, SignInHandler>();
        services.AddScoped<IGetFractionsHandler, GetFractionsHandler>();
        services.AddScoped<IGetFractionCalculationDateHandler, GetFractionCalculationDateHandler>();
        services.AddScoped<IGetRootHandler, GetRootHandler>();
        services.AddScoped<IGetEmpRefHandler, GetEmpRefHandler>();
        services.AddScoped<IAuthorizeHandler, AuthorizeHandler>();
        services.AddScoped<IIssueAccessTokenHandler, IssueAccessTokenHandler>();
        services.AddScoped<IGrantScopeHandler, GrantScopeHandler>();
        services.AddScoped<IShowGrantScopeHandler, ShowGrantScopeHandler>();
        services.AddScoped<ICancelGrantScopeHandler, CancelGrantScopeHandler>();
        services.AddScoped<IGetGrantScopeSignInRedirectHandler, GetGrantScopeSignInRedirectHandler>();
        services.AddScoped<ISeedEmpRefHandler, SeedEmpRefHandler>();
        services.AddScoped<ISeedDeclarationsHandler, SeedDeclarationsHandler>();
        services.AddScoped<IDeleteSeededEmpRefHandler, DeleteSeededEmpRefHandler>();

        switch (databaseType)
        {
            case StoreType.Mongo:
                AddMongoStore(services);
                break;
            case StoreType.Sql:
                AddSqlStore(services);
                break;
            default:
                throw new InvalidOperationException(
                    $"Unknown {nameof(HmrcMockConfiguration.DatabaseType)} '{databaseType}'. Expected '{StoreType.Mongo}' or '{StoreType.Sql}'.");
        }
    }

    private static void AddMongoStore(IServiceCollection services)
    {
        services.AddScoped<IGatewayUserService, MongoGatewayUserService>();
        services.AddScoped<IScopeService, MongoScopeService>();
        services.AddScoped<IClientService, MongoClientService>();
        services.AddScoped<IAuthRequestService, MongoAuthRequestService>();
        services.AddScoped<IAuthCodeService, MongoAuthCodeService>();
        services.AddScoped<IAuthRecordService, MongoAuthRecordService>();
        services.AddScoped<IEmpRefService, MongoEmpRefService>();
        services.AddScoped<IFractionCalcService, MongoFractionCalcService>();
        services.AddScoped<IFractionService, MongoFractionService>();
        services.AddScoped<ILevyDeclarationService, MongoLevyDeclarationService>();
        services.AddScoped<ITestDataSeeder, MongoTestDataSeeder>();
        services.AddSingleton<IMongoDatabase>(provider =>
        {
            var mongoDbOptions = provider.GetRequiredService<IOptions<MongoDbOptions>>().Value;
            var mongoUrl = new MongoUrl(mongoDbOptions.ConnectionString);
            var mongoClient = new MongoClient(mongoUrl);
            return mongoClient.GetDatabase(mongoUrl.DatabaseName);
        });
    }

    private static void AddSqlStore(IServiceCollection services)
    {
        services.AddDbContext<HmrcMockDbContext>((provider, options) =>
        {
            var sqlOptions = provider.GetRequiredService<IOptions<SqlDbOptions>>().Value;
            options.UseSqlServer(sqlOptions.ConnectionString);
        });

        services.AddScoped<IGatewayUserService, EfGatewayUserService>();
        services.AddScoped<IScopeService, EfScopeService>();
        services.AddScoped<IClientService, EfClientService>();
        services.AddScoped<IAuthRequestService, EfAuthRequestService>();
        services.AddScoped<IAuthCodeService, EfAuthCodeService>();
        services.AddScoped<IAuthRecordService, EfAuthRecordService>();
        services.AddScoped<IEmpRefService, EfEmpRefService>();
        services.AddScoped<IFractionCalcService, EfFractionCalcService>();
        services.AddScoped<IFractionService, EfFractionService>();
        services.AddScoped<ILevyDeclarationService, EfLevyDeclarationService>();
        services.AddScoped<ITestDataSeeder, EfTestDataSeeder>();
    }
}
