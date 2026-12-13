using AppTravelGuideShared.Contracts.ErrorModels;
using FluentValidation;

namespace AppTravelGuide.Application.Visits.AddVisitImage;

// ReSharper disable once UnusedMember.Global
public sealed class AddVisitImageCommandValidator : AbstractValidator<AddVisitImageRequestCommand>
{
    //ბრაუზერის შემცირებული JPEG ~300 KB-ია; ზღვარი იმ შემთხვევისთვისაა, როცა ორიგინალი მოდის
    public const int MaxMegabytes = 10;
    public const long MaxBytes = MaxMegabytes * 1024L * 1024L;

    public AddVisitImageCommandValidator()
    {
        RuleFor(x => x.Length).GreaterThan(0).WithErrorCode(nameof(VisitsApiErrors.ImageFileRequired))
            .WithMessage(VisitsApiErrors.ImageFileRequired().Description).LessThanOrEqualTo(MaxBytes)
            .WithErrorCode(nameof(VisitsApiErrors.ImageFileTooLarge))
            .WithMessage(VisitsApiErrors.ImageFileTooLarge(MaxMegabytes).Description);
    }
}
