using System;
using System.Collections.Generic;
using System.Linq;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Infrastructure.DependencyInjection;
using AppTravelGuide.Infrastructure.Repositories;
using AppTravelGuide.Infrastructure.Storage;
using BackendCarcass.Application.MasterData;
using BackendCarcass.Application.Repositories;
using BackendCarcass.Application.Rights;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Serilog;
using TravelGuideCore.Application.RecommendedVisits;
using TravelGuideCore.Application.Visits;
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

    // the queries and commands shared with the CLI work on the request's database context, so all are scoped
    [Fact]
    public void AddAppTravelGuideRepositories_RegistersTheSharedQueriesAndTheRepositoriesAsScoped()
    {
        var services = new ServiceCollection();

        services.AddAppTravelGuideRepositories(null);

        AssertScoped<RecommendedVisitsQueries, RecommendedVisitsQueries>(services);
        AssertScoped<VisitsQueries, VisitsQueries>(services);
        AssertScoped<VisitsCommands, VisitsCommands>(services);
        AssertScoped<IRoutesRepository, RoutesRepository>(services);
        AssertScoped<IVisitsRepository, VisitsRepository>(services);
    }

    [Fact]
    public void AddAppTravelGuideRepositories_LogsTheStartAndTheEnd()
    {
        var logger = new Mock<ILogger>();

        new ServiceCollection().AddAppTravelGuideRepositories(logger.Object);

        logger.Verify(l => l.Information("{MethodName} Started", "AddAppTravelGuideRepositories"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Finished", "AddAppTravelGuideRepositories"), Times.Once);
    }

    [Fact]
    public void AddVisitImageStorage_TakesTheFolderFromTheConfiguration()
    {
        var services = new ServiceCollection();

        IServiceCollection returned = services.AddVisitImageStorage(null, Configuration("D:\\TravelGuideImages"));

        Assert.Same(services, returned);
        using ServiceProvider provider = services.BuildServiceProvider();
        Assert.Equal("D:\\TravelGuideImages", provider.GetRequiredService<VisitImagesSettings>().FolderPath);
        Assert.IsType<VisitImageStorage>(provider.GetRequiredService<IVisitImageStorage>());
    }

    // an already registered clock (a test's) is kept
    [Fact]
    public void AddVisitImageStorage_KeepsARegisteredTimeProvider()
    {
        var services = new ServiceCollection();
        TimeProvider clock = new Mock<TimeProvider>().Object;
        services.AddSingleton(clock);

        services.AddVisitImageStorage(null, Configuration("D:\\TravelGuideImages"));

        using ServiceProvider provider = services.BuildServiceProvider();
        Assert.Same(clock, provider.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public void AddVisitImageStorage_LogsTheStartAndTheEnd()
    {
        var logger = new Mock<ILogger>();

        new ServiceCollection().AddVisitImageStorage(logger.Object, Configuration(null));

        logger.Verify(l => l.Information("{MethodName} Started", "AddVisitImageStorage"), Times.Once);
        logger.Verify(l => l.Information("{MethodName} Finished", "AddVisitImageStorage"), Times.Once);
    }

    private static IConfiguration Configuration(string? folderPath)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["VisitImages:FolderPath"] = folderPath })
            .Build();
    }

    private static void AssertScoped<TService, TImplementation>(ServiceCollection services)
    {
        Assert.Contains(services,
            descriptor => descriptor.ServiceType == typeof(TService) &&
                          descriptor.ImplementationType == typeof(TImplementation) &&
                          descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Single(services, descriptor => descriptor.ServiceType == typeof(TService));
    }
}
