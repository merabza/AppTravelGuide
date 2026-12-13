using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Infrastructure.Storage;
using Xunit;

namespace AppTravelGuide.Tests.Storage;

// The storage works in its own folder under the temp path, which the test removes afterwards.
public sealed class VisitImageStorageTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 10, 15, 30, TimeSpan.Zero);
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02];

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"AppTravelGuideTests_{Guid.NewGuid():N}");
    private readonly VisitImageStorage _sut;

    public VisitImageStorageTests()
    {
        _sut = new VisitImageStorage(new VisitImagesSettings { FolderPath = _folder }, new FixedTimeProvider(Now));
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, true);
        }
    }

    [Fact]
    public async Task Save_WritesTheContentUnderANewServerMadeName_CreatingTheFolder()
    {
        // Act
        string fileName = await _sut.Save(7, ".jpg", Jpeg, CancellationToken.None);

        // Assert
        Assert.Matches("^visit7_20261213_101530_[0-9a-f]{8}\\.jpg$", fileName);
        Assert.Equal(Jpeg, await File.ReadAllBytesAsync(Path.Combine(_folder, fileName)));
    }

    [Fact]
    public async Task Save_TwiceInOneSecond_KeepsBothFiles()
    {
        // Act
        string first = await _sut.Save(7, ".jpg", Jpeg, CancellationToken.None);
        string second = await _sut.Save(7, ".jpg", Jpeg, CancellationToken.None);

        // Assert
        Assert.NotEqual(first, second);
        Assert.Equal(2, Directory.GetFiles(_folder).Length);
    }

    [Fact]
    public async Task Save_WithoutAConfiguredFolder_Throws()
    {
        // Arrange
        var sut = new VisitImageStorage(new VisitImagesSettings(), new FixedTimeProvider(Now));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Save(7, ".jpg", Jpeg, CancellationToken.None));
    }

    [Fact]
    public async Task OpenRead_ReadsTheSavedFile()
    {
        // Arrange
        string fileName = await _sut.Save(7, ".jpg", Jpeg, CancellationToken.None);

        // Act
        await using Stream? stream = _sut.OpenRead(fileName);

        // Assert
        Assert.NotNull(stream);
        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy);
        Assert.Equal(Jpeg, copy.ToArray());
    }

    [Fact]
    public void OpenRead_OfAMissingFile_IsNull()
    {
        Assert.Null(_sut.OpenRead("missing.jpg"));
    }

    // only a bare file name is looked up, so nothing outside the folder can be read
    [Theory]
    [InlineData("..\\secret.jpg")]
    [InlineData("../secret.jpg")]
    [InlineData("sub\\photo.jpg")]
    [InlineData("C:\\Windows\\win.ini")]
    [InlineData("..")]
    [InlineData("")]
    public async Task OpenRead_OfAPath_IsNull(string fileName)
    {
        // Arrange: a file that the path would reach from the parent folder
        Directory.CreateDirectory(Path.Combine(_folder, "sub"));
        await File.WriteAllBytesAsync(Path.Combine(_folder, "sub", "photo.jpg"), Jpeg);

        // Act & Assert
        Assert.Null(_sut.OpenRead(fileName));
    }

    [Fact]
    public async Task Delete_RemovesTheFile()
    {
        // Arrange
        string fileName = await _sut.Save(7, ".jpg", Jpeg, CancellationToken.None);

        // Act
        _sut.Delete(fileName);

        // Assert
        Assert.False(File.Exists(Path.Combine(_folder, fileName)));
    }

    [Fact]
    public async Task Delete_OfAPath_LeavesTheFileAlone()
    {
        // Arrange
        Directory.CreateDirectory(Path.Combine(_folder, "sub"));
        string filePath = Path.Combine(_folder, "sub", "photo.jpg");
        await File.WriteAllBytesAsync(filePath, Jpeg);

        // Act
        _sut.Delete("sub\\photo.jpg");

        // Assert
        Assert.True(File.Exists(filePath));
    }

    [Fact]
    public void Delete_OfAMissingFile_DoesNothing()
    {
        Directory.CreateDirectory(_folder);

        _sut.Delete("missing.jpg");

        Assert.Empty(Directory.GetFiles(_folder));
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
