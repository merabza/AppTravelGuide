using System;
using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;

namespace AppTravelGuide.Application.Repositories;

//მარშრუტების სიის მონაცემები (TravelGuideCore.Application-ის RecommendedVisitsQueries-ზე)
public interface IRoutesRepository
{
    List<StartPointModel> GetStartPoints();

    //მინიმალური გზის დროების ცნობარი ზრდადობით
    List<TimeSpan> GetMinDistanceTimes();

    //სიის ერთი პორცია გზის დროით დალაგებული; null, თუ საწყისი წერტილი არ არის ან მდებარეობა არ აქვს
    RecommendedPlacesPageModel? GetRecommendedPlaces(int fromPointId, TimeSpan minRoadTime, TimeSpan maxRoadTime,
        int maxVisitsCount, int skip, int take);
}
