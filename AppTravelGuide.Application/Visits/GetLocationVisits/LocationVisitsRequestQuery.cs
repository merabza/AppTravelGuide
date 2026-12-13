using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Visits.GetLocationVisits;

//ლოკაციის ვიზიტები სურათებით, ახლიდან ძველისკენ
public sealed class LocationVisitsRequestQuery : IQuery<List<LocationVisitModel>>
{
    public int LocationId { get; init; }
}
