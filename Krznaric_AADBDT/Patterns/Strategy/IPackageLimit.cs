using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Strategy
{
    public interface IPackageLimit
    {
        UserPackage Package { get; }
        int? PhotoLimit { get; }
        bool CanUpload(int currentPhotoCount);
        string GetLimitMessage();
    }
}