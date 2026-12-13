using System;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Infrastructure.Repositories;
using AppTravelGuide.Infrastructure.Storage;
using BackendCarcass.Application.MasterData;
using BackendCarcass.Application.Repositories;
using BackendCarcass.Application.Rights;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;
using TravelGuideCore.Application.RecommendedVisits;
using TravelGuideCore.Application.Visits;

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

        //TravelGuideCore.Application-ის საერთო მოთხოვნები და ბრძანებები (CLI-იც მათ იყენებს) და მათზე აგებული
        //რეპოზიტორიები; ბაზის კონტექსტი მოთხოვნისაა, ამიტომ ყველა scoped-ია
        services.AddScoped<RecommendedVisitsQueries>();
        services.AddScoped<VisitsQueries>();
        services.AddScoped<VisitsCommands>();
        services.AddScoped<IRoutesRepository, RoutesRepository>();
        services.AddScoped<IVisitsRepository, VisitsRepository>();

        debugLogger?.Information("{MethodName} Finished", nameof(AddAppTravelGuideRepositories));

        return services;
    }

    //ვიზიტების სურათების საქაღალდე კონფიგურაციის VisitImages:FolderPath-იდან (CLI-ის ImagesFolderPath-ის იგივე)
    public static IServiceCollection AddVisitImageStorage(this IServiceCollection services, ILogger? debugLogger,
        IConfiguration configuration)
    {
        debugLogger?.Information("{MethodName} Started", nameof(AddVisitImageStorage));

        services.AddSingleton(new VisitImagesSettings
        {
            FolderPath = configuration[$"{VisitImagesSettings.SectionName}:{nameof(VisitImagesSettings.FolderPath)}"]
        });
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IVisitImageStorage, VisitImageStorage>();

        debugLogger?.Information("{MethodName} Finished", nameof(AddVisitImageStorage));

        return services;
    }
}
