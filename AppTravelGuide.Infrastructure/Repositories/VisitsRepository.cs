using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AppTravelGuide.Application.Repositories;
using AppTravelGuideShared.Contracts.Models;
using TravelGuideCore.Application.Visits;
using TravelGuideCore.Domain.MotorcycleModels;
using TravelGuideCore.Domain.VisitImages;

namespace AppTravelGuide.Infrastructure.Repositories;

//ვიზიტები, მათი სურათების ჩანაწერები და მოტოციკლები TravelGuideCore.Application-ის საერთო კლასებით
public sealed class VisitsRepository(VisitsQueries visitsQueries, VisitsCommands visitsCommands) : IVisitsRepository
{
    public List<MotorcycleListItemModel> GetMotorcycles()
    {
        return
        [
            .. visitsQueries.GetMotorcycles().Select(s => new MotorcycleListItemModel
            {
                MotorcycleId = s.MotorcycleId, MotorcycleKey = s.MotorcycleKey, Description = GetDescription(s)
            })
        ];
    }

    public bool LocationExists(int locationId)
    {
        return visitsQueries.LocationExists(locationId);
    }

    public bool MotorcycleExists(int motorcycleId)
    {
        return visitsQueries.MotorcycleExists(motorcycleId);
    }

    public bool VisitExists(int visitId)
    {
        return visitsQueries.VisitExists(visitId);
    }

    public List<LocationVisitModel> GetLocationVisits(int locationId)
    {
        //ვიზიტს მოტოციკლის ნავიგაცია არ აქვს; მოტოციკლები ცოტაა, ამიტომ გასაღებები ერთი მოთხოვნით მოდის
        Dictionary<int, string> motorcycleKeys =
            visitsQueries.GetMotorcycles().ToDictionary(k => k.MotorcycleId, v => v.MotorcycleKey);

        return
        [
            .. visitsQueries.GetVisitsByLocationId(locationId).Select(s => new LocationVisitModel
            {
                VisitId = s.VisitId,
                VisitDate = s.VisitDate,
                MotorcycleKey = motorcycleKeys.GetValueOrDefault(s.MotorcycleId, string.Empty),
                Comment = s.Comment,
                Images = [.. s.Images.OrderBy(o => o.VisitImageId).Select(ToModel)]
            })
        ];
    }

    public int CreateVisit(int locationId, int motorcycleId, DateTime visitDate, string? comment)
    {
        return visitsCommands.CreateVisit(locationId, motorcycleId, visitDate, comment).VisitId;
    }

    public VisitImageModel AddVisitImage(int visitId, string fileName)
    {
        return ToModel(visitsCommands.AddVisitImage(visitId, fileName));
    }

    public string? GetVisitImageFileName(int visitId, int visitImageId)
    {
        return visitsQueries.GetVisitImage(visitId, visitImageId)?.FileName;
    }

    //მწარმოებელი, მოდელი, გამოშვების წელი და ნომერი — რაც შევსებულია; არაფრისას null
    public static string? GetDescription(MotorcycleModel motorcycle)
    {
        string?[] parts =
        [
            motorcycle.Manufacturer, motorcycle.Model,
            motorcycle.ReleaseYear > 0 ? motorcycle.ReleaseYear.ToString(CultureInfo.InvariantCulture) : null,
            motorcycle.StateNumber
        ];
        string description = string.Join(' ', parts.Where(part => !string.IsNullOrWhiteSpace(part)));
        return description.Length == 0 ? null : description;
    }

    private static VisitImageModel ToModel(VisitImage visitImage)
    {
        return new VisitImageModel { VisitImageId = visitImage.VisitImageId, FileName = visitImage.FileName };
    }
}
