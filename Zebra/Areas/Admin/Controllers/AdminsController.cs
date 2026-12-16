using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Administrator accounts (the admins table). Passwords are only ever stored hashed.
    [Area("Admin")]
    public class AdminsController : Controller
    {
        private const int MinPasswordLength = 8;
        private readonly MyContext _context;
        private readonly IPasswordHasher<Models.Admin> _hasher;

        public AdminsController(MyContext context, IPasswordHasher<Models.Admin> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        private int CurrentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index()
        {
            ViewData["Title"] = "Administrators";
            ViewBag.CurrentId = CurrentId;
            return View(_context.Admins.OrderBy(a => a.Username).ToList());
        }

        [HttpPost]
        public IActionResult Create(string username, string email, string password)
        {
            username = (username ?? "").Trim();
            email = (email ?? "").Trim();
            if (username.Length == 0 || username.Length > 100 || !email.Contains('@') || email.Length > 255)
                TempData["Error"] = "Enter a username (max. 100 characters) and a valid email.";
            else if ((password ?? "").Length < MinPasswordLength)
                TempData["Error"] = $"The password must have at least {MinPasswordLength} characters.";
            else if (_context.Admins.Any(a => a.Username == username || a.Email == email))
                TempData["Error"] = "An administrator with that username or email already exists.";
            else
            {
                var admin = new Models.Admin { Username = username, Email = email };
                admin.PasswordHash = _hasher.HashPassword(admin, password!);
                _context.Admins.Add(admin);
                _context.SaveChanges();
                TempData["Message"] = $"Administrator {username} added.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult ChangePassword(int id, string password)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();
            if ((password ?? "").Length < MinPasswordLength)
            {
                TempData["Error"] = $"The password must have at least {MinPasswordLength} characters.";
                return RedirectToAction(nameof(Index));
            }
            admin.PasswordHash = _hasher.HashPassword(admin, password!);
            _context.SaveChanges();
            // Changing a password signs out that admin's existing sessions, including your own.
            TempData["Message"] = $"Password of {admin.Username} changed.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();
            if (id == CurrentId)
                TempData["Error"] = "You can't delete your own account.";
            else
            {
                _context.Admins.Remove(admin);
                _context.SaveChanges();
                TempData["Message"] = $"Administrator {admin.Username} deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
