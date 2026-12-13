using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AppTravelGuide.Application.Repositories;

namespace AppTravelGuide.Infrastructure.Storage;

//სურათები საქაღალდეში, რომელიც CLI-სა და ვებ-აპს საერთო აქვთ. ახალი ფაილის სახელს სერვერი ქმნის
//(visit{VisitId}_{დრო}_{შემთხვევითი}.jpg) და არსებულს არასოდეს გადააწერს; წასაკითხი და წასაშლელი სახელი მხოლოდ
//ფაილის სახელი შეიძლება იყოს, გზის გარეშე, რომ საქაღალდის გარეთ ვერაფერი გაიხსნას
public sealed class VisitImageStorage(VisitImagesSettings settings, TimeProvider timeProvider) : IVisitImageStorage
{
    private const int BufferSize = 81920;

    public async Task<string> Save(int visitId, string extension, ReadOnlyMemory<byte> content,
        CancellationToken cancellationToken)
    {
        string folder = GetFolder();
        Directory.CreateDirectory(folder);

        //დრო სახელს კითხვადს ხდის, შემთხვევითი ნაწილი ერთ წამში ატვირთულ რამდენიმე სურათს არჩევს
        string randomPart = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)[..8];
        string fileName = string.Create(CultureInfo.InvariantCulture,
            $"visit{visitId}_{timeProvider.GetLocalNow():yyyyMMdd_HHmmss}_{randomPart}{extension}");
        string filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            BufferSize, true);
        await stream.WriteAsync(content, cancellationToken);
        return fileName;
    }

    public Stream? OpenRead(string fileName)
    {
        string? filePath = GetFilePath(fileName);
        return filePath is not null && File.Exists(filePath)
            ? new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, true)
            : null;
    }

    public void Delete(string fileName)
    {
        string? filePath = GetFilePath(fileName);
        if (filePath is not null && File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    private string? GetFilePath(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName) ||
            fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || fileName is "." or "..")
        {
            return null;
        }

        return Path.Combine(GetFolder(), fileName);
    }

    private string GetFolder()
    {
        return string.IsNullOrWhiteSpace(settings.FolderPath)
            ? throw new InvalidOperationException(
                $"{VisitImagesSettings.SectionName}:{nameof(VisitImagesSettings.FolderPath)} is not configured")
            : settings.FolderPath;
    }
}
