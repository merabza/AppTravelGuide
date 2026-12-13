using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;
using AppTravelGuide.Application.Visits.GetVisitImage;
using AppTravelGuideShared.Contracts.ErrorModels;
using Moq;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuide.Tests.Visits;

public sealed class VisitImageQueryHandlerTests
{
    private readonly Mock<IVisitsRepository> _repository = new();
    private readonly Mock<IVisitImageStorage> _storage = new();
    private readonly VisitImageQueryHandler _sut;

    public VisitImageQueryHandlerTests()
    {
        _sut = new VisitImageQueryHandler(_repository.Object, _storage.Object);
    }

    [Fact]
    public async Task Handle_ReturnsTheFileWithTheContentTypeOfItsExtension()
    {
        // Arrange
        using var content = new MemoryStream([1, 2, 3]);
        _repository.Setup(r => r.GetVisitImageFileName(7, 21)).Returns("Khada.jpg");
        _storage.Setup(s => s.OpenRead("Khada.jpg")).Returns(content);

        // Act
        Result<VisitImageFileModel> result = await _sut.Handle(Query(7, 21), CancellationToken.None);

        // Assert
        Assert.Same(content, result.Value.Content);
        Assert.Equal("image/jpeg", result.Value.ContentType);
        Assert.Equal("Khada.jpg", result.Value.FileName);
    }

    [Fact]
    public async Task Handle_WhenTheVisitHasNoSuchImage_ReturnsVisitImageNotFound()
    {
        // Act
        Result<VisitImageFileModel> result = await _sut.Handle(Query(7, 21), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.VisitImageNotFound), result.Error.Code);
        _storage.Verify(s => s.OpenRead(It.IsAny<string>()), Times.Never);
    }

    // the CLI's files are put into and removed from the folder by hand, so a row may outlive its file
    [Fact]
    public async Task Handle_WhenTheFileIsMissing_ReturnsVisitImageFileNotFound()
    {
        // Arrange
        _repository.Setup(r => r.GetVisitImageFileName(7, 21)).Returns("Khada.jpg");

        // Act
        Result<VisitImageFileModel> result = await _sut.Handle(Query(7, 21), CancellationToken.None);

        // Assert
        Assert.Equal(nameof(VisitsApiErrors.VisitImageFileNotFound), result.Error.Code);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    private static VisitImageRequestQuery Query(int visitId, int visitImageId)
    {
        return new VisitImageRequestQuery { VisitId = visitId, VisitImageId = visitImageId };
    }
}
