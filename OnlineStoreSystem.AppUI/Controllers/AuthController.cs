using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using System.Security.Cryptography;
using System.Text;

namespace OnlineStoreSystem.AppUI.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AuthController> _logger;
        private readonly Services.IExceptionDumpService _dumper;

        public AuthController(AppDbContext db, ILogger<AuthController> logger, Services.IExceptionDumpService dumper)
        {
            _db = db;
            _logger = logger;
            _dumper = dumper;
        }

        // GET: /Auth/Login
        public async Task<IActionResult> Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Orders");

            // If there are no users in the database, redirect to Register so the first user can be created.
            try
            {
                var hasUsers = await _db.Users.AnyAsync();
                if (!hasUsers)
                    return RedirectToAction("Register");
            }
            catch (Exception)
            {
                // Database not available or other error - show friendly message on login page
                ViewBag.Error = "Verilənlər bazasına qoşulmaq mümkün olmadı. LocalDB-ni işə salın və ya bağlantı sətirini yoxlayın.";
            }

            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email və şifrə daxil edin.";
                return View();
            }

            var hash = HashPassword(password);
            try
            {
                // If no users exist, redirect to Register so a user can be created
                var hasUsers = await _db.Users.AnyAsync();
                if (!hasUsers)
                    return RedirectToAction("Register");

                var user = await _db.Users
                    .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == hash);

                if (user == null)
                {
                    ViewBag.Error = "Email və ya şifrə səhvdir.";
                    return View();
                }

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index", "Orders");
            }
            catch (Exception)
            {
                ViewBag.Error = "Verilənlər bazasına qoşulmaq mümkün olmadı. LocalDB-ni işə salın və ya bağlantı sətirini yoxlayın.";
                return View();
            }
        }

        // GET: /Auth/Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Orders");
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string name, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Bütün xanaları doldurun.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Şifrələr uyğun gəlmir.";
                return View();
            }

            var exists = await _db.Users.AnyAsync(u => u.Email == email);
            if (exists)
            {
                ViewBag.Error = "Bu email artıq qeydiyyatdan keçib.";
                return View();
            }

            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = HashPassword(password)
            };

            _db.Users.Add(user);
            try
            {
                await _db.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index", "Orders");
            }
            catch (DbUpdateException dex)
            {
                _logger.LogError(dex, "Failed to save new user with email {Email}", email);
                try
                {
                    var path = await _dumper.SaveAsync(dex, "AuthController.Register_DbUpdateException");
                    ViewBag.Error = $"İstifadəçi qeydiyyatı zamanı xəta baş verdi. Detallar saxlanıldı: {path}";
                }
                catch (Exception)
                {
                    ViewBag.Error = "İstifadəçi qeydiyyatı zamanı xəta baş verdi. Zəhmət olmasa əlaqə məlumatlarını və verilənlər bazasını yoxlayın.";
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while registering user {Email}", email);
                try
                {
                    var path = await _dumper.SaveAsync(ex, "AuthController.Register_Exception");
                    ViewBag.Error = $"Sistem səhvi baş verdi. Detallar saxlanıldı: {path}";
                }
                catch (Exception)
                {
                    ViewBag.Error = "Sistem səhvi baş verdi. Zəhmət olmasa sonra yenidən cəhd edin.";
                }

                return View();
            }
        }

        // POST: /Auth/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}