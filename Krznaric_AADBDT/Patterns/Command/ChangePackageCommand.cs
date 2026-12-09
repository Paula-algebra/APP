using Krznaric_AADBDT.Models;
using System;

namespace Krznaric_AADBDT.Patterns.Command
{
    public class ChangePackageCommand : ICommand
    {
        private readonly AppUser _user;
        private readonly UserPackage _selectedPackage;

        public ChangePackageCommand(AppUser user, UserPackage selectedPackage)
        {
            _user = user;
            _selectedPackage = selectedPackage;
        }
        public void Execute()
        {
            _user.PendingPackage = _selectedPackage;
            _user.PackageChangeEffectiveDate = DateTime.Today.AddDays(1);
        }
    }
}