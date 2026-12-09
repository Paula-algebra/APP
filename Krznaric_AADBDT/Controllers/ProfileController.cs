using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Krznaric_AADBDT.Models;
using Krznaric_AADBDT.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System;
using Krznaric_AADBDT.Patterns.Factory_Method;
using Krznaric_AADBDT.Patterns.Strategy;

using Krznaric_AADBDT.Patterns.Command;


namespace Krznaric_AADBDT.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IPackageLimitFactory _packageLimitFactory;

        public ProfileController(UserManager<AppUser> userManager, AppDbContext context, IPackageLimitFactory packageLimitFactory)
        {
            _userManager = userManager;
            _context = context;
            _packageLimitFactory = packageLimitFactory;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var applyPackageCommand = new ApplyPackageCommand(user);
            applyPackageCommand.Execute();
            await _userManager.UpdateAsync(user);

            var photoCount = _context.Photos.Count(p => p.UserId == user.Id);
            ViewBag.PhotoCount = photoCount;
            ViewBag.PhotoLimit = _packageLimitFactory.Create(user.Package).PhotoLimit;
            ViewBag.Packages = new List<IPackageLimit>
            {
                _packageLimitFactory.Create(UserPackage.Free),
                _packageLimitFactory.Create(UserPackage.Gold),
                _packageLimitFactory.Create(UserPackage.Pro)
            };
            return View(user);

        }
        [HttpPost]
        public async Task<IActionResult> ChangePackage(UserPackage selectedPackage)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (selectedPackage == user.Package)
            {
                return RedirectToAction("Index");
            }

            if (user.PendingPackage != null &&
                user.PackageChangeEffectiveDate != null &&
                user.PackageChangeEffectiveDate.Value.Date > DateTime.Today)
            {
                if (user.PendingPackage == selectedPackage)
                {
                    TempData["PackageMessage"] = $"You have already scheduled {selectedPackage} for tomorrow.";
                }
                else
                {
                    TempData["PackageMessage"] = $"You have already requested a package change today. Scheduled package: {user.PendingPackage}.";
                }

                return RedirectToAction("Index");
            }

            var command = new ChangePackageCommand(user, selectedPackage);
            command.Execute();

            await _userManager.UpdateAsync(user);

            var actionLog = new ActionLog
            {
                UserId = user.Id,
                CreatedAt = DateTime.Now,
                Operation = $"Scheduled package change to {selectedPackage}"
            };

            _context.ActionLogs.Add(actionLog);
            _context.SaveChanges();


            TempData["PackageMessage"] = $"Package change to {selectedPackage} scheduled for tomorrow.";
            return RedirectToAction("Index");
        }




    }
}
