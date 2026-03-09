using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventarisWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace InventarisWeb
{
    [Authorize]
    public class BarangController : Controller
    {
        private readonly InventarisContext _context;

        public BarangController(InventarisContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET: Barang (DIMODIFIKASI UNTUK FITUR SEARCH)
        // ==========================================
        public async Task<IActionResult> Index(string searchString)
        {
            // Menyimpan kata kunci pencarian agar tetap tampil di kotak search
            ViewData["CurrentFilter"] = searchString;

            // Ambil semua data barang
            var barangs = from b in _context.Barangs
                          select b;

            // Jika kotak pencarian diisi, saring datanya berdasarkan Nama atau Kategori
            if (!String.IsNullOrEmpty(searchString))
            {
                barangs = barangs.Where(b => b.NamaBarang.Contains(searchString) 
                                          || b.Kategori.Contains(searchString));
            }

            return View(await barangs.ToListAsync());
        }

        // GET: Barang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barang = await _context.Barangs
                .FirstOrDefaultAsync(m => m.IdBarang == id);
            if (barang == null)
            {
                return NotFound();
            }

            return View(barang);
        }

        // GET: Barang/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Barang/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdBarang,NamaBarang,Kategori,Stok,TanggalInput")] Barang barang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(barang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(barang);
        }

        // GET: Barang/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barang = await _context.Barangs.FindAsync(id);
            if (barang == null)
            {
                return NotFound();
            }
            return View(barang);
        }

        // POST: Barang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdBarang,NamaBarang,Kategori,Stok,TanggalInput")] Barang barang)
        {
            if (id != barang.IdBarang)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(barang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BarangExists(barang.IdBarang))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(barang);
        }

        // GET: Barang/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barang = await _context.Barangs
                .FirstOrDefaultAsync(m => m.IdBarang == id);
            if (barang == null)
            {
                return NotFound();
            }

            return View(barang);
        }

        // POST: Barang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var barang = await _context.Barangs.FindAsync(id);
            if (barang != null)
            {
                _context.Barangs.Remove(barang);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BarangExists(int id)
        {
            return _context.Barangs.Any(e => e.IdBarang == id);
        }
    }
}