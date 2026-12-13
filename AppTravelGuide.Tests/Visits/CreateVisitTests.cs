using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Visits.CreateVisit;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using TravelGuideDbPart.Db.Configurations;
using Xunit;

namespace AppTravelGuide.Tests.Visits;

public sealed class CreateVisitTests
{
    private static readonly DateTime March = new(2026, 3, 5, 14, 30, 0, DateTimeKind.Unspecified);

    private readonly Mock<IVisitsRepository> _repository = new();

    [Fact]
    public async Task Handler_SavesTheVisitForTheDay_AndReturnsItsId()
    {
        // Arrange
        _repository.Setup(r => r.LocationExists(11)).Returns(true);
        _repository.Setup(r => r.MotorcycleExists(2)).Returns(true);
        _repository.Setup(r => r.CreateVisit(11, 2, March.Date, "sunny")).Returns(42);
        var sut = new CreateVisitCommandHandler(_repository.Object);

        // Act
        Result<int> result = await sut.Handle(Command(11, 2, March, "  sunny  "), CancellationToken.None);

        // Assert
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public async Task Handler_DoesNotSaveAWhiteSpaceComment()
    {
        // Arrange
        _repository.Setup(r => r.LocationExists(11)).Returns(true);
        _repository.Setup(r => r.MotorcycleExists(2)).Returns(true);
        var sut = new CreateVisitCommandHandler(_repository.Object);

        // Act
        await sut.Handle(Command(11, 2, March, "   "), CancellationToken.None);

        // Assert
        _repository.Verify(r => r.CreateVisit(11, 2, March.Date, null), Times.Once);
    }

    [Fact]
    public async Task Handler_ForAnUnknownLocation_ReturnsLocationNotFound()
    {
        // Arrange
        _repository.Setup(r => r.MotorcycleExists(2)).Returns(true);
        var sut = new CreateVisitCommandHandler(_repository.Object);

        // Act
        Result<int> result = await sut.Handle(Command(11, 2, March, null), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.LocationNotFound), result.Error.Code);
        _repository.Verify(r => r.CreateVisit(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(),
            It.IsAny<string?>()), Times.Never);
    }

    [Fact]
    public async Task Handler_ForAnUnknownMotorcycle_ReturnsMotorcycleNotFound()
    {
        // Arrange
        _repository.Setup(r => r.LocationExists(11)).Returns(true);
        var sut = new CreateVisitCommandHandler(_repository.Object);

        // Act
        Result<int> result = await sut.Handle(Command(11, 2, March, null), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.MotorcycleNotFound), result.Error.Code);
        _repository.Verify(r => r.CreateVisit(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(),
            It.IsAny<string?>()), Times.Never);
    }

    [Fact]
    public void Validator_AcceptsACompleteVisit()
    {
        Assert.Empty(ValidationCodes(Command(11, 2, March, new string('a', CreateVisitCommandValidator.CommentMaxLength))));
    }

    [Fact]
    public void Validator_RejectsAMissingLocation()
    {
        Assert.Equal([nameof(VisitsApiErrors.LocationIdMustBePositive)], ValidationCodes(Command(0, 2, March, null)));
    }

    [Fact]
    public void Validator_RejectsAMissingMotorcycle()
    {
        Assert.Equal([nameof(VisitsApiErrors.MotorcycleIdMustBePositive)], ValidationCodes(Command(11, 0, March, null)));
    }

    [Fact]
    public void Validator_RejectsAMissingDate()
    {
        Assert.Equal([nameof(VisitsApiErrors.VisitDateRequired)], ValidationCodes(Command(11, 2, default, null)));
    }

    [Fact]
    public void Validator_RejectsADayInTheFuture()
    {
        Assert.Equal([nameof(VisitsApiErrors.VisitDateInFuture)],
            ValidationCodes(Command(11, 2, DateTime.Today.AddDays(1), null)));
    }

    [Fact]
    public void Validator_RejectsATooLongComment()
    {
        Assert.Equal([nameof(VisitsApiErrors.CommentTooLong)],
            ValidationCodes(Command(11, 2, March, new string('a', CreateVisitCommandValidator.CommentMaxLength + 1))));
    }

    [Fact]
    public void Validator_CommentMaxLength_IsTheLengthOfTheDatabaseColumn()
    {
        Assert.Equal(VisitModelConfiguration.CommentLength, CreateVisitCommandValidator.CommentMaxLength);
    }

    private static string[] ValidationCodes(CreateVisitRequestCommand command)
    {
        return [.. new CreateVisitCommandValidator().Validate(command).Errors.Select(e => e.ErrorCode)];
    }

    private static CreateVisitRequestCommand Command(int locationId, int motorcycleId, DateTime visitDate,
        string? comment)
    {
        return new CreateVisitRequestCommand
        {
            Data = new CreateVisitRequestModel
            {
                LocationId = locationId, MotorcycleId = motorcycleId, VisitDate = visitDate, Comment = comment
            }
        };
    }
}
