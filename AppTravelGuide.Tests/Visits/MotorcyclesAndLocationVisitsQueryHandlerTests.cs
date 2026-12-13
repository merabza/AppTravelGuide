using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Visits.GetLocationVisits;
using AppTravelGuide.Application.Visits.GetMotorcycles;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Visits;

public sealed class MotorcyclesAndLocationVisitsQueryHandlerTests
{
    private readonly Mock<IVisitsRepository> _repository = new();

    [Fact]
    public async Task Motorcycles_ReturnsTheMotorcyclesOfTheRepository()
    {
        // Arrange
        List<MotorcycleListItemModel> motorcycles = [new() { MotorcycleId = 1, MotorcycleKey = "Versys" }];
        _repository.Setup(r => r.GetMotorcycles()).Returns(motorcycles);
        var sut = new MotorcyclesQueryHandler(_repository.Object);

        // Act
        Result<List<MotorcycleListItemModel>> result =
            await sut.Handle(new MotorcyclesRequestQuery(), CancellationToken.None);

        // Assert
        Assert.Same(motorcycles, result.Value);
    }

    [Fact]
    public async Task LocationVisits_ReturnsTheVisitsOfAnExistingLocation()
    {
        // Arrange
        List<LocationVisitModel> visits =
        [
            new()
            {
                VisitId = 3,
                VisitDate = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Unspecified),
                MotorcycleKey = "Versys",
                Images = []
            }
        ];
        _repository.Setup(r => r.LocationExists(11)).Returns(true);
        _repository.Setup(r => r.GetLocationVisits(11)).Returns(visits);
        var sut = new LocationVisitsQueryHandler(_repository.Object);

        // Act
        Result<List<LocationVisitModel>> result =
            await sut.Handle(new LocationVisitsRequestQuery { LocationId = 11 }, CancellationToken.None);

        // Assert
        Assert.Same(visits, result.Value);
    }

    [Fact]
    public async Task LocationVisits_OfAnUnknownLocation_ReturnsLocationNotFound()
    {
        // Arrange
        var sut = new LocationVisitsQueryHandler(_repository.Object);

        // Act
        Result<List<LocationVisitModel>> result =
            await sut.Handle(new LocationVisitsRequestQuery { LocationId = 11 }, CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.LocationNotFound), result.Error.Code);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        _repository.Verify(r => r.GetLocationVisits(It.IsAny<int>()), Times.Never);
    }
}
