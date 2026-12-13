using AppTravelGuide.Infrastructure.Repositories;
using BackendCarcass.Application.MasterData;
using BackendCarcass.Application.Repositories;
using BackendCarcass.Application.Rights;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace AppTravelGuide.Infrastructure.DependencyInjection;

// ReSharper disable once UnusedType.Global
public static class AppTravelGuideRepositoriesDependencyInjection
{
    public static IServiceCollection AddAppTravelGuideRepositories(this IServiceCollection services,
        ILogger? debugLogger)
    {
        debugLogger?.Information("{MethodName} Started", nameof(AddAppTravelGuideRepositories));

        //Carcass-ის უფლებები და მასტერდატა
        services.AddScoped<IUserRightsRepository, UserRightsRepository>();
        services.AddScoped<IMasterDataLoaderCreator, MasterDataLoaderCreator>();
        services.AddScoped<IReturnValuesLoaderCreator, ReturnValuesLoaderCreator>();
        services.AddScoped<ICarcassMasterDataRepository, TravelGuideMasterDataRepository>();

        debugLogger?.Information("{MethodName} Finished", nameof(AddAppTravelGuideRepositories));

        return services;
    }
}
