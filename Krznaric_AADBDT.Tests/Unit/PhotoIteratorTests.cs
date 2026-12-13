using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Iterator;

namespace Krznaric_AADBDT.Tests.Unit
{
    public class PhotoIteratorTests
    {
        [Fact]
        public void Next_ReturnsPhotosInOrderAdded()
        {
            var collection = new PhotoCollection();
            collection.Add(new Photo { Id = 1 });
            collection.Add(new Photo { Id = 2 });
            var iterator = collection.CreateIterator();

            var ids = new List<int>();
            while (iterator.HasNext())
            {
                ids.Add(iterator.Next().Id);
            }

            Assert.Equal(new[] { 1, 2 }, ids);
        }

        [Fact]
        public void HasNext_EmptyCollection_ReturnsFalse()
        {
            var iterator = new PhotoCollection().CreateIterator();

            Assert.False(iterator.HasNext());
        }
    }
}