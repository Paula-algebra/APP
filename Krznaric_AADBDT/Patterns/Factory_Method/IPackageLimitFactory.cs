using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Strategy;

namespace Krznaric_AADBDT.Patterns.Factory_Method
{
    public interface IPackageLimitFactory
    {
        IPackageLimit Create(UserPackage package);
    }
}