using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Visits.AddVisitImage;
using AppTravelGuide.Application.Visits.CreateVisit;
using AppTravelGuide.Application.Visits.GetLocationVisits;
using AppTravelGuide.Application.Visits.GetMotorcycles;
using AppTravelGuide.Application.Visits.GetVisitImage;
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

public sealed class VisitEndpointsTests
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02];

    [Fact]
    public async Task GetMotorcycles_AnswersOkWithTheMotorcycles()
    {
        // Arrange
        List<MotorcycleListItemModel> motorcycles = [new() { MotorcycleId = 1, MotorcycleKey = "Versys" }];
        var handler = new Mock<IQueryHandler<MotorcyclesRequestQuery, List<MotorcycleListItemModel>>>();
        handler.Setup(h => h.Handle(It.IsAny<MotorcyclesRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(motorcycles));

        // Act
        Results<Ok<List<MotorcycleListItemModel>>, ProblemHttpResult> result =
            await VisitEndpoints.GetMotorcycles(handler.Object);

        // Assert
        Assert.Same(motorcycles, Assert.IsType<Ok<List<MotorcycleListItemModel>>>(result.Result).Value);
    }

    [Fact]
    public async Task GetLocationVisits_AsksTheVisitsOfTheRouteLocation()
    {
        // Arrange
        var handler = new Mock<IQueryHandler<LocationVisitsRequestQuery, List<LocationVisitModel>>>();
        handler.Setup(h => h.Handle(It.Is<LocationVisitsRequestQuery>(q => q.LocationId == 11),
            It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success(new List<LocationVisitModel>()));

        // Act
        Results<Ok<List<LocationVisitModel>>, ProblemHttpResult> result =
            await VisitEndpoints.GetLocationVisits(11, handler.Object);

        // Assert
        Assert.Empty(Assert.IsType<Ok<List<LocationVisitModel>>>(result.Result).Value!);
    }

    [Fact]
    public async Task GetLocationVisits_ForAnUnknownLocation_AnswersNotFound()
    {
        // Arrange
        var handler = new Mock<IQueryHandler<LocationVisitsRequestQuery, List<LocationVisitModel>>>();
        handler.Setup(h => h.Handle(It.IsAny<LocationVisitsRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<List<LocationVisitModel>>(VisitsApiErrors.LocationNotFound(11)));

        // Act
        Results<Ok<List<LocationVisitModel>>, ProblemHttpResult> result =
            await VisitEndpoints.GetLocationVisits(11, handler.Object);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
    }

    [Fact]
    public async Task CreateVisit_AnswersOkWithTheNewId()
    {
        // Arrange
        var data = new CreateVisitRequestModel
        {
            LocationId = 11, MotorcycleId = 2, VisitDate = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Unspecified)
        };
        var handler = new Mock<ICommandHandler<CreateVisitRequestCommand, int>>();
        handler.Setup(h => h.Handle(It.Is<CreateVisitRequestCommand>(c => c.Data == data), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(42));

        // Act
        Results<Ok<int>, ProblemHttpResult> result = await VisitEndpoints.CreateVisit(data, handler.Object);

        // Assert
        Assert.Equal(42, Assert.IsType<Ok<int>>(result.Result).Value);
    }

    [Fact]
    public async Task CreateVisit_WithAProblem_AnswersBadRequest()
    {
        // Arrange
        var handler = new Mock<ICommandHandler<CreateVisitRequestCommand, int>>();
        handler.Setup(h => h.Handle(It.IsAny<CreateVisitRequestCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<int>(VisitsApiErrors.VisitDateInFuture()));

        // Act
        Results<Ok<int>, ProblemHttpResult> result = await VisitEndpoints.CreateVisit(
            new CreateVisitRequestModel { LocationId = 11, MotorcycleId = 2, VisitDate = DateTime.MaxValue },
            handler.Object);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
    }

    [Fact]
    public async Task AddVisitImage_PassesTheFileContentAndLength()
    {
        // Arrange
        AddVisitImageRequestCommand? sent = null;
        var image = new VisitImageModel { VisitImageId = 21, FileName = "visit7_x.jpg" };
        Mock<ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>> handler =
            CaptureHandler(command => sent = command, Result.Success(image));
        using var stream = new MemoryStream(Jpeg);
        var file = new FormFile(stream, 0, Jpeg.Length, "file", "photo.jpg");

        // Act
        Results<Ok<VisitImageModel>, ProblemHttpResult> result =
            await VisitEndpoints.AddVisitImage(7, file, handler.Object);

        // Assert
        Assert.Same(image, Assert.IsType<Ok<VisitImageModel>>(result.Result).Value);
        Assert.NotNull(sent);
        Assert.Equal(7, sent.VisitId);
        Assert.Equal(Jpeg.Length, sent.Length);
        Assert.Equal(Jpeg, sent.Content.ToArray());
    }

    // a file over the limit is not read at all; its length is enough for the validator to refuse it
    [Fact]
    public async Task AddVisitImage_OfATooLargeFile_PassesOnlyItsLength()
    {
        // Arrange
        AddVisitImageRequestCommand? sent = null;
        Mock<ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>> handler = CaptureHandler(
            command => sent = command, Result.Failure<VisitImageModel>(VisitsApiErrors.ImageFileTooLarge(10)));
        using var stream = new MemoryStream(Jpeg);
        var file = new FormFile(stream, 0, AddVisitImageCommandValidator.MaxBytes + 1, "file", "huge.jpg");

        // Act
        Results<Ok<VisitImageModel>, ProblemHttpResult> result =
            await VisitEndpoints.AddVisitImage(7, file, handler.Object);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        Assert.NotNull(sent);
        Assert.Equal(AddVisitImageCommandValidator.MaxBytes + 1, sent.Length);
        Assert.True(sent.Content.IsEmpty);
    }

    [Fact]
    public async Task AddVisitImage_WithoutAFile_PassesALengthOfZero()
    {
        // Arrange
        AddVisitImageRequestCommand? sent = null;
        Mock<ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>> handler = CaptureHandler(
            command => sent = command, Result.Failure<VisitImageModel>(VisitsApiErrors.ImageFileRequired()));

        // Act
        await VisitEndpoints.AddVisitImage(7, null, handler.Object);

        // Assert
        Assert.NotNull(sent);
        Assert.Equal(0, sent.Length);
        Assert.True(sent.Content.IsEmpty);
    }

    [Fact]
    public async Task GetVisitImage_StreamsTheFileWithItsContentType()
    {
        // Arrange
        await using var content = new MemoryStream(Jpeg);
        var handler = new Mock<IQueryHandler<VisitImageRequestQuery, VisitImageFileModel>>();
        handler.Setup(h => h.Handle(It.Is<VisitImageRequestQuery>(q => q.VisitId == 7 && q.VisitImageId == 21),
            It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success(new VisitImageFileModel
        {
            Content = content, ContentType = "image/jpeg", FileName = "Khada.jpg"
        }));

        // Act
        Results<FileStreamHttpResult, ProblemHttpResult> result = await VisitEndpoints.GetVisitImage(7, 21, handler.Object);

        // Assert
        FileStreamHttpResult file = Assert.IsType<FileStreamHttpResult>(result.Result);
        Assert.Same(content, file.FileStream);
        Assert.Equal("image/jpeg", file.ContentType);
    }

    [Fact]
    public async Task GetVisitImage_ForAMissingImage_AnswersNotFound()
    {
        // Arrange
        var handler = new Mock<IQueryHandler<VisitImageRequestQuery, VisitImageFileModel>>();
        handler.Setup(h => h.Handle(It.IsAny<VisitImageRequestQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<VisitImageFileModel>(VisitsApiErrors.VisitImageNotFound(7, 21)));

        // Act
        Results<FileStreamHttpResult, ProblemHttpResult> result = await VisitEndpoints.GetVisitImage(7, 21, handler.Object);

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
    }

    private static Mock<ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>> CaptureHandler(
        Action<AddVisitImageRequestCommand> capture, Result<VisitImageModel> answer)
    {
        var handler = new Mock<ICommandHandler<AddVisitImageRequestCommand, VisitImageModel>>();
        handler.Setup(h => h.Handle(It.IsAny<AddVisitImageRequestCommand>(), It.IsAny<CancellationToken>()))
            .Callback<AddVisitImageRequestCommand, CancellationToken>((command, _) => capture(command))
            .ReturnsAsync(answer);
        return handler;
    }
}
