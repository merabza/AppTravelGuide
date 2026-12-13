using System;
using System.Collections.Generic;
using System.IO;

namespace AppTravelGuide.Application.Visits;

//სურათის ფორმატი ფაილის დასაწყისის ხელმოწერით დგინდება და არა კლიენტის სახელით ან Content-Type-ით, რომ საქაღალდეში
//მხოლოდ სურათი მოხვდეს. ბრაუზერი სურათს ატვირთვამდე JPEG-ად ამცირებს, PNG და WebP მაშინ მოდის, როცა შემცირება ვერ მოხერხდა
public static class VisitImageFormats
{
    private const string DefaultContentType = "application/octet-stream";

    //CLI-ის ImageFileSelector-ის გაფართოებებიც: საქაღალდეში მისი ფაილებიცაა
    private static readonly Dictionary<string, string> ContentTypesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif",
        [".bmp"] = "image/bmp",
        [".heic"] = "image/heic"
    };

    private static ReadOnlySpan<byte> JpegSignature => [0xFF, 0xD8, 0xFF];
    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    //ფაილის გაფართოება (.jpg, .png, .webp); null, თუ ეს არცერთი არ არის
    public static string? DetectExtension(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith(JpegSignature))
        {
            return ".jpg";
        }

        if (content.StartsWith(PngSignature))
        {
            return ".png";
        }

        //RIFF....WEBP
        return content.Length >= 12 && content.StartsWith("RIFF"u8) && content[8..12].SequenceEqual("WEBP"u8)
            ? ".webp"
            : null;
    }

    public static string GetContentType(string fileName)
    {
        return ContentTypesByExtension.GetValueOrDefault(Path.GetExtension(fileName), DefaultContentType);
    }
}
