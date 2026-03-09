using Microsoft.AspNetCore.Authentication.Cookies; // KODE TAMBAHAN
using Microsoft.EntityFrameworkCore;
using InventarisWeb.Models; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Registrasi Database Context
builder.Services.AddDbContext<InventarisContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ============================================================
// KODE TAMBAHAN: Registrasi Sistem Login (Cookie Authentication)
// ============================================================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; // Kalau belum login, lempar ke halaman ini
        options.ExpireTimeSpan = TimeSpan.FromHours(2); // Sesi login berlaku 2 jam
    });
// ============================================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ============================================================
// KODE TAMBAHAN: Wajib dipanggil sebelum UseAuthorization
// ============================================================
app.UseAuthentication(); 
// ============================================================
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();