using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Routes.GetRecommendedPlaces;
using AppTravelGuide.Application.Routes.GetRoadTimeIntervals;
using AppTravelGuide.Application.Routes.GetStartPoints;
using AppTravelGuide.WebApi.Filters;
using AppTravelGuideShared.Contracts.Models;
using AppTravelGuideShared.Contracts.V1.Routes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Serilog;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using TravelGuideCore.Domain.FromPointModels;
using TravelGuideCore.Domain.MinDistanceTimeModels;
using TravelGuideCore.Domain.PlaceModels;
using WebSystemTools.WebApi.Abstractions.Infrastructure;

namespace AppTravelGuide.WebApi.Endpoints.V1;

//მარშრუტების სია: საწყისი წერტილები, გზის დროის ინტერვალები და ინტერვალში მოხვედრილი ადგილები. თითო ჯგუფი თავისი
//ცხრილის ნახვის უფლებას ამოწმებს; მარშრუტების მენიუს პუნქტის როლს სამივეზე აქვს უფლება (Menu|Routes|DataTypes|...)
// ReSharper disable once UnusedType.Global
public static class RouteEndpoints
{
    public static bool UseRouteEndpoints(this IEndpointRouteBuilder endpoints, ILogger? debugLogger)
    {
        debugLogger?.Information("{MethodName} Started", nameof(UseRouteEndpoints));

        RouteGroupBuilder startPoints = endpoints
            .MapGroup(ApiRoutes.ApiBase + ApiRoutes.StartPointsRoute.StartPointsBase).RequireAuthorization()
            .AddEndpointFilter(new TableRightsFilter<FromPointModel>());
        startPoints.MapGet(ApiRoutes.StartPointsRoute.GetStartPoints, GetStartPoints);

        RouteGroupBuilder roadTimeIntervals = endpoints
            .MapGroup(ApiRoutes.ApiBase + ApiRoutes.RoadTimeIntervalsRoute.RoadTimeIntervalsBase)
            .RequireAuthorization().AddEndpointFilter(new TableRightsFilter<MinDistanceTimeModel>());
        roadTimeIntervals.MapGet(ApiRoutes.RoadTimeIntervalsRoute.GetRoadTimeIntervals, GetRoadTimeIntervals);

        RouteGroupBuilder recommendedPlaces = endpoints
            .MapGroup(ApiRoutes.ApiBase + ApiRoutes.RecommendedPlacesRoute.RecommendedPlacesBase)
            .RequireAuthorization().AddEndpointFilter(new TableRightsFilter<PlaceModel>());
        recommendedPlaces.MapGet(ApiRoutes.RecommendedPlacesRoute.GetRecommendedPlaces, GetRecommendedPlaces);

        debugLogger?.Information("{MethodName} Finished", nameof(UseRouteEndpoints));

        return true;
    }

    // GET api/v1/startpoints
    public static async Task<Results<Ok<List<StartPointModel>>, ProblemHttpResult>> GetStartPoints(
        IQueryHandler<StartPointsRequestQuery, List<StartPointModel>> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(StartPointsQueryHandler)} from {nameof(GetStartPoints)}");
        Result<List<StartPointModel>> result = await handler.Handle(new StartPointsRequestQuery(), cancellationToken);
        return result.Match<List<StartPointModel>, Results<Ok<List<StartPointModel>>, ProblemHttpResult>>(
            success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // GET api/v1/roadtimeintervals
    public static async Task<Results<Ok<List<RoadTimeIntervalModel>>, ProblemHttpResult>> GetRoadTimeIntervals(
        IQueryHandler<RoadTimeIntervalsRequestQuery, List<RoadTimeIntervalModel>> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(RoadTimeIntervalsQueryHandler)} from {nameof(GetRoadTimeIntervals)}");
        Result<List<RoadTimeIntervalModel>> result =
            await handler.Handle(new RoadTimeIntervalsRequestQuery(), cancellationToken);
        return result.Match<List<RoadTimeIntervalModel>, Results<Ok<List<RoadTimeIntervalModel>>, ProblemHttpResult>>(
            success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }

    // GET api/v1/recommendedplaces?fromPointId=1&minRoadTimeMinutes=30&maxVisitsCount=0&skip=0&take=20
    //   200 OK პორციით; 404 — საწყისი წერტილი არ არის ან მდებარეობა არ აქვს; 400 — ზღვრებს გარეთ პარამეტრი
    public static async Task<Results<Ok<RecommendedPlacesPageModel>, ProblemHttpResult>> GetRecommendedPlaces(
        [AsParameters] RecommendedPlacesParameters parameters,
        IQueryHandler<RecommendedPlacesRequestQuery, RecommendedPlacesPageModel> handler,
        CancellationToken cancellationToken = default)
    {
        Debug.WriteLine($"Call {nameof(RecommendedPlacesQueryHandler)} from {nameof(GetRecommendedPlaces)}");
        Result<RecommendedPlacesPageModel> result = await handler.Handle(parameters.ToQuery(), cancellationToken);
        return result.Match<RecommendedPlacesPageModel, Results<Ok<RecommendedPlacesPageModel>, ProblemHttpResult>>(
            success => TypedResults.Ok(success), errors => (ProblemHttpResult)CustomResults.Problem(errors));
    }
}
