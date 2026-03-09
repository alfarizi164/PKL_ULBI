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
    public class BarangMasukController : Controller
    {
        private readonly InventarisContext _context;

        public BarangMasukController(InventarisContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var inventarisContext = _context.BarangMasuks.Include(b => b.IdBarangNavigation);
            return View(await inventarisContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var barangMasuk = await _context.BarangMasuks
                .Include(b => b.IdBarangNavigation)
                .FirstOrDefaultAsync(m => m.IdMasuk == id);
            if (barangMasuk == null) return NotFound();
            return View(barangMasuk);
        }

        public IActionResult Create()
        {
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMasuk,IdBarang,Jumlah,Tanggal")] BarangMasuk barangMasuk)
        {
            ModelState.Remove("IdBarangNavigation");
            if (ModelState.IsValid)
            {
                _context.Add(barangMasuk);
                var barang = await _context.Barangs.FindAsync(barangMasuk.IdBarang);
                if (barang != null)
                {
                    barang.Stok += barangMasuk.Jumlah; 
                    _context.Update(barang);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangMasuk.IdBarang);
            return View(barangMasuk);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var barangMasuk = await _context.BarangMasuks.FindAsync(id);
            if (barangMasuk == null) return NotFound();
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangMasuk.IdBarang);
            return View(barangMasuk);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMasuk,IdBarang,Jumlah,Tanggal")] BarangMasuk barangMasuk)
        {
            if (id != barangMasuk.IdMasuk) return NotFound();
            ModelState.Remove("IdBarangNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    // Ambil data lama sebelum diubah untuk mengira perbezaan (selisih)
                    var dataLama = await _context.BarangMasuks.AsNoTracking().FirstOrDefaultAsync(m => m.IdMasuk == id);
                    if (dataLama != null)
                    {
                        var barang = await _context.Barangs.FindAsync(barangMasuk.IdBarang);
                        if (barang != null)
                        {
                            // Kira perbezaan: Jika asalnya 5, ditukar jadi 8, maka tambah lagi 3 ke Master
                            int selisih = barangMasuk.Jumlah - dataLama.Jumlah;
                            barang.Stok += selisih;
                            _context.Update(barang);
                        }
                    }

                    _context.Update(barangMasuk);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BarangMasukExists(barangMasuk.IdMasuk)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdBarang"] = new SelectList(_context.Barangs, "IdBarang", "NamaBarang", barangMasuk.IdBarang);
            return View(barangMasuk);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var barangMasuk = await _context.BarangMasuks
                .Include(b => b.IdBarangNavigation)
                .FirstOrDefaultAsync(m => m.IdMasuk == id);
            if (barangMasuk == null) return NotFound();
            return View(barangMasuk);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var barangMasuk = await _context.BarangMasuks.FindAsync(id);
            if (barangMasuk != null)
            {
                // Tarik balik (tolak) stok dari Master Barang sebelum rekod dipadam
                var barang = await _context.Barangs.FindAsync(barangMasuk.IdBarang);
                if (barang != null)
                {
                    barang.Stok -= barangMasuk.Jumlah;
                    _context.Update(barang);
                }

                _context.BarangMasuks.Remove(barangMasuk);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BarangMasukExists(int id)
        {
            return _context.BarangMasuks.Any(e => e.IdMasuk == id);
        }
    }
}