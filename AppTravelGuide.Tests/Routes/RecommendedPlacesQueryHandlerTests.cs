using System;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Routes.GetRecommendedPlaces;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Routes;

// Queries skip the validation decorator, so the handler checks its own bounds; the upper bound of the interval comes
// from the MinDistanceTimes table (the next larger time), as in the CLI.
public sealed class RecommendedPlacesQueryHandlerTests
{
    private static readonly TimeSpan[] MinDistanceTimes = [TimeSpan.Zero, TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(60)];

    private readonly Mock<IRoutesRepository> _repository = new();
    private readonly RecommendedPlacesQueryHandler _sut;

    public RecommendedPlacesQueryHandlerTests()
    {
        _repository.Setup(r => r.GetMinDistanceTimes()).Returns([.. MinDistanceTimes]);
        _sut = new RecommendedPlacesQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_AsksTheIntervalUpToTheNextTime()
    {
        // Arrange
        var page = new RecommendedPlacesPageModel { Items = [], HasMore = true };
        _repository.Setup(r => r.GetRecommendedPlaces(7, TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(60), 1, 40,
            20)).Returns(page);

        // Act
        Result<RecommendedPlacesPageModel> result = await _sut.Handle(Query(7, 30, 1, 40, 20), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(page, result.Value);
    }

    [Fact]
    public async Task Handle_ForTheLastTime_AsksAnOpenInterval()
    {
        // Arrange
        _repository.Setup(r => r.GetRecommendedPlaces(It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>(),
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new RecommendedPlacesPageModel
        {
            Items = [], HasMore = false
        });

        // Act
        await _sut.Handle(Query(7, 60, 0, 0, 20), CancellationToken.None);

        // Assert
        _repository.Verify(r => r.GetRecommendedPlaces(7, TimeSpan.FromMinutes(60), TimeSpan.MaxValue, 0, 0, 20),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenTheStartPointIsUnknown_ReturnsStartPointNotFound()
    {
        // Act
        Result<RecommendedPlacesPageModel> result = await _sut.Handle(Query(99, 0, 0, 0, 20), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(nameof(RecommendedPlacesApiErrors.StartPointNotFound), result.Error.Code);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Theory]
    [InlineData(-1, 0, 0, 20, nameof(RecommendedPlacesApiErrors.MinRoadTimeMustNotBeNegative))]
    [InlineData(0, -1, 0, 20, nameof(RecommendedPlacesApiErrors.MaxVisitsCountMustNotBeNegative))]
    [InlineData(0, 0, -1, 20, nameof(RecommendedPlacesApiErrors.SkipMustNotBeNegative))]
    [InlineData(0, 0, 0, 0, nameof(RecommendedPlacesApiErrors.TakeOutOfRange))]
    [InlineData(0, 0, 0, RecommendedPlacesQueryHandler.MaxTake + 1, nameof(RecommendedPlacesApiErrors.TakeOutOfRange))]
    public async Task Handle_WithAParameterOutOfItsBounds_ReturnsTheProblem_WithoutAskingTheRepository(
        int minRoadTimeMinutes, int maxVisitsCount, int skip, int take, string expectedCode)
    {
        // Act
        Result<RecommendedPlacesPageModel> result =
            await _sut.Handle(Query(7, minRoadTimeMinutes, maxVisitsCount, skip, take), CancellationToken.None);

        // Assert
        Assert.Equal(expectedCode, result.Error.Code);
        Assert.Equal(ErrorType.Problem, result.Error.Type);
        _repository.Verify(r => r.GetRecommendedPlaces(It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>(),
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    private static RecommendedPlacesRequestQuery Query(int fromPointId, int minRoadTimeMinutes, int maxVisitsCount,
        int skip, int take)
    {
        return new RecommendedPlacesRequestQuery
        {
            FromPointId = fromPointId,
            MinRoadTimeMinutes = minRoadTimeMinutes,
            MaxVisitsCount = maxVisitsCount,
            Skip = skip,
            Take = take
        };
    }
}
