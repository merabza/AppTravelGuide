using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Routes.GetStartPoints;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Routes;

public sealed class StartPointsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsTheStartPointsOfTheRepository()
    {
        // Arrange
        List<StartPointModel> startPoints =
        [
            new() { FromPointId = 2, Name = "Batumi" },
            new() { FromPointId = 1, Name = "Tbilisi" }
        ];
        var repository = new Mock<IRoutesRepository>();
        repository.Setup(r => r.GetStartPoints()).Returns(startPoints);
        var sut = new StartPointsQueryHandler(repository.Object);

        // Act
        Result<List<StartPointModel>> result = await sut.Handle(new StartPointsRequestQuery(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(startPoints, result.Value);
    }
}
