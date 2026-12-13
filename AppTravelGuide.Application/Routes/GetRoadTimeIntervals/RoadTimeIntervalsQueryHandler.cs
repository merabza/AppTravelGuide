using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Routes.GetRoadTimeIntervals;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class RoadTimeIntervalsQueryHandler(IRoutesRepository routesRepository)
    : IQueryHandler<RoadTimeIntervalsRequestQuery, List<RoadTimeIntervalModel>>
{
    public Task<Result<List<RoadTimeIntervalModel>>> Handle(RoadTimeIntervalsRequestQuery request,
        CancellationToken cancellationToken)
    {
        List<int> minutes =
            [.. routesRepository.GetMinDistanceTimes().Select(s => (int)s.TotalMinutes).Distinct().Order()];

        //ცარიელ ცნობარს ერთი ინტერვალი შეესაბამება ფილტრის გარეშე, როგორც CLI-ში (0:00-დან, ზედა ზღვრის გარეშე)
        List<RoadTimeIntervalModel> intervals = minutes.Count == 0
            ? [new RoadTimeIntervalModel { MinRoadTimeMinutes = 0 }]
            :
            [
                .. minutes.Select((value, index) => new RoadTimeIntervalModel
                {
                    MinRoadTimeMinutes = value, MaxRoadTimeMinutes = index + 1 < minutes.Count ? minutes[index + 1] : null
                })
            ];

        return Task.FromResult<Result<List<RoadTimeIntervalModel>>>(intervals);
    }
}
