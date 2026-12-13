using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Visits.CreateVisit;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class CreateVisitCommandHandler(IVisitsRepository visitsRepository)
    : ICommandHandler<CreateVisitRequestCommand, int>
{
    public Task<Result<int>> Handle(CreateVisitRequestCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(CreateVisit(request.Data));
    }

    //ლოკაცია და მოტოციკლი ჯერ მოწმდება, რომ ბაზამ გარე გასაღების შეცდომა არ დააბრუნოს
    private Result<int> CreateVisit(CreateVisitRequestModel data)
    {
        if (!visitsRepository.LocationExists(data.LocationId))
        {
            return Result.Failure<int>(VisitsApiErrors.LocationNotFound(data.LocationId));
        }

        if (!visitsRepository.MotorcycleExists(data.MotorcycleId))
        {
            return Result.Failure<int>(VisitsApiErrors.MotorcycleNotFound(data.MotorcycleId));
        }

        //ცარიელი კომენტარი არ ინახება; თარიღი დღის სიზუსტით, როგორც CLI-ში
        string? comment = string.IsNullOrWhiteSpace(data.Comment) ? null : data.Comment.Trim();
        return visitsRepository.CreateVisit(data.LocationId, data.MotorcycleId, data.VisitDate.Date, comment);
    }
}
