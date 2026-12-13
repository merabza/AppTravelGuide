using AppTravelGuide.Infrastructure.DependencyInjection;
using AppTravelGuide.Infrastructure.Repositories;
using BackendCarcass.Application.MasterData;
using BackendCarcass.Application.Repositories;
using BackendCarcass.Application.Rights;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Serilog;
using Xunit;

namespace AppTravelGuide.Tests.DependencyInjection;

public sealed class AppTravelGuideRepositoriesDependencyInjectionTests
{
    [Fact]
    public void AddAppTravelGuideRepositories_RegistersTheCarcassRightsAndMasterDataServicesAsScoped()
    {
        var services = new ServiceCollection();

        IServiceCollection returned = services.AddAppTravelGuideRepositories(null);

        Assert.Same(services, returned);
        AssertScoped<IUserRightsRepository, UserRightsRepository>(services);
        AssertScoped<IMasterDataLoaderCreator, MasterDataLoaderCreator>(services);
        AssertScoped<IReturnValuesLoaderCreator, ReturnValuesLoaderCreator>(services);
        AssertScoped<ICarcassMasterDataRepository, TravelGuideMasterDataRepository>(services);
    }

    [Fact]
    public void AddAppTravelGuideRepositories_LogsTheStartAndTheEnd()
    {
        var logger = new Mock<ILogger>();

        new ServiceCollection().AddAppTravelGuideRepositories(logger.Object);

        logger.Verify(l => l.Information("{MethodName} Started", "AddAppTravelGuideRepositories"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Finished", "AddAppTravelGuideRepositories"), Times.Once);
    }

    private static void AssertScoped<TService, TImplementation>(ServiceCollection services)
    {
        Assert.Contains(services,
            descriptor => descriptor.ServiceType == typeof(TService) &&
                          descriptor.ImplementationType == typeof(TImplementation) &&
                          descriptor.Lifetime == ServiceLifetime.Scoped);
    }
}
