using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Singleton;

namespace Krznaric_AADBDT.Patterns.Strategy
{
    public class FreePackage : IPackageLimit
    {
        public UserPackage Package => UserPackage.Free;
        public int? PhotoLimit => PackageLimits.Instance.FreePhotoLimit;
        public bool CanUpload(int currentPhotoCount)
        {
            return currentPhotoCount < PackageLimits.Instance.FreePhotoLimit;
        }

        public string GetLimitMessage()
        {
            return $"Free package limit reached ({PhotoLimit} photos). To upload a new photo, you can delete an existing one or upgrade your package.";
        }
    }
}