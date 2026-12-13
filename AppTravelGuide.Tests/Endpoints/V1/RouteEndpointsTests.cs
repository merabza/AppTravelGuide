using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Routes.GetRecommendedPlaces;
using AppTravelGuide.Application.Routes.GetRoadTimeIntervals;
using AppTravelGuide.Application.Routes.GetStartPoints;
using AppTravelGuide.WebApi.Endpoints.V1;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Endpoints.V1;

public sealed class RouteEndpointsTests
{
    [Fact]
    public async Task GetStartPoints_AnswersOkWithTheStartPoints()
    {
        // Arrange
        List<StartPointModel> startPoints = [new() { FromPointId = 1, Name = "Tbilisi" }];
        var handler = new Mock<IQueryHandler<StartPointsRequestQuery, List<StartPointModel>>>();
        handler.Setup(h => h.Handle(It.IsAny<StartPointsRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(startPoints));

        // Act
        Results<Ok<List<StartPointModel>>, ProblemHttpResult> result = await RouteEndpoints.GetStartPoints(handler.Object);

        // Assert
        Assert.Same(startPoints, Assert.IsType<Ok<List<StartPointModel>>>(result.Result).Value);
    }

    [Fact]
    public async Task GetRoadTimeIntervals_AnswersOkWithTheIntervals()
    {
        // Arrange
        List<RoadTimeIntervalModel> intervals = [new() { MinRoadTimeMinutes = 0, MaxRoadTimeMinutes = 30 }];
        var handler = new Mock<IQueryHandler<RoadTimeIntervalsRequestQuery, List<RoadTimeIntervalModel>>>();
        handler.Setup(h => h.Handle(It.IsAny<RoadTimeIntervalsRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(intervals));

        // Act
        Results<Ok<List<RoadTimeIntervalModel>>, ProblemHttpResult> result =
            await RouteEndpoints.GetRoadTimeIntervals(handler.Object);

        // Assert
        Assert.Same(intervals, Assert.IsType<Ok<List<RoadTimeIntervalModel>>>(result.Result).Value);
    }

    [Fact]
    public async Task GetRecommendedPlaces_PassesTheQueryParameters_AndAnswersOkWithThePage()
    {
        // Arrange
        var page = new RecommendedPlacesPageModel { Items = [], HasMore = false };
        RecommendedPlacesRequestQuery? sent = null;
        var handler = new Mock<IQueryHandler<RecommendedPlacesRequestQuery, RecommendedPlacesPageModel>>();
        handler.Setup(h => h.Handle(It.IsAny<RecommendedPlacesRequestQuery>(), It.IsAny<CancellationToken>()))
            .Callback<RecommendedPlacesRequestQuery, CancellationToken>((query, _) => sent = query)
            .ReturnsAsync(Result.Success(page));
        var parameters = new RecommendedPlacesParameters
        {
            FromPointId = 3, MinRoadTimeMinutes = 30, MaxVisitsCount = 1, Skip = 20, Take = 10
        };

        // Act
        Results<Ok<RecommendedPlacesPageModel>, ProblemHttpResult> result =
            await RouteEndpoints.GetRecommendedPlaces(parameters, handler.Object);

        // Assert
        Assert.Same(page, Assert.IsType<Ok<RecommendedPlacesPageModel>>(result.Result).Value);
        Assert.NotNull(sent);
        Assert.Equal((3, 30, 1, 20, 10),
            (sent.FromPointId, sent.MinRoadTimeMinutes, sent.MaxVisitsCount, sent.Skip, sent.Take));
    }

    [Fact]
    public async Task GetRecommendedPlaces_ForAnUnknownStartPoint_AnswersNotFound()
    {
        // Arrange
        var handler = new Mock<IQueryHandler<RecommendedPlacesRequestQuery, RecommendedPlacesPageModel>>();
        handler.Setup(h => h.Handle(It.IsAny<RecommendedPlacesRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecommendedPlacesPageModel>(RecommendedPlacesApiErrors.StartPointNotFound(3)));

        // Act
        Results<Ok<RecommendedPlacesPageModel>, ProblemHttpResult> result =
            await RouteEndpoints.GetRecommendedPlaces(new RecommendedPlacesParameters { FromPointId = 3 },
                handler.Object);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
    }

    // [AsParameters] needs nullable properties; whatever the client leaves out gets its default here
    [Fact]
    public void RecommendedPlacesParameters_WithoutValues_GiveTheDefaults()
    {
        // Act
        RecommendedPlacesRequestQuery result = new RecommendedPlacesParameters().ToQuery();

        // Assert
        Assert.Equal((0, 0, 0, 0, RecommendedPlacesParameters.DefaultTake),
            (result.FromPointId, result.MinRoadTimeMinutes, result.MaxVisitsCount, result.Skip, result.Take));
    }
}
