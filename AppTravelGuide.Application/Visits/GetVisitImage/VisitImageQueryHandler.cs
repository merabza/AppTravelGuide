using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.ErrorModels;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;

namespace AppTravelGuide.Application.Visits.GetVisitImage;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class VisitImageQueryHandler(IVisitsRepository visitsRepository, IVisitImageStorage visitImageStorage)
    : IQueryHandler<VisitImageRequestQuery, VisitImageFileModel>
{
    public Task<Result<VisitImageFileModel>> Handle(VisitImageRequestQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(GetFile(request));
    }

    private Result<VisitImageFileModel> GetFile(VisitImageRequestQuery request)
    {
        string? fileName = visitsRepository.GetVisitImageFileName(request.VisitId, request.VisitImageId);
        if (fileName is null)
        {
            return Result.Failure<VisitImageFileModel>(
                VisitsApiErrors.VisitImageNotFound(request.VisitId, request.VisitImageId));
        }

        //ჩანაწერი შეიძლება იყოს, ფაილი კი არა (CLI-ში ფაილები ხელით იდება და იშლება)
        Stream? content = visitImageStorage.OpenRead(fileName);
        if (content is null)
        {
            return Result.Failure<VisitImageFileModel>(VisitsApiErrors.VisitImageFileNotFound(fileName));
        }

        return new VisitImageFileModel
        {
            Content = content, ContentType = VisitImageFormats.GetContentType(fileName), FileName = fileName
        };
    }
}
