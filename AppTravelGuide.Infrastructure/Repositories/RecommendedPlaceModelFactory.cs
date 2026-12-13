using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AppTravelGuideShared.Contracts.Models;
using TravelGuideCore.Domain.LocationModels;
using TravelGuideCore.Domain.PlaceModels;
using TravelGuideCore.Domain.PlacesByLocations;
using TravelGuideCore.Domain.RouteDistanceModels;

namespace AppTravelGuide.Infrastructure.Repositories;

//სიის ჩანაწერი ადგილი-ლოკაციის ბმულიდან. სახელისა და ლოკაციის რიგითი ნომრის წესები CLI-ისაა
//(PlaceModelExtensions.GetCaption, RecommendedPlaceSubMenuCommand), მარშრუტის ბმული — მისი Directions პუნქტის
public static class RecommendedPlaceModelFactory
{
    public static RecommendedPlaceModel Create(PlaceByLocation placeLocation, RouteDistanceModel? route, int visitsCount,
        LocationModel startLocation)
    {
        PlaceModel place = placeLocation.PlaceNavigation;
        LocationModel location = placeLocation.LocationNavigation;

        //მრავალლოკაციიანი ადგილის ლოკაციის რიგითი ნომერი: მისი ადგილი ადგილის ლოკაციებს შორის იდენტიფიკატორით
        List<int> locationIds = [.. place.Locations.Select(s => s.LocationId).Distinct().Order()];
        int locationIndex = locationIds.IndexOf(placeLocation.LocationId);

        return new RecommendedPlaceModel
        {
            PlaceId = placeLocation.PlaceId,
            LocationId = placeLocation.LocationId,
            Caption = GetCaption(place),
            LocationNumber = locationIndex < 0 ? 1 : locationIndex + 1,
            LocationsCount = Math.Max(1, locationIds.Count),
            RegionName = place.RegionNavigation?.Name,
            MunicipalityName = place.MunicipalityNavigation?.Name,
            SiteUrl = place.UrlNavigation?.Url,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            RoadTimeMinutes = route is null ? null : (int)Math.Round(route.RoadTime.TotalMinutes),
            RoadDistanceKm = route is null ? null : Math.Round(route.RoadDistance, 1),
            VisitsCount = visitsCount,
            DirectionsUrl = GetDirectionsUri(startLocation, location).AbsoluteUri
        };
    }

    //ადგილის სახელი; უსახელოსთვის მისი მისამართი, ორივეს გარეშე „ადგილი {PlaceId}“
    public static string GetCaption(PlaceModel place)
    {
        if (!string.IsNullOrWhiteSpace(place.Name))
        {
            return place.Name;
        }

        return place.UrlNavigation?.Url ?? string.Create(CultureInfo.InvariantCulture, $"ადგილი {place.PlaceId}");
    }

    //Google Maps-ის მარშრუტი; კოორდინატები წერტილით (ტელეფონზე Maps-ის აპი იხსნება)
    public static Uri GetDirectionsUri(LocationModel startLocation, LocationModel destination)
    {
        return new Uri(string.Create(CultureInfo.InvariantCulture,
            $"https://www.google.com/maps/dir/?api=1&origin={startLocation.Latitude},{startLocation.Longitude}&destination={destination.Latitude},{destination.Longitude}"));
    }
}
