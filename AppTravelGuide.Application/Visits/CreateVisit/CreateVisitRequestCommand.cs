using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Visits.CreateVisit;

//ახალი ვიზიტი; აბრუნებს მის იდენტიფიკატორს, რომ სურათები მას მიებას
public sealed class CreateVisitRequestCommand : ICommand<int>
{
    public required CreateVisitRequestModel Data { get; init; }
}
