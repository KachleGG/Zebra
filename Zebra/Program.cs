using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // `dotnet run -- create-admin <username> <email> <password>` adds an admin (or resets its password) and exits.
            if (args.Length > 0 && args[0] == "create-admin")
            {
                CreateAdmin(args);
                return;
            }

            // Add services to the container.
            builder.Services.AddDbContext<MyContext>();
            // The cart and checkout steps live in the session (guest checkout, no accounts).
            builder.Services.AddDistributedMemoryCache();
            // Administration login: encrypted, HttpOnly auth cookie checked against the admins table.
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(o =>
                {
                    o.LoginPath = "/Admin/Account/Login";
                    o.LogoutPath = "/Admin/Account/Logout";
                    o.AccessDeniedPath = "/Admin/Account/Login";
                    o.Cookie.Name = "zebra.admin";
                    o.Cookie.HttpOnly = true;
                    o.Cookie.SameSite = SameSiteMode.Strict;
                    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
                    o.ExpireTimeSpan = TimeSpan.FromHours(8);
                    o.SlidingExpiration = true;
                    // Sign the admin out as soon as the account is deleted or its password changes.
                    o.Events.OnValidatePrincipal = async ctx =>
                    {
                        var id = int.TryParse(ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var v) ? v : 0;
                        var db = ctx.HttpContext.RequestServices.GetRequiredService<MyContext>();
                        var hash = await db.Admins.Where(a => a.Id == id).Select(a => a.PasswordHash).FirstOrDefaultAsync();
                        if (hash == null || ctx.Principal?.FindFirstValue(Zebra.Areas.Admin.Controllers.AccountController.StampClaim) != Zebra.Areas.Admin.Controllers.AccountController.Stamp(hash))
                        {
                            ctx.RejectPrincipal();
                            await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        }
                    };
                });
            builder.Services.AddAuthorization();
            builder.Services.AddScoped<IPasswordHasher<Admin>, PasswordHasher<Admin>>();
            // Slow down password guessing: 5 login attempts per minute per IP address.
            builder.Services.AddRateLimiter(o =>
            {
                o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                o.OnRejected = (ctx, token) => new ValueTask(ctx.HttpContext.Response.WriteAsync("Too many login attempts. Wait a minute and try again.", token));
                o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
                    ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
            });
            builder.Services.AddSession(o => { o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; o.IdleTimeout = TimeSpan.FromHours(2); });

            // Every POST form must carry the antiforgery token (the <form> tag helper adds it).
            builder.Services.AddControllersWithViews(options =>
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            // Number inputs send "29.50"; a fixed culture makes it bind as a decimal on any OS locale.
            app.UseRequestLocalization("en-US");
            app.UseRouting();
            app.UseSession();

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            // Administration: /Admin/{controller}/{action}/{id?}
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
                .RequireAuthorization() // every admin page needs a signed-in admin; only the login page opts out
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }

        private static void CreateAdmin(string[] args)
        {
            if (args.Length != 4 || args[3].Length < 8)
            {
                Console.Error.WriteLine("usage: dotnet run -- create-admin <username> <email> <password (min. 8 chars)>");
                Environment.ExitCode = 1;
                return;
            }
            using var db = new MyContext();
            var admin = db.Admins.FirstOrDefault(a => a.Username == args[1]) ?? db.Admins.Add(new Admin { Username = args[1] }).Entity;
            admin.Email = args[2];
            admin.PasswordHash = new PasswordHasher<Admin>().HashPassword(admin, args[3]);
            db.SaveChanges();
            Console.WriteLine($"Admin '{admin.Username}' saved.");
        }
    }
}
