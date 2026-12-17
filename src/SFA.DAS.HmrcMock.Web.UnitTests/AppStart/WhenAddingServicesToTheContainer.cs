using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using SFA.DAS.HmrcMock.Application.Services;
using SFA.DAS.HmrcMock.Domain.Configuration;
using SFA.DAS.HmrcMock.Domain.Interfaces;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Services;
using SFA.DAS.HmrcMock.Web.AppStart;

namespace SFA.DAS.HmrcMock.Web.UnitTests.AppStart;

public class WhenAddingServicesToTheContainer
{
    [TestCase(typeof(IDateTimeService))]
    public void Then_The_Dependencies_Are_Correctly_Resolved(Type toResolve)
    {
        var serviceCollection = new ServiceCollection();
        SetupServiceCollection(serviceCollection, StoreType.Mongo);
        var provider = serviceCollection.BuildServiceProvider();

        var type = provider.GetService(toResolve);
        Assert.That(type, Is.Not.Null);
    }

    [Test]
    public void Then_Mongo_Is_Registered_When_DatabaseType_Is_Mongo()
    {
        var serviceCollection = new ServiceCollection();
        SetupServiceCollection(serviceCollection, StoreType.Mongo);

        Assert.That(ImplementationOf<IGatewayUserService>(serviceCollection), Is.EqualTo(typeof(MongoGatewayUserService)));
    }

    [Test]
    public void Then_Sql_Is_Registered_When_DatabaseType_Is_Sql()
    {
        var serviceCollection = new ServiceCollection();
        SetupServiceCollection(serviceCollection, StoreType.Sql);

        Assert.That(ImplementationOf<IGatewayUserService>(serviceCollection), Is.EqualTo(typeof(EfGatewayUserService)));
        Assert.That(ImplementationOf<ILevyDeclarationService>(serviceCollection), Is.EqualTo(typeof(EfLevyDeclarationService)));
    }

    [Test]
    public void Then_An_Unknown_DatabaseType_Throws()
    {
        var serviceCollection = new ServiceCollection();

        Assert.That(() => SetupServiceCollection(serviceCollection, "Cosmos"),
            Throws.TypeOf<InvalidOperationException>().With.Message.Contains("Cosmos"));
    }

    private static Type? ImplementationOf<TService>(IServiceCollection services)
    {
        return services.Single(d => d.ServiceType == typeof(TService)).ImplementationType;
    }

    private static void SetupServiceCollection(ServiceCollection serviceCollection, string databaseType)
    {
        var configuration = GenerateConfiguration();

        serviceCollection.AddSingleton(Mock.Of<IWebHostEnvironment>());
        serviceCollection.AddSingleton(Mock.Of<IConfiguration>());
        serviceCollection.AddConfigurationOptions(configuration);
        serviceCollection.AddDistributedMemoryCache();
        serviceCollection.AddServiceRegistration(databaseType);
    }

    private static IConfigurationRoot GenerateConfiguration()
    {
        var configSource = new MemoryConfigurationSource
        {
            InitialData = new List<KeyValuePair<string, string?>>
            {
            }
        };

        var provider = new MemoryConfigurationProvider(configSource);

        return new ConfigurationRoot(new List<IConfigurationProvider> { provider });
    }
}
