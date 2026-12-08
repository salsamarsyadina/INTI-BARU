using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = Peran.Admin)]
public class TempatPenyimpananController : Controller
{
    private readonly AppDbContext _context;

    public TempatPenyimpananController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/tempat-penyimpanan")]
    public async Task<IActionResult> Index()
    {
        var list = await _context.TempatPenyimpanan
            .Include(t => t.BatchMasukList)
            .OrderBy(t => t.NamaTempat)
            .ToListAsync();

        return View(list);
    }

    [HttpPost("/tempat-penyimpanan/simpan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Simpan(int? id, string namaTempat, string? keterangan)
    {
        namaTempat = namaTempat?.Trim() ?? "";
        keterangan = keterangan?.Trim();

        if (string.IsNullOrWhiteSpace(namaTempat))
        {
            TempData["Error"] = "Nama tempat penyimpanan wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        var isDuplicate = await _context.TempatPenyimpanan
            .AnyAsync(t => t.NamaTempat == namaTempat && (!id.HasValue || t.Id != id.Value));

        if (isDuplicate)
        {
            TempData["Error"] = $"Tempat penyimpanan '{namaTempat}' sudah terdaftar.";
            return RedirectToAction(nameof(Index));
        }

        if (!id.HasValue || id.Value == 0)
        {
            var newItem = new TempatPenyimpanan
            {
                NamaTempat = namaTempat,
                Keterangan = keterangan,
                CreatedAt = DateTime.UtcNow
            };
            _context.TempatPenyimpanan.Add(newItem);
            TempData["Success"] = $"Tempat penyimpanan '{namaTempat}' berhasil ditambahkan.";
        }
        else
        {
            var item = await _context.TempatPenyimpanan.FindAsync(id.Value);
            if (item == null)
            {
                TempData["Error"] = "Data tempat penyimpanan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            item.NamaTempat = namaTempat;
            item.Keterangan = keterangan;
            TempData["Success"] = $"Tempat penyimpanan '{namaTempat}' berhasil diperbarui.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/tempat-penyimpanan/hapus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hapus(int id)
    {
        var item = await _context.TempatPenyimpanan
            .Include(t => t.BatchMasukList)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (item == null)
        {
            TempData["Error"] = "Data tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (item.BatchMasukList.Any())
        {
            TempData["Error"] = $"Tempat penyimpanan '{item.NamaTempat}' tidak dapat dihapus karena masih menampung {item.BatchMasukList.Count} batch aset.";
            return RedirectToAction(nameof(Index));
        }

        _context.TempatPenyimpanan.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Tempat penyimpanan '{item.NamaTempat}' berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}

