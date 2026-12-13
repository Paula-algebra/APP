using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Strategy;

namespace Krznaric_AADBDT.Patterns.Factory_Method
{
    public class PackageLimitFactory : IPackageLimitFactory
    {
        public IPackageLimit Create(UserPackage package) => package switch
        {
            UserPackage.Free => new FreePackage(),
            UserPackage.Gold => new GoldPackage(),
            _ => new ProPackage()
        };
    }
}