using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Visits.AddVisitImage;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class AddVisitImageCommandHandler(IVisitsRepository visitsRepository, IVisitImageStorage visitImageStorage)
    : ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>
{
    public async Task<Result<VisitImageModel>> Handle(AddVisitImageRequestCommand request,
        CancellationToken cancellationToken)
    {
        if (!visitsRepository.VisitExists(request.VisitId))
        {
            return Result.Failure<VisitImageModel>(VisitsApiErrors.VisitNotFound(request.VisitId));
        }

        string? extension = VisitImageFormats.DetectExtension(request.Content.Span);
        if (extension is null)
        {
            return Result.Failure<VisitImageModel>(VisitsApiErrors.ImageTypeNotSupported());
        }

        string fileName = await visitImageStorage.Save(request.VisitId, extension, request.Content, cancellationToken);
        try
        {
            return visitsRepository.AddVisitImage(request.VisitId, fileName);
        }
        catch
        {
            //ჩანაწერი ვერ შეინახა: ფაილი საქაღალდეში მიუბმელი არ უნდა დარჩეს
            visitImageStorage.Delete(fileName);
            throw;
        }
    }
}
