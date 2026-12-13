using AppTravelGuide.Application.Routes.GetRecommendedPlaces;

namespace AppTravelGuide.WebApi.Endpoints.V1;

//GET api/v1/recommendedplaces-ის query-პარამეტრები ([AsParameters]). minimal API nullable-ის გარეშე თვისებას
//სავალდებულოდ თვლის, ამიტომ ყველა nullable-ია და ნაგულისხმევები ToQuery-ში ივსება; გამოტოვებული საწყისი წერტილი
//(0) 404-ს იძლევა
public sealed class RecommendedPlacesParameters
{
    public const int DefaultTake = 20;

    public int? FromPointId { get; init; }
    public int? MinRoadTimeMinutes { get; init; }
    public int? MaxVisitsCount { get; init; }
    public int? Skip { get; init; }
    public int? Take { get; init; }

    public RecommendedPlacesRequestQuery ToQuery()
    {
        return new RecommendedPlacesRequestQuery
        {
            FromPointId = FromPointId ?? 0,
            MinRoadTimeMinutes = MinRoadTimeMinutes ?? 0,
            MaxVisitsCount = MaxVisitsCount ?? 0,
            Skip = Skip ?? 0,
            Take = Take ?? DefaultTake
        };
    }
}
