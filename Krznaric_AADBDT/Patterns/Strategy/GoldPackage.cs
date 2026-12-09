using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Singleton;

namespace Krznaric_AADBDT.Patterns.Strategy
{
    public class GoldPackage : IPackageLimit
    {
        public UserPackage Package => UserPackage.Gold;
        public int? PhotoLimit => PackageLimits.Instance.GoldPhotoLimit;
        public bool CanUpload(int currentPhotoCount)
        {
            return currentPhotoCount < PackageLimits.Instance.GoldPhotoLimit;
        }

        public string GetLimitMessage()
        {
            return $"Gold package limit reached ({PhotoLimit} photos). To upload a new photo, you can delete an existing one or upgrade your package.";
        }
    }
}