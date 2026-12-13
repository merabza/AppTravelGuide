using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Visits.GetLocationVisits;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class LocationVisitsQueryHandler(IVisitsRepository visitsRepository)
    : IQueryHandler<LocationVisitsRequestQuery, List<LocationVisitModel>>
{
    public Task<Result<List<LocationVisitModel>>> Handle(LocationVisitsRequestQuery request,
        CancellationToken cancellationToken)
    {
        //უცნობი ლოკაცია 404-ია, უვიზიტო ლოკაცია — ცარიელი სია
        return Task.FromResult(visitsRepository.LocationExists(request.LocationId)
            ? visitsRepository.GetLocationVisits(request.LocationId)
            : Result.Failure<List<LocationVisitModel>>(VisitsApiErrors.LocationNotFound(request.LocationId)));
    }
}
