using Krznaric_AADBDT.Controllers;
using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Factory_Method;
using Microsoft.AspNetCore.Mvc;

namespace Krznaric_AADBDT.Tests.Integration
{
    public class GalleryIntegrationTests
    {
        [Fact]
        public void Index_ByDefault_ReturnsTenNewestPhotos()
        {
            using var context = TestDatabase.Create();
            var user = new AppUser { UserName = "anna@test.com" };
            for (int day = 1; day <= 12; day++)
            {
                context.Photos.Add(new Photo
                {
                    Location = $"/uploaded/{day}.jpg",
                    User = user,
                    UploadDateTime = new DateTime(2026, 1, day),
                });
            }
            context.SaveChanges();
            var controller = new PhotoController(context, new PackageLimitFactory(), null!);

            var result = controller.Index("", "", null, null, null, null);

            var view = Assert.IsType<ViewResult>(result);
            var photos = Assert.IsType<List<Photo>>(view.Model);
            Assert.Equal(10, photos.Count);
            Assert.Equal(new DateTime(2026, 1, 12), photos[0].UploadDateTime);
            Assert.Equal(new DateTime(2026, 1, 3), photos[9].UploadDateTime);
        }

        [Fact]
        public void Index_SearchByHashtag_ReturnsOnlyMatchingPhotos()
        {
            using var context = TestDatabase.Create();
            var user = new AppUser { UserName = "anna@test.com" };
            context.Photos.Add(new Photo { Location = "/uploaded/1.jpg", User = user, Hashtags = "#sunset #beach" });
            context.Photos.Add(new Photo { Location = "/uploaded/2.jpg", User = user, Hashtags = "#city" });
            context.Photos.Add(new Photo { Location = "/uploaded/3.jpg", User = user, Hashtags = null });
            context.SaveChanges();
            var controller = new PhotoController(context, new PackageLimitFactory(), null!);

            var result = controller.Index("sunset", "", null, null, null, null);

            var view = Assert.IsType<ViewResult>(result);
            var photos = Assert.IsType<List<Photo>>(view.Model);
            var photo = Assert.Single(photos);
            Assert.Equal("/uploaded/1.jpg", photo.Location);
        }

        [Fact]
        public void Index_FilterByAuthor_ReturnsOnlyTheirPhotos()
        {
            using var context = TestDatabase.Create();
            var anna = new AppUser { UserName = "anna@test.com" };
            var marko = new AppUser { UserName = "marko@test.com" };
            context.Photos.Add(new Photo { Location = "/uploaded/1.jpg", User = anna });
            context.Photos.Add(new Photo { Location = "/uploaded/2.jpg", User = anna });
            context.Photos.Add(new Photo { Location = "/uploaded/3.jpg", User = marko });
            context.SaveChanges();
            var controller = new PhotoController(context, new PackageLimitFactory(), null!);

            var result = controller.Index("", "ANNA", null, null, null, null);

            var view = Assert.IsType<ViewResult>(result);
            var photos = Assert.IsType<List<Photo>>(view.Model);
            Assert.Equal(2, photos.Count);
            Assert.All(photos, photo => Assert.Equal("anna@test.com", photo.User.UserName));
        }
    }
}