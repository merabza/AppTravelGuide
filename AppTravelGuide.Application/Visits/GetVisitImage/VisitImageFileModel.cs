using System.IO;

namespace AppTravelGuide.Application.Visits.GetVisitImage;

//სურათის ფაილი პასუხისთვის; ნაკადს endpoint-ის პასუხი ხურავს
public sealed class VisitImageFileModel
{
    public required Stream Content { get; init; }
    public required string ContentType { get; init; }
    public required string FileName { get; init; }
}
