using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Routes.GetRoadTimeIntervals;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Routes;

// Every time of the MinDistanceTimes table starts an interval that ends at the next time; the last one is open.
public sealed class RoadTimeIntervalsQueryHandlerTests
{
    [Fact]
    public async Task Handle_MakesAnIntervalFromEveryTimeToTheNextOne()
    {
        // Arrange
        RoadTimeIntervalsQueryHandler sut = CreateSut(0, 30, 60, 90, 120);
        (int, int?)[] expected = [(0, 30), (30, 60), (60, 90), (90, 120), (120, null)];

        // Act
        Result<List<RoadTimeIntervalModel>> result =
            await sut.Handle(new RoadTimeIntervalsRequestQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(expected, result.Value.Select(s => (s.MinRoadTimeMinutes, s.MaxRoadTimeMinutes)));
    }

    [Fact]
    public async Task Handle_SortsTheTimesAndDropsDuplicates()
    {
        // Arrange
        RoadTimeIntervalsQueryHandler sut = CreateSut(60, 30, 60);
        (int, int?)[] expected = [(30, 60), (60, null)];

        // Act
        Result<List<RoadTimeIntervalModel>> result =
            await sut.Handle(new RoadTimeIntervalsRequestQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(expected, result.Value.Select(s => (s.MinRoadTimeMinutes, s.MaxRoadTimeMinutes)));
    }

    // like the CLI: without times there is no road time filter at all
    [Fact]
    public async Task Handle_WhenTheTableIsEmpty_ReturnsOneOpenIntervalFromZero()
    {
        // Arrange
        RoadTimeIntervalsQueryHandler sut = CreateSut();

        // Act
        Result<List<RoadTimeIntervalModel>> result =
            await sut.Handle(new RoadTimeIntervalsRequestQuery(), CancellationToken.None);

        // Assert
        RoadTimeIntervalModel interval = Assert.Single(result.Value);
        Assert.Equal(0, interval.MinRoadTimeMinutes);
        Assert.Null(interval.MaxRoadTimeMinutes);
    }

    private static RoadTimeIntervalsQueryHandler CreateSut(params int[] minutes)
    {
        var repository = new Mock<IRoutesRepository>();
        repository.Setup(r => r.GetMinDistanceTimes()).Returns([.. minutes.Select(m => TimeSpan.FromMinutes(m))]);
        return new RoadTimeIntervalsQueryHandler(repository.Object);
    }
}
