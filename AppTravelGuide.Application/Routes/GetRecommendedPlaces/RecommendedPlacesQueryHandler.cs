using System;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using TravelGuideCore.Application.RecommendedVisits;

namespace AppTravelGuide.Application.Routes.GetRecommendedPlaces;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class RecommendedPlacesQueryHandler(IRoutesRepository routesRepository)
    : IQueryHandler<RecommendedPlacesRequestQuery, RecommendedPlacesPageModel>
{
    //ერთ პორციაში მაქსიმუმ ამდენი ჩანაწერი (ტელეფონის გვერდი 20-20-ით ითხოვს)
    public const int MaxTake = 50;

    public Task<Result<RecommendedPlacesPageModel>> Handle(RecommendedPlacesRequestQuery request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(GetPage(request));
    }

    //მოთხოვნები ვალიდაციის დეკორატორს არ გადის (ის მხოლოდ ბრძანებებს ამოწმებს), ამიტომ ზღვრები აქ მოწმდება
    private Result<RecommendedPlacesPageModel> GetPage(RecommendedPlacesRequestQuery request)
    {
        if (request.MinRoadTimeMinutes < 0)
        {
            return Result.Failure<RecommendedPlacesPageModel>(
                RecommendedPlacesApiErrors.MinRoadTimeMustNotBeNegative());
        }

        if (request.MaxVisitsCount < 0)
        {
            return Result.Failure<RecommendedPlacesPageModel>(
                RecommendedPlacesApiErrors.MaxVisitsCountMustNotBeNegative());
        }

        if (request.Skip < 0)
        {
            return Result.Failure<RecommendedPlacesPageModel>(RecommendedPlacesApiErrors.SkipMustNotBeNegative());
        }

        if (request.Take is < 1 or > MaxTake)
        {
            return Result.Failure<RecommendedPlacesPageModel>(RecommendedPlacesApiErrors.TakeOutOfRange(MaxTake));
        }

        //ინტერვალის ზედა ზღვარი ცნობარის მომდევნო მნიშვნელობაა (CLI-ის წესი); ბოლო ინტერვალს ზღვარი არ აქვს
        TimeSpan minRoadTime = TimeSpan.FromMinutes(request.MinRoadTimeMinutes);
        TimeSpan maxRoadTime =
            RecommendedVisitsQueries.GetMaxRoadTime(routesRepository.GetMinDistanceTimes(), minRoadTime);

        RecommendedPlacesPageModel? page = routesRepository.GetRecommendedPlaces(request.FromPointId, minRoadTime,
            maxRoadTime, request.MaxVisitsCount, request.Skip, request.Take);

        return page ??
               Result.Failure<RecommendedPlacesPageModel>(
                   RecommendedPlacesApiErrors.StartPointNotFound(request.FromPointId));
    }
}
