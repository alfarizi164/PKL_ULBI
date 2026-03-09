using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using InventarisWeb.Models;

namespace InventarisWeb.Controllers
{
    public class LoginController : Controller
    {
        private readonly InventarisContext _context;

        public LoginController(InventarisContext context)
        {
            _context = context;
        }

        // Halaman Form Login (GET)
        [HttpGet]
        public IActionResult Index()
        {
            // Kalau user sudah login sebelumnya, langsung lempar ke halaman Home
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // Proses Login Saat Tombol Ditekan (POST)
        [HttpPost]
        public async Task<IActionResult> Index(string username, string password)
        {
            // Cek apakah username dan password cocok dengan data di database tabel Users
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Jika berhasil, buat "KTP" / identitas sementara (Cookie) untuk user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Simpan KTP tersebut ke dalam browser
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Arahkan ke halaman utama
                return RedirectToAction("Index", "Home");
            }

            // Jika gagal (username/password salah), kirim pesan error ke tampilan
            ViewBag.Error = "Username atau Password salah!";
            return View();
        }

        // Proses Logout
        public async Task<IActionResult> Logout()
        {
            // Hapus KTP/Cookie dari browser
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Kembalikan ke halaman login
            return RedirectToAction("Index", "Login");
        }
    }
}