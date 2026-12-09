using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Strategy;

namespace Krznaric_AADBDT.Patterns.Factory_Method
{
    public class PackageLimitFactory : IPackageLimitFactory
    {
        public IPackageLimit Create(UserPackage package)
        {
            if (package == UserPackage.Free)
            {
                return new FreePackage();
            }
            if (package == UserPackage.Gold)
            {
                return new GoldPackage();
            }
            return new ProPackage();
        }
    }
}