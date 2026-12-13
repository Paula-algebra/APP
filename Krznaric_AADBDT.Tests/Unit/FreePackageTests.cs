using Krznaric_AADBDT.Patterns.Strategy;

namespace Krznaric_AADBDT.Tests.Unit
{
    public class FreePackageTests
    {
        [Fact]
        public void CanUpload_BelowLimit_ReturnsTrue()
        {
            var package = new FreePackage();

            var result = package.CanUpload(4);

            Assert.True(result);
        }

        [Fact]
        public void CanUpload_AtLimit_ReturnsFalse()
        {
            var package = new FreePackage();

            var result = package.CanUpload(5);

            Assert.False(result);
        }
    }
}