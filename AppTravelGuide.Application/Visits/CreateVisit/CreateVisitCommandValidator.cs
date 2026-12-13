using System;
using AppTravelGuideShared.Contracts.ErrorModels;
using FluentValidation;

namespace AppTravelGuide.Application.Visits.CreateVisit;

// ReSharper disable once UnusedMember.Global
public sealed class CreateVisitCommandValidator : AbstractValidator<CreateVisitRequestCommand>
{
    //Visits.Comment-ის სიგრძე (TravelGuideDbPart-ის VisitModelConfiguration.CommentLength); მათ ტოლობას ტესტი ამოწმებს
    public const int CommentMaxLength = 1000;

    public CreateVisitCommandValidator()
    {
        RuleFor(x => x.Data.LocationId).GreaterThan(0)
            .WithErrorCode(nameof(VisitsApiErrors.LocationIdMustBePositive))
            .WithMessage(VisitsApiErrors.LocationIdMustBePositive().Description);

        RuleFor(x => x.Data.MotorcycleId).GreaterThan(0)
            .WithErrorCode(nameof(VisitsApiErrors.MotorcycleIdMustBePositive))
            .WithMessage(VisitsApiErrors.MotorcycleIdMustBePositive().Description);

        //თარიღი დღის სიზუსტით ინახება, როგორც CLI-ში; მომავალი დღე არ შეიძლება
        RuleFor(x => x.Data.VisitDate).NotEqual(default(DateTime))
            .WithErrorCode(nameof(VisitsApiErrors.VisitDateRequired))
            .WithMessage(VisitsApiErrors.VisitDateRequired().Description)
            .Must(visitDate => visitDate.Date <= DateTime.Today)
            .WithErrorCode(nameof(VisitsApiErrors.VisitDateInFuture))
            .WithMessage(VisitsApiErrors.VisitDateInFuture().Description);

        RuleFor(x => x.Data.Comment).Must(comment => comment is null || comment.Trim().Length <= CommentMaxLength)
            .WithErrorCode(nameof(VisitsApiErrors.CommentTooLong))
            .WithMessage(VisitsApiErrors.CommentTooLong(CommentMaxLength).Description);
    }
}
