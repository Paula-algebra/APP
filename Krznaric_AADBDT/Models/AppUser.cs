using Microsoft.AspNetCore.Identity;

namespace Krznaric_AADBDT.Models
{
    public class AppUser : IdentityUser
    {
        public UserPackage Package { get; set; } = UserPackage.Free;
        public UserPackage? PendingPackage { get; set; }
        public DateTime? PackageChangeEffectiveDate { get; set; }


    }
}