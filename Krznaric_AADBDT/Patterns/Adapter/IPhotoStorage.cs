using SixLabors.ImageSharp;

namespace Krznaric_AADBDT.Patterns.Adapter
{
    public interface IPhotoStorage
    {
        string Save(Image image, string fileName, string formatOption);

        void Delete(string photoLocation);

        string GetPhysicalPath(string photoLocation);
    }
}