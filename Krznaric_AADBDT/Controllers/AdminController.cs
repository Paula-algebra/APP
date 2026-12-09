using Krznaric_AADBDT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Krznaric_AADBDT.Data;
using Microsoft.EntityFrameworkCore;

namespace Krznaric_AADBDT.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;


        public AdminController(UserManager<AppUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }


        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();

            var logs = _context.ActionLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.CreatedAt)
                .Take(20)
                .ToList();

            ViewBag.Logs = logs;
            ViewBag.PhotoCounts = _context.Photos.GroupBy(p => p.UserId).ToDictionary(g => g.Key, g => g.Count());


            return View(users);
        }


        public IActionResult EditUser(string id)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(AppUser updatedUser)
        {
            var user = await _userManager.FindByIdAsync(updatedUser.Id);

            if (user == null)
            {
                return NotFound();
            }

            user.Email = updatedUser.Email;
            user.UserName = updatedUser.UserName;
            user.Package = updatedUser.Package;

            await _userManager.UpdateAsync(user);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var actionLog = new ActionLog
            {
                UserId = adminId,
                CreatedAt = DateTime.Now,
                Operation = $"Admin edited user {user.Email}"
            };

            _context.ActionLogs.Add(actionLog);
            _context.SaveChanges();


            return RedirectToAction("Index");
        }

            [HttpPost]
            public async Task<IActionResult> DeleteUser(string id)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }

                var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (user.Id == adminId)
            {
                TempData["AdminMessage"] = "You cannot delete your own admin account.";
                return RedirectToAction("Index");
            }

            var userPhotos = _context.Photos.Where(p => p.UserId == user.Id).ToList();
            _context.Photos.RemoveRange(userPhotos);

            var userLogs = _context.ActionLogs.Where(l => l.UserId == user.Id).ToList();
            _context.ActionLogs.RemoveRange(userLogs);

            _context.SaveChanges();

            await _userManager.DeleteAsync(user);

                var actionLog = new ActionLog
                {
                    UserId = adminId,
                    CreatedAt = DateTime.Now,
                    Operation = $"Admin deleted user {user.Email}"
                };

                _context.ActionLogs.Add(actionLog);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }


    }
}
