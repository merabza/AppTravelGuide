using System;
using AppTravelGuideShared.Contracts.Models;
using SystemTools.Application.Abstractions.Messaging;

namespace AppTravelGuide.Application.Visits.AddVisitImage;

//ვიზიტის ერთი სურათი. Length — ატვირთული ფაილის ზომა: შიგთავსი (Content) endpoint-ში მხოლოდ დასაშვები ზომისას
//იკითხება, ზომას კი ვალიდატორი ამოწმებს
public sealed class AddVisitImageRequestCommand : ICommand<VisitImageModel>
{
    public int VisitId { get; init; }
    public long Length { get; init; }
    public ReadOnlyMemory<byte> Content { get; init; }
}
