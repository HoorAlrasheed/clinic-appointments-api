using SkiaSharp;

namespace ClinicApp.Services;

public sealed class ProfilePhotoStorage(IWebHostEnvironment environment, IConfiguration configuration,
    ILogger<ProfilePhotoStorage> logger)
{
    public const int MaxFileBytes = 2 * 1024 * 1024;
    public const int MaxRequestBytes = MaxFileBytes + 64 * 1024;
    public const int MaxImageMegapixels = 16;
    private readonly string directory = Path.GetFullPath(
        configuration["ProfilePhotos:Directory"] ?? "App_Data/profile-photos", environment.ContentRootPath);

    public (Stream Content, string ContentType) Open(string? fileName)
    {
        if (fileName is null)
        {
            var fallback = typeof(ProfilePhotoStorage).Assembly.GetManifestResourceStream(
                "ClinicApp.Assets.default-profile-photo.png")!;
            return (fallback, "image/png");
        }

        // Keep in-flight downloads readable if a replacement or deletion removes the file.
        var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Open, FileAccess.Read,
            FileShare.Read | FileShare.Delete, bufferSize: 4096, useAsync: true);
        return (stream, fileName.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg");
    }

    public static string? GetValidatedExtension(IFormFile file)
    {
        using var input = file.OpenReadStream();
        using var codec = SKCodec.Create(input);
        var extension = codec?.EncodedFormat switch
        {
            SKEncodedImageFormat.Png => ".png",
            SKEncodedImageFormat.Jpeg => ".jpg",
            _ => null
        };

        if (codec is null || extension is null) return null;

        var info = codec.Info;
        if ((long)info.Width * info.Height > MaxImageMegapixels * 1_000_000) return null;

        using var bitmap = new SKBitmap(info);
        if (codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success) return null;

        // A decoder can recover the pixels from some files whose end marker was truncated.
        ReadOnlySpan<byte> endMarker = codec.EncodedFormat == SKEncodedImageFormat.Png
            ? [0, 0, 0, 0, 0x49, 0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82]
            : [0xFF, 0xD9];
        if (input.Length < endMarker.Length) return null;

        Span<byte> actualEnd = stackalloc byte[endMarker.Length];
        input.Seek(-endMarker.Length, SeekOrigin.End);
        input.ReadExactly(actualEnd);
        return actualEnd.SequenceEqual(endMarker) ? extension : null;
    }

    public async Task<string> SaveAsync(IFormFile file, string extension, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(directory, fileName);
        var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 4096, useAsync: true);
        try
        {
            await using (stream)
            {
                await file.CopyToAsync(stream, cancellationToken);
            }
            return fileName;
        }
        catch
        {
            Delete(fileName);
            throw;
        }
    }

    public void Delete(string? fileName)
    {
        if (fileName is null) return;

        try
        {
            File.Delete(Path.Combine(directory, fileName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not delete obsolete profile photo {FileName}", fileName);
        }
    }
}
