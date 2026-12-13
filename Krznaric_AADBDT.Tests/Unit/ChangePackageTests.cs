using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Patterns.Command;

namespace Krznaric_AADBDT.Tests.Unit
{
    public class ChangePackageCommandTests
    {
        [Fact]
        public void Execute_SchedulesPackageForTomorrow()
        {
            var user = new AppUser { Package = UserPackage.Free };
            var command = new ChangePackageCommand(user, UserPackage.Gold);

            command.Execute();

            Assert.Equal(UserPackage.Free, user.Package);
            Assert.Equal(UserPackage.Gold, user.PendingPackage);
            Assert.Equal(DateTime.Today.AddDays(1), user.PackageChangeEffectiveDate);
        }
    }
}