using System;
using System.Collections.Generic;
using System.Linq;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.Models;
using TravelGuideCore.Application.RecommendedVisits;
using TravelGuideCore.Domain;
using TravelGuideCore.Domain.LocationModels;
using TravelGuideCore.Domain.PlacesByLocations;
using TravelGuideCore.Domain.RouteDistanceModels;

namespace AppTravelGuide.Infrastructure.Repositories;

//მარშრუტების სია TravelGuideCore.Application-ის საერთო მოთხოვნებით (იგივე, რასაც CLI-ის Recommended Visits იყენებს)
public sealed class RoutesRepository(RecommendedVisitsQueries recommendedVisitsQueries) : IRoutesRepository
{
    public List<StartPointModel> GetStartPoints()
    {
        return
        [
            .. recommendedVisitsQueries.GetFromPointsWithLocation()
                .Select(s => new StartPointModel { FromPointId = s.FromPointId, Name = s.Name })
        ];
    }

    public List<TimeSpan> GetMinDistanceTimes()
    {
        return recommendedVisitsQueries.GetMinDistanceTimes();
    }

    public RecommendedPlacesPageModel? GetRecommendedPlaces(int fromPointId, TimeSpan minRoadTime,
        TimeSpan maxRoadTime, int maxVisitsCount, int skip, int take)
    {
        LocationModel? startLocation = recommendedVisitsQueries.GetFromPointLocation(fromPointId);
        if (startLocation is null)
        {
            return null;
        }

        //ერთით მეტი ჩანაწერი მხოლოდ იმის გასაგებად, არის თუ არა მომდევნო პორცია. დალაგება გზის დროითაა
        //(CLI-ის ნაგულისხმევი): დაუთვლელი მარშრუტის ლოკაციები ბოლოშია
        List<PlaceByLocation> placeLocations = recommendedVisitsQueries.GetNearestPlaces(startLocation, skip,
            take + 1, minRoadTime, maxRoadTime, maxVisitsCount, EOrderVisitsBy.RoadTime);
        List<PlaceByLocation> page = [.. placeLocations.Take(take)];

        //გზის დრო/მანძილი და ვიზიტების რაოდენობა თითო მოთხოვნით მთელ პორციაზე
        List<int> locationIds = [.. page.Select(s => s.LocationId).Distinct()];
        Dictionary<int, RouteDistanceModel> routes =
            recommendedVisitsQueries.GetRouteDistances(startLocation.LocationId, locationIds);
        Dictionary<int, int> visitCounts = recommendedVisitsQueries.GetVisitCountsByLocationIds(locationIds);

        return new RecommendedPlacesPageModel
        {
            Items =
            [
                .. page.Select(placeLocation => RecommendedPlaceModelFactory.Create(placeLocation,
                    routes.GetValueOrDefault(placeLocation.LocationId),
                    visitCounts.GetValueOrDefault(placeLocation.LocationId), startLocation))
            ],
            HasMore = placeLocations.Count > take
        };
    }
}
