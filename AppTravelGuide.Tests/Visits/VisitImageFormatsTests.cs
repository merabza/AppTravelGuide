using AppTravelGuide.Application.Visits;
using Xunit;

namespace AppTravelGuide.Tests.Visits;

// The format is told by the first bytes of the file, never by the name or the Content-Type the client sends.
public sealed class VisitImageFormatsTests
{
    [Fact]
    public void DetectExtension_OfAJpeg_IsJpg()
    {
        Assert.Equal(".jpg", VisitImageFormats.DetectExtension([0xFF, 0xD8, 0xFF, 0xE0, 0x00]));
    }

    [Fact]
    public void DetectExtension_OfAPng_IsPng()
    {
        Assert.Equal(".png", VisitImageFormats.DetectExtension([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]));
    }

    [Fact]
    public void DetectExtension_OfAWebP_IsWebp()
    {
        Assert.Equal(".webp", VisitImageFormats.DetectExtension("RIFF\x10\x00\x00\x00WEBPVP8 "u8));
    }

    [Fact]
    public void DetectExtension_OfARiffThatIsNotWebP_IsNull()
    {
        Assert.Null(VisitImageFormats.DetectExtension("RIFF\x10\x00\x00\x00WAVEfmt "u8));
    }

    [Fact]
    public void DetectExtension_OfAnotherFile_IsNull()
    {
        Assert.Null(VisitImageFormats.DetectExtension("<html><body></body></html>"u8));
    }

    [Fact]
    public void DetectExtension_OfAnEmptyFile_IsNull()
    {
        Assert.Null(VisitImageFormats.DetectExtension([]));
    }

    [Theory]
    [InlineData("visit7_20261213_101530_1a2b3c4d.jpg", "image/jpeg")]
    [InlineData("Khada.JPG", "image/jpeg")]
    [InlineData("photo.jpeg", "image/jpeg")]
    [InlineData("photo.png", "image/png")]
    [InlineData("photo.webp", "image/webp")]
    [InlineData("photo.heic", "image/heic")]
    [InlineData("table.xlsx", "application/octet-stream")]
    [InlineData("no-extension", "application/octet-stream")]
    public void GetContentType_FollowsTheExtension(string fileName, string expected)
    {
        Assert.Equal(expected, VisitImageFormats.GetContentType(fileName));
    }
}
