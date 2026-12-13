using Krznaric_AADBDT.Data;
using Krznaric_AADBDT.Patterns.Adapter;
using Krznaric_AADBDT.Patterns.Command;
using Krznaric_AADBDT.Patterns.Observer;
using Krznaric_AADBDT.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using System.IO;
using Krznaric_AADBDT.Metrics;

namespace Krznaric_AADBDT.Patterns.Facade
{
    public class PhotoFacade : IPhotoFacade
    {
        private readonly AppDbContext _context;
        private readonly IPhotoStorage _photoStorage;
        private readonly IActionSubject _actionSubject;

        public PhotoFacade(
            AppDbContext context,
            IPhotoStorage photoStorage,
            IActionSubject actionSubject,
            LoggerObserver loggerObserver)
        {
            _context = context;
            _photoStorage = photoStorage;
            _actionSubject = actionSubject;
            _actionSubject.Attach(loggerObserver);
        }

        public void UploadPhoto(UploadPhotoCommand command)
        {
            if (command.Photo == null)
            {
                return;
            }

            var formatExtension = "." + command.FormatOption.ToLower();
            var photoName = Guid.NewGuid().ToString("N") + formatExtension;

            using var image = Image.Load(command.Photo.OpenReadStream());

            var size = GetResizeSize(command.ResizeOption);

            if (size != null)
            {
                image.Mutate(x => x.Resize(size.Value));
            }

            var location = _photoStorage.Save(image, photoName, command.FormatOption);

            var photoEntity = new Photo
            {
                Location = location,
                Description = command.Description,
                Hashtags = CleanHashtags(command.Hashtags),
                UserId = command.UserId,
                UploadDateTime = DateTime.Now,
                SizeBytes = command.Photo.Length
            };

            _context.Photos.Add(photoEntity);
            _context.SaveChanges();

            _actionSubject.Notify(command.UserId, "Uploaded photo");
            AppMetrics.PhotosUploaded.Add(1);

        }

            public static string CleanHashtags(string? hashtags)
            {
                if (hashtags == null)
                {
                    return "";
                }

                var tags = hashtags
                    .Replace(",", " ")
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(tag => tag.Trim())
                    .Where(tag => !string.IsNullOrWhiteSpace(tag))
                    .Select(tag => tag.StartsWith("#") ? tag : "#" + tag)
                    .Select(tag => tag.ToLower())
                    .Distinct();

                return string.Join(" ", tags);
            }

            public static bool CanChange(Photo photo, string userId, bool isAdmin)
            {
                return photo.UserId == userId || isAdmin;
            }

            public static Size? GetResizeSize(string resizeOption) => resizeOption switch
            {
                "800x600" => new Size(800, 600),
                "400x300" => new Size(400, 300),
                _ => null
            };

        public void EditPhoto(EditPhotoCommand command)
        {
            var photo = _context.Photos.FirstOrDefault(p => p.Id == command.PhotoId);

            if (photo == null)
            {
                return;
            }

            if (!CanChange(photo, command.UserId, command.IsAdmin))
            {
                return;
            }

            photo.Description = command.Description;
            photo.Hashtags = command.Hashtags;

            _context.SaveChanges();

            _actionSubject.Notify(command.UserId, "Edited photo");
        }

        public void DeletePhoto(DeletePhotoCommand command)
        {
            var photo = _context.Photos.Find(command.PhotoId);

            if (photo == null)
            {
                return;
            }

            if (!CanChange(photo, command.UserId, command.IsAdmin))
            {
                return;
            }

            _photoStorage.Delete(photo.Location);

            _context.Photos.Remove(photo);
            _context.SaveChanges();

            _actionSubject.Notify(command.UserId, "Deleted photo");
        }

        public PhotoDownload DownloadOriginal(DownloadOriginalCommand command)
        {
            var photo = _context.Photos.FirstOrDefault(p => p.Id == command.PhotoId);

            if (photo == null)
            {
                return new PhotoDownload { Found = false };
            }

            var filePath = _photoStorage.GetPhysicalPath(photo.Location);

            if (!File.Exists(filePath))
            {
                return new PhotoDownload { Found = false };
            }

            _actionSubject.Notify(command.UserId, "Downloaded original photo");

            return new PhotoDownload
            {
                Found = true,
                PhysicalPath = filePath,
                FileName = Path.GetFileName(filePath)
            };
        }

        public PhotoDownload DownloadEdited(DownloadEditedCommand command)
        {
            var photo = _context.Photos.FirstOrDefault(p => p.Id == command.PhotoId);

            if (photo == null)
            {
                return new PhotoDownload { Found = false };
            }

            var filePath = _photoStorage.GetPhysicalPath(photo.Location);

            if (!File.Exists(filePath))
            {
                return new PhotoDownload { Found = false };
            }

            using var image = Image.Load(filePath);

            var size = GetResizeSize(command.ResizeOption);

            if (size != null)
            {
                image.Mutate(x => x.Resize(size.Value));
            }

            if (command.FilterOption == "sepia")
            {
                image.Mutate(x => x.Sepia());
            }
            else if (command.FilterOption == "blur")
            {
                image.Mutate(x => x.GaussianBlur());
            }

            using var memoryStream = new MemoryStream();

            if (command.FormatOption == "jpg")
            {
                image.Save(memoryStream, new JpegEncoder());
            }
            else if (command.FormatOption == "png")
            {
                image.Save(memoryStream, new PngEncoder());
            }
            else if (command.FormatOption == "bmp")
            {
                image.Save(memoryStream, new BmpEncoder());
            }

            memoryStream.Position = 0;

            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(photo.Location);
            var downloadFileName = fileNameWithoutExtension + "." + command.FormatOption.ToLower();

            _actionSubject.Notify(command.UserId, $"Downloaded processed photo ({command.ResizeOption}, {command.FormatOption}, {command.FilterOption})");

            return new PhotoDownload
            {
                Found = true,
                Bytes = memoryStream.ToArray(),
                FileName = downloadFileName
            };
        }

        public int CountPhotos(string userId)
        {
            return _context.Photos.Count(p => p.UserId == userId);
        }
    }
}