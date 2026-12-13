using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Factory_Method;
using Krznaric_AADBDT.Patterns.Strategy;

namespace Krznaric_AADBDT.Tests.Unit
{
    public class PackageLimitFactoryTests
    {
        [Theory]
        [InlineData(UserPackage.Free, typeof(FreePackage))]
        [InlineData(UserPackage.Gold, typeof(GoldPackage))]
        [InlineData(UserPackage.Pro, typeof(ProPackage))]
        public void Create_ReturnsStrategyForPackage(UserPackage package, Type expectedType)
        {
            var factory = new PackageLimitFactory();

            var result = factory.Create(package);

            Assert.IsType(expectedType, result);
        }
    }
}