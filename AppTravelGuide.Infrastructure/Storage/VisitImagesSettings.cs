namespace AppTravelGuide.Infrastructure.Storage;

//ვიზიტების სურათების საქაღალდე (CLI-ის ImagesFolderPath-ის იგივე საქაღალდე): კონფიგურაციის VisitImages:FolderPath
public sealed class VisitImagesSettings
{
    public const string SectionName = "VisitImages";

    public string? FolderPath { get; init; }
}
