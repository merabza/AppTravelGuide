using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Routes.GetStartPoints;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class StartPointsQueryHandler(IRoutesRepository routesRepository)
    : IQueryHandler<StartPointsRequestQuery, List<StartPointModel>>
{
    public Task<Result<List<StartPointModel>>> Handle(StartPointsRequestQuery request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<Result<List<StartPointModel>>>(routesRepository.GetStartPoints());
    }
}
