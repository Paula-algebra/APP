using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Iterator
{
    public interface IPhotoCollection
    {
        void Add(Photo photo);
        IPhotoIterator CreateIterator();
    }
}