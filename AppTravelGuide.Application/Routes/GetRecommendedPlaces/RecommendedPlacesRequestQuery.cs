using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Routes.GetRecommendedPlaces;

//საწყისი წერტილიდან არჩეულ ინტერვალში მოხვედრილი ლოკაციები, ვიზიტების რაოდენობის ზღვრით, პორციებად.
//ინტერვალის ზედა ზღვარი ცნობარიდან ითვლება (მინიმალურის მომდევნო მნიშვნელობა)
public sealed class RecommendedPlacesRequestQuery : IQuery<RecommendedPlacesPageModel>
{
    public int FromPointId { get; init; }
    public int MinRoadTimeMinutes { get; init; }
    public int MaxVisitsCount { get; init; }
    public int Skip { get; init; }
    public int Take { get; init; }
}
