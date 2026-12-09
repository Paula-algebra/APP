using System.IO;
using Microsoft.AspNetCore.Hosting;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;

namespace Krznaric_AADBDT.Patterns.Adapter
{
    public class LocalPhotoStorageAdapter : IPhotoStorage
    {
        private readonly IWebHostEnvironment _environment;
        public LocalPhotoStorageAdapter(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public string Save(Image image, string fileName, string formatOption)
        {
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploaded");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, fileName);

            if (formatOption == "jpg")
            {
                image.Save(filePath, new JpegEncoder());
            }
            else if (formatOption == "png")
            {
                image.Save(filePath, new PngEncoder());
            }
            else if (formatOption == "bmp")
            {
                image.Save(filePath, new BmpEncoder());
            }

            return "/uploaded/" + fileName;
        }

        public void Delete(string photoLocation)
        {
            var filePath = GetPhysicalPath(photoLocation);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        public string GetPhysicalPath(string photoLocation)
        {
            return Path.Combine(_environment.WebRootPath, photoLocation.TrimStart('/'));
        }
    }
}