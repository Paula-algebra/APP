using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Iterator
{
    public class PhotoCollection : IPhotoCollection
    {
        private readonly List<Photo> _photos = new List<Photo>();

        public void Add(Photo photo)
        {
            _photos.Add(photo);
        }

        public IPhotoIterator CreateIterator()
        {
            return new PhotoIterator(_photos);
        }
    }
}