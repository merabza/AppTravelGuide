using System;
using System.Globalization;
using AppTravelGuide.Infrastructure.Repositories;
using AppTravelGuideShared.Contracts.Models;
using TravelGuideCore.Domain.LocationModels;
using TravelGuideCore.Domain.MunicipalityModels;
using TravelGuideCore.Domain.PlaceModels;
using TravelGuideCore.Domain.PlacesByLocations;
using TravelGuideCore.Domain.RegionModels;
using TravelGuideCore.Domain.RouteDistanceModels;
using TravelGuideCore.Domain.UrlModels;
using Xunit;

namespace AppTravelGuide.Tests.Repositories;

// One list row per place location; the caption and the location number follow the CLI's Recommended Visits.
public sealed class RecommendedPlaceModelFactoryTests
{
    private static readonly LocationModel Start = new() { LocationId = 1, Latitude = 41.7151, Longitude = 44.8271 };

    [Fact]
    public void Create_MapsThePlaceTheLocationTheRouteAndTheVisits()
    {
        // Arrange
        PlaceModel place = Place(5, "Gergeti", "https://georgiantravelguide.com/ka/gergeti");
        place.RegionNavigation = new RegionModel { Name = "მცხეთა-მთიანეთი" };
        place.MunicipalityNavigation = new MunicipalityModel { Name = "ყაზბეგი" };
        PlaceByLocation placeLocation = Link(place, Location(11, 42.6627, 44.6201));
        var route = new RouteDistanceModel
        {
            StartLocationId = 1, EndLocationId = 11, RoadTime = new TimeSpan(2, 40, 31), RoadDistance = 152.46
        };

        // Act
        RecommendedPlaceModel result = RecommendedPlaceModelFactory.Create(placeLocation, route, 3, Start);

        // Assert
        Assert.Equal(5, result.PlaceId);
        Assert.Equal(11, result.LocationId);
        Assert.Equal("Gergeti", result.Caption);
        Assert.Equal("მცხეთა-მთიანეთი", result.RegionName);
        Assert.Equal("ყაზბეგი", result.MunicipalityName);
        Assert.Equal("https://georgiantravelguide.com/ka/gergeti", result.SiteUrl);
        Assert.Equal(42.6627, result.Latitude);
        Assert.Equal(44.6201, result.Longitude);
        Assert.Equal(161, result.RoadTimeMinutes);
        Assert.Equal(152.5, result.RoadDistanceKm);
        Assert.Equal(3, result.VisitsCount);
    }

    [Fact]
    public void Create_WithoutARoute_LeavesTheRoadTimeAndDistanceEmpty()
    {
        // Act
        RecommendedPlaceModel result =
            RecommendedPlaceModelFactory.Create(Link(Place(5, "Gergeti", null), Location(11, 42.6, 44.6)), null, 0, Start);

        // Assert
        Assert.Null(result.RoadTimeMinutes);
        Assert.Null(result.RoadDistanceKm);
        Assert.Null(result.SiteUrl);
        Assert.Null(result.RegionName);
    }

    [Fact]
    public void Create_NumbersTheLocationAmongTheLocationsOfThePlaceById()
    {
        // Arrange
        PlaceModel place = Place(5, "Two sides", null);
        place.Locations.Add(new PlaceByLocation { PlaceId = 5, LocationId = 30 });
        place.Locations.Add(new PlaceByLocation { PlaceId = 5, LocationId = 12 });
        place.Locations.Add(new PlaceByLocation { PlaceId = 5, LocationId = 20 });

        // Act
        RecommendedPlaceModel result = RecommendedPlaceModelFactory.Create(
            new PlaceByLocation
            {
                PlaceId = 5, LocationId = 20, PlaceNavigation = place, LocationNavigation = Location(20, 42, 44)
            }, null, 0, Start);

        // Assert
        Assert.Equal(2, result.LocationNumber);
        Assert.Equal(3, result.LocationsCount);
    }

    [Fact]
    public void GetCaption_WithoutAName_IsTheUrl()
    {
        Assert.Equal("https://georgiantravelguide.com/ka/khada",
            RecommendedPlaceModelFactory.GetCaption(Place(5, " ", "https://georgiantravelguide.com/ka/khada")));
    }

    [Fact]
    public void GetCaption_WithoutANameAndAUrl_NamesThePlaceId()
    {
        Assert.Equal("ადგილი 5", RecommendedPlaceModelFactory.GetCaption(Place(5, null, null)));
    }

    // a comma decimal separator of the server's culture must not reach the URL
    [Fact]
    public void GetDirectionsUri_GoesFromTheStartToTheLocation_WithDotDecimals()
    {
        // Arrange
        CultureInfo culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act
            Uri result = RecommendedPlaceModelFactory.GetDirectionsUri(Start, Location(11, 42.6627, 44.6201));

            // Assert
            Assert.Equal(
                "https://www.google.com/maps/dir/?api=1&origin=41.7151,44.8271&destination=42.6627,44.6201",
                result.AbsoluteUri);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    private static PlaceModel Place(int placeId, string? name, string? url)
    {
        return new PlaceModel
        {
            PlaceId = placeId,
            Name = name,
            UrlNavigation = url is null ? null : new UrlModel { Url = url }
        };
    }

    private static LocationModel Location(int locationId, double latitude, double longitude)
    {
        return new LocationModel { LocationId = locationId, Latitude = latitude, Longitude = longitude };
    }

    private static PlaceByLocation Link(PlaceModel place, LocationModel location)
    {
        var placeLocation = new PlaceByLocation
        {
            PlaceId = place.PlaceId,
            LocationId = location.LocationId,
            PlaceNavigation = place,
            LocationNavigation = location
        };
        place.Locations.Add(placeLocation);
        return placeLocation;
    }
}
