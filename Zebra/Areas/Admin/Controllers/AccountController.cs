using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        public const string StampClaim = "pwd_stamp";

        // Short fingerprint of the stored hash: changes whenever the password does, reveals nothing about it.
        public static string Stamp(string passwordHash) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)))[..16];

        private readonly MyContext _context;
        private readonly IPasswordHasher<Models.Admin> _hasher;

        public AccountController(MyContext context, IPasswordHasher<Models.Admin> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(string login, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Login"] = login;
            login = (login ?? "").Trim();

            var admin = _context.Admins.FirstOrDefault(a => a.Username == login || a.Email == login);
            // Hash even for an unknown user, so the response time doesn't reveal which usernames exist.
            var result = _hasher.VerifyHashedPassword(admin ?? new Models.Admin(), admin?.PasswordHash ?? DummyHash, password ?? "");
            if (admin == null || result == PasswordVerificationResult.Failed)
            {
                ViewData["Error"] = "Wrong username or password.";
                return View();
            }
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                admin.PasswordHash = _hasher.HashPassword(admin, password!);
                _context.SaveChanges();
            }

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Name, admin.Username),
                new Claim(StampClaim, Stamp(admin.PasswordHash)),
            }, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // Only ever redirect inside this site (no open redirect via returnUrl).
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        private static readonly string DummyHash = new PasswordHasher<Models.Admin>().HashPassword(new Models.Admin(), Guid.NewGuid().ToString());
    }
}
