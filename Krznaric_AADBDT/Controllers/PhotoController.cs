using Krznaric_AADBDT.Data;
using Krznaric_AADBDT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Krznaric_AADBDT.Patterns.Factory_Method;
using Krznaric_AADBDT.Patterns.Facade;
using Krznaric_AADBDT.Patterns.Command;
using Krznaric_AADBDT.Patterns.Iterator;
using Krznaric_AADBDT.Aspects;
using Krznaric_AADBDT.Metrics;


namespace Krznaric_AADBDT.Controllers
{
    [Authorize]
    public class PhotoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPackageLimitFactory _packageLimitFactory;
        private readonly IPhotoFacade _photoFacade;

        public PhotoController(
            AppDbContext context,
            IPackageLimitFactory packageLimitFactory,
            IPhotoFacade photoFacade
            )
        {
            _context = context;
            _packageLimitFactory = packageLimitFactory;
            _photoFacade = photoFacade;
        }

        public IActionResult Upload()
        {
            return View();
        }

       [HttpPost]
       [MeasureTime]
       public IActionResult Upload(IFormFile photo, string? description, string? hashtags, string resizeOption, string formatOption)
       {
           var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
           var user = _context.Users.FirstOrDefault(u => u.Id == userId);
                if (user == null)
                {
                    return RedirectToAction("Index");
                }
           var applyPackageCommand = new ApplyPackageCommand(user);
           applyPackageCommand.Execute();
           _context.SaveChanges();

           var photoCount = _context.Photos.Count(p => p.UserId == userId);

           var packageLimit = _packageLimitFactory.Create(user.Package);

           if (!packageLimit.CanUpload(photoCount))
           {
               ModelState.AddModelError(string.Empty, packageLimit.GetLimitMessage());
               return View();
           }

           var uploadCommand = new UploadPhotoCommand(
               photo,
               description,
               hashtags,
               resizeOption,
               formatOption,
               userId ?? string.Empty);

           _photoFacade.UploadPhoto(uploadCommand);

           return View();
       }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var deleteCommand = new DeletePhotoCommand(id, userId, User.IsInRole("Admin"));
            _photoFacade.DeletePhoto(deleteCommand);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        public IActionResult Edit(Photo updatedPhoto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var cleanedHashtags = string.IsNullOrWhiteSpace(updatedPhoto.Hashtags)
                ? new List<string>()
                : updatedPhoto.Hashtags
                    .Replace(",", " ")
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(tag => tag.Trim())
                    .Where(tag => !string.IsNullOrWhiteSpace(tag))
                    .Select(tag => tag.StartsWith("#") ? tag : "#" + tag)
                    .Select(tag => tag.ToLower())
                    .Distinct()
                    .ToList();

            var editCommand = new EditPhotoCommand(
                updatedPhoto.Id,
                updatedPhoto.Description,
                string.Join(" ", cleanedHashtags),
                userId,
                User.IsInRole("Admin"));

            _photoFacade.EditPhoto(editCommand);

            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        [MeasureTime]
        public IActionResult Index(string search, string author, DateTime? dateFrom, DateTime? dateTo, long? minSize, long? maxSize, bool all=false)
        {
            var photos = _context.Photos.Include(p => p.User).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var tags = search
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);
                photos = photos.Where(p =>
                    tags.Any(tag => p.Hashtags.ToLower().Contains("#" + tag.ToLower()))
                );
            }
            if (!string.IsNullOrEmpty(author))
            {
                photos = photos.Where(p => p.User.UserName.ToLower().Contains(author.ToLower()));
            }
            if (dateFrom.HasValue)
            {
                photos = photos.Where(p => p.UploadDateTime >= dateFrom.Value);
            }
            if (dateTo.HasValue)
            {
                photos = photos.Where(p => p.UploadDateTime <= dateTo.Value.AddDays(1).AddTicks(-1));
            }
            if (minSize.HasValue)
            {
                photos = photos.Where(p => p.SizeBytes >= minSize.Value);
            }
            if (maxSize.HasValue)
            {
                photos = photos.Where(p => p.SizeBytes <= maxSize.Value);
            }


            var orderedPhotos = photos.OrderByDescending(p => p.UploadDateTime);

            var latestPhotos = all
                ? orderedPhotos.ToList()
                : orderedPhotos.Take(10).ToList();

            ViewBag.TotalPhotos = photos.Count();
            ViewBag.ShowingAll = all;

            var photoCollection = new PhotoCollection();

            foreach (var photo in latestPhotos)
            {
                photoCollection.Add(photo);
            }

            var iterator = photoCollection.CreateIterator();
            var result = new List<Photo>();

            while (iterator.HasNext())
            {
                result.Add(iterator.Next());
            }

            return View(result);
        }

        [AllowAnonymous]
        [MeasureTime]
        public IActionResult DownloadOriginal(int id)
        {
            var userId = User.Identity != null && User.Identity.IsAuthenticated
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                : null;

            var command = new DownloadOriginalCommand(id, userId);
            var result = _photoFacade.DownloadOriginal(command);

            if (!result.Found || result.PhysicalPath == null)
            {
                return NotFound();
            }

            AppMetrics.PhotosDownloaded.Add(1, new KeyValuePair<string, object?>("type", "original"));
            return PhysicalFile(result.PhysicalPath, result.ContentType, result.FileName);
        }

        [AllowAnonymous]
        [MeasureTime]
        public IActionResult DownloadProcessed(int id, string resizeOption, string formatOption, string filterOption)
        {
            var userId = User.Identity != null && User.Identity.IsAuthenticated
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                : null;

            var command = new DownloadEditedCommand(id, resizeOption, formatOption, filterOption, userId);
            var result = _photoFacade.DownloadEdited(command);

            if (!result.Found || result.Bytes == null)
            {
                return NotFound();
            }

            AppMetrics.PhotosDownloaded.Add(1, new KeyValuePair<string, object?>("type", "processed"));
            return File(result.Bytes, result.ContentType, result.FileName);
        }



    }
}
