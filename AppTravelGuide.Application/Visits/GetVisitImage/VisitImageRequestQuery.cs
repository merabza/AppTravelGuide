using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Visits.GetVisitImage;

//ვიზიტის სურათის ფაილი; სხვა ვიზიტის სურათი არ ბრუნდება
public sealed class VisitImageRequestQuery : IQuery<VisitImageFileModel>
{
    public int VisitId { get; init; }
    public int VisitImageId { get; init; }
}
