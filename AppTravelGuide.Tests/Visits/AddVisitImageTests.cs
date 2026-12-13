using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Visits.AddVisitImage;
using AppTravelGuideShared.Contracts.ErrorModels;
using AppTravelGuideShared.Contracts.Models;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Visits;

public sealed class AddVisitImageTests
{
    private const string SavedFileName = "visit7_20261213_101530_1a2b3c4d.jpg";

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02];

    private readonly Mock<IVisitsRepository> _repository = new();
    private readonly Mock<IVisitImageStorage> _storage = new();
    private readonly AddVisitImageCommandHandler _sut;

    public AddVisitImageTests()
    {
        _sut = new AddVisitImageCommandHandler(_repository.Object, _storage.Object);
    }

    [Fact]
    public async Task Handler_SavesTheFileAndItsRow_AndReturnsTheImage()
    {
        // Arrange
        var image = new VisitImageModel { VisitImageId = 21, FileName = SavedFileName };
        _repository.Setup(r => r.VisitExists(7)).Returns(true);
        _storage.Setup(s => s.Save(7, ".jpg", It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(SavedFileName);
        _repository.Setup(r => r.AddVisitImage(7, SavedFileName)).Returns(image);

        // Act
        Result<VisitImageModel> result = await _sut.Handle(Command(7, Jpeg), CancellationToken.None);

        // Assert
        Assert.Same(image, result.Value);
        _storage.Verify(s => s.Save(7, ".jpg", It.Is<ReadOnlyMemory<byte>>(m => m.ToArray().SequenceEqual(Jpeg)),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handler_ForAnUnknownVisit_ReturnsVisitNotFound_AndSavesNothing()
    {
        // Act
        Result<VisitImageModel> result = await _sut.Handle(Command(7, Jpeg), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.VisitNotFound), result.Error.Code);
        _storage.Verify(s => s.Save(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handler_ForAFileThatIsNoImage_ReturnsImageTypeNotSupported_AndSavesNothing()
    {
        // Arrange
        _repository.Setup(r => r.VisitExists(7)).Returns(true);

        // Act
        Result<VisitImageModel> result = await _sut.Handle(Command(7, "<html>"u8.ToArray()), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.ImageTypeNotSupported), result.Error.Code);
        _storage.Verify(s => s.Save(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handler_WhenTheRowCannotBeSaved_DeletesTheFile_AndRethrows()
    {
        // Arrange
        _repository.Setup(r => r.VisitExists(7)).Returns(true);
        _storage.Setup(s => s.Save(7, ".jpg", It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(SavedFileName);
        _repository.Setup(r => r.AddVisitImage(7, SavedFileName)).Throws(new InvalidOperationException("database"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Handle(Command(7, Jpeg), CancellationToken.None));
        _storage.Verify(s => s.Delete(SavedFileName), Times.Once);
    }

    [Fact]
    public void Validator_AcceptsAFileUpToTheLimit()
    {
        Assert.Empty(ValidationCodes(AddVisitImageCommandValidator.MaxBytes));
    }

    [Fact]
    public void Validator_RejectsAMissingFile()
    {
        Assert.Equal([nameof(VisitsApiErrors.ImageFileRequired)], ValidationCodes(0));
    }

    [Fact]
    public void Validator_RejectsAFileOverTheLimit()
    {
        Assert.Equal([nameof(VisitsApiErrors.ImageFileTooLarge)], ValidationCodes(AddVisitImageCommandValidator.MaxBytes + 1));
    }

    private static string[] ValidationCodes(long length)
    {
        return
        [
            .. new AddVisitImageCommandValidator()
                .Validate(new AddVisitImageRequestCommand { VisitId = 7, Length = length }).Errors
                .Select(e => e.ErrorCode)
        ];
    }

    private static AddVisitImageRequestCommand Command(int visitId, byte[] content)
    {
        return new AddVisitImageRequestCommand { VisitId = visitId, Length = content.Length, Content = content };
    }
}
