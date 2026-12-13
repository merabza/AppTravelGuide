using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Visits.GetMotorcycles;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class MotorcyclesQueryHandler(IVisitsRepository visitsRepository)
    : IQueryHandler<MotorcyclesRequestQuery, List<MotorcycleListItemModel>>
{
    public Task<Result<List<MotorcycleListItemModel>>> Handle(MotorcyclesRequestQuery request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<Result<List<MotorcycleListItemModel>>>(visitsRepository.GetMotorcycles());
    }
}
