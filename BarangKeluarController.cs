using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventarisWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace InventarisWeb.Controllers
{
    [Authorize]
    public class BarangKeluarController : Controller
    {
        private readonly InventarisContext _context;

        public BarangKeluarController(InventarisContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var inventarisContext = _context.BarangKeluars.Include(b => b.IdBarangNavigation);
            return View(await inventarisContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var barangKeluar = await _context.BarangKeluars
                .Include(b => b.IdBarangNavigation)
                .FirstOrDefaultAsync(m => m.IdKeluar == id);
            if (barangKeluar == null) return NotFound();
            return View(barangKeluar);
        }

        public IActionResult Create()
        {
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdKeluar,IdBarang,Jumlah,Tanggal")] BarangKeluar barangKeluar)
        {
            ModelState.Remove("IdBarangNavigation");
            if (ModelState.IsValid)
            {
                var barang = await _context.Barangs.FindAsync(barangKeluar.IdBarang);
                if (barang != null)
                {
                    if (barang.Stok < barangKeluar.Jumlah)
                    {
                        ModelState.AddModelError(string.Empty, $"Stok tidak mencukupi! Sisa stok saat ini: {barang.Stok}");
                        ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangKeluar.IdBarang);
                        return View(barangKeluar);
                    }
                    barang.Stok -= barangKeluar.Jumlah;
                    _context.Update(barang);
                }
                _context.Add(barangKeluar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangKeluar.IdBarang);
            return View(barangKeluar);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var barangKeluar = await _context.BarangKeluars.FindAsync(id);
            if (barangKeluar == null) return NotFound();
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangKeluar.IdBarang);
            return View(barangKeluar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdKeluar,IdBarang,Jumlah,Tanggal")] BarangKeluar barangKeluar)
        {
            if (id != barangKeluar.IdKeluar) return NotFound();
            ModelState.Remove("IdBarangNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    var dataLama = await _context.BarangKeluars.AsNoTracking().FirstOrDefaultAsync(m => m.IdKeluar == id);
                    if (dataLama != null)
                    {
                        var barang = await _context.Barangs.FindAsync(barangKeluar.IdBarang);
                        if (barang != null)
                        {
                            // Kira perbezaan: Jika asalnya keluar 2, ditukar kepada keluar 5, bermakna stok perlu ditolak 3 lagi
                            int selisih = barangKeluar.Jumlah - dataLama.Jumlah;
                            
                            // Pastikan baki stok mencukupi jika jumlahnya bertambah
                            if (barang.Stok < selisih)
                            {
                                ModelState.AddModelError(string.Empty, $"Gagal dikemaskini! Stok tidak mencukupi. Sisa stok: {barang.Stok}");
                                ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangKeluar.IdBarang);
                                return View(barangKeluar);
                            }

                            barang.Stok -= selisih;
                            _context.Update(barang);
                        }
                    }

                    _context.Update(barangKeluar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BarangKeluarExists(barangKeluar.IdKeluar)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangKeluar.IdBarang);
            return View(barangKeluar);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var barangKeluar = await _context.BarangKeluars
                .Include(b => b.IdBarangNavigation)
                .FirstOrDefaultAsync(m => m.IdKeluar == id);
            if (barangKeluar == null) return NotFound();
            return View(barangKeluar);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var barangKeluar = await _context.BarangKeluars.FindAsync(id);
            if (barangKeluar != null)
            {
                // Pulangkan kembali stok ke Master Barang sebelum rekod dipadam
                var barang = await _context.Barangs.FindAsync(barangKeluar.IdBarang);
                if (barang != null)
                {
                    barang.Stok += barangKeluar.Jumlah;
                    _context.Update(barang);
                }

                _context.BarangKeluars.Remove(barangKeluar);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BarangKeluarExists(int id)
        {
            return _context.BarangKeluars.Any(e => e.IdKeluar == id);
        }
    }
}