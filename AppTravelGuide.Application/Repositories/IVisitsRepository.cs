using System;
using System.Collections.Generic;
using AppTravelGuideShared.Contracts.Models;

namespace AppTravelGuide.Application.Repositories;

//ვიზიტების, მათი სურათების ჩანაწერებისა და მოტოციკლების მონაცემები (TravelGuideCore.Application-ის VisitsQueries და
//VisitsCommands-ზე)
public interface IVisitsRepository
{
    List<MotorcycleListItemModel> GetMotorcycles();
    bool LocationExists(int locationId);
    bool MotorcycleExists(int motorcycleId);
    bool VisitExists(int visitId);
    List<LocationVisitModel> GetLocationVisits(int locationId);

    //ახალი ვიზიტის იდენტიფიკატორი
    int CreateVisit(int locationId, int motorcycleId, DateTime visitDate, string? comment);

    VisitImageModel AddVisitImage(int visitId, string fileName);

    //ვიზიტის სურათის ფაილის სახელი; null, თუ ამ ვიზიტს ასეთი სურათი არ აქვს
    string? GetVisitImageFileName(int visitId, int visitImageId);
}
