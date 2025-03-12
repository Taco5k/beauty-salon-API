using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Formats.Png;
using ZXing;
using ZXing.Common;

namespace Stage.Core.Helpers;

public static class QrGenerator
{
    public static async Task<string> GenAndSaveQr(string data)
    {
        string fileName = $"{data}.png";

        string wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        if (!Directory.Exists(wwwrootPath))
        {
            Directory.CreateDirectory(wwwrootPath);
        }

        string filePath = Path.Combine(wwwrootPath, fileName);

        // Check if the file already exists
        if (File.Exists(filePath))
        {
            return fileName; // Return existing QR code filename
        }

        try
        {
            // Generate QR code using ZXing
            var qrWriter = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Height = 300, // QR code height
                    Width = 300, // QR code width
                    Margin = 1
                }
            };

            var pixelData = qrWriter.Write(data);

            // Create an ImageSharp image from the pixel data
            var image = Image.LoadPixelData<Rgba32>(pixelData.Pixels, pixelData.Width, pixelData.Height);

            // Save the image as PNG
            await image.SaveAsync(filePath, new PngEncoder());
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to generate or save QR code: {ex.Message}");
        }

        // Return the relative path to the QR code
        return $"{fileName}";
    }
}