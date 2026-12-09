using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Iterator
{
    public interface IPhotoIterator
    {
        bool HasNext();
        Photo Next();
        void Reset();
    }
}