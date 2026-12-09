using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Patterns.Command
{
    public class ApplyPackageCommand : ICommand
    {
        private readonly AppUser _user;

        public ApplyPackageCommand(AppUser user)
        {
            _user = user;
        }

        public void Execute()
        {
            if (_user.PendingPackage != null &&
                _user.PackageChangeEffectiveDate != null &&
                _user.PackageChangeEffectiveDate.Value.Date <= DateTime.Today)
            {
                _user.Package = _user.PendingPackage.Value;
                _user.PendingPackage = null;
                _user.PackageChangeEffectiveDate = null;
            }
        }
    }
}