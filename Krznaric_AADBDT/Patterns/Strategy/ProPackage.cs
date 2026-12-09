using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Strategy
{
    public class ProPackage : IPackageLimit
    {
        public UserPackage Package => UserPackage.Pro;
        public int? PhotoLimit => null;
        public bool CanUpload(int currentPhotoCount)
        {
            return true;
        }
        public string GetLimitMessage()
        {
            return string.Empty;
        }
    }
}