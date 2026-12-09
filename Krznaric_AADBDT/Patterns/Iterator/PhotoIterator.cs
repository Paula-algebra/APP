using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Iterator
{
    public class PhotoIterator : IPhotoIterator
    {
        private readonly List<Photo> _photos;
        private int _currentIndex = 0;

        public PhotoIterator(List<Photo> photos)
        {
            _photos = photos;
        }

        public bool HasNext()
        {
            return _currentIndex < _photos.Count;
        }

        public Photo Next()
        {
            return _photos[_currentIndex++];
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
    }
}