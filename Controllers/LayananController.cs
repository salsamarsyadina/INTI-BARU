
using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = Peran.Admin)]
public class LayananController : Controller
{
    private readonly AppDbContext _context;

    public LayananController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/layanan")]
    public async Task<IActionResult> Index()
    {
        var list = await _context.Layanan
            .Include(l => l.JenisPerangkatList)
            .OrderBy(l => l.KodeAwalan)
            .ToListAsync();

        return View(list);
    }

    [HttpPost("/layanan/simpan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Simpan(
        int? id,
        string kodeAwalan,
        string namaLayanan,
        string? keterangan)
    {
        kodeAwalan = kodeAwalan?.Trim().ToUpperInvariant() ?? "";
        namaLayanan = namaLayanan?.Trim() ?? "";
        keterangan = keterangan?.Trim();

        if (string.IsNullOrWhiteSpace(kodeAwalan) ||
            string.IsNullOrWhiteSpace(namaLayanan))
        {
            TempData["Error"] = "Kode awalan dan nama layanan wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        if (kodeAwalan.Length < 2 || kodeAwalan.Length > 4)
        {
            TempData["Error"] = "Kode awalan harus terdiri dari 2 hingga 4 huruf.";
            return RedirectToAction(nameof(Index));
        }

        // Cek duplikasi kode awalan dan nama layanan
        var isDuplicateKode = await _context.Layanan
            .AnyAsync(l => l.KodeAwalan == kodeAwalan &&
                           (!id.HasValue || l.Id != id.Value));

        if (isDuplicateKode)
        {
            TempData["Error"] = $"Kode awalan '{kodeAwalan}' sudah digunakan oleh layanan lain.";
            return RedirectToAction(nameof(Index));
        }

        var isDuplicateNama = await _context.Layanan
            .AnyAsync(l => l.NamaLayanan == namaLayanan &&
                           (!id.HasValue || l.Id != id.Value));

        if (isDuplicateNama)
        {
            TempData["Error"] = $"Nama layanan '{namaLayanan}' sudah terdaftar.";
            return RedirectToAction(nameof(Index));
        }

        if (!id.HasValue || id.Value == 0)
        {
            var newLayanan = new Layanan
            {
                KodeAwalan = kodeAwalan,
                NamaLayanan = namaLayanan,
                Keterangan = keterangan,
                CreatedAt = DateTime.UtcNow
            };

            _context.Layanan.Add(newLayanan);
            TempData["Success"] = $"Layanan '{namaLayanan}' berhasil ditambahkan.";
        }
        else
        {
            var item = await _context.Layanan.FindAsync(id.Value);

            if (item == null)
            {
                TempData["Error"] = "Data layanan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            item.KodeAwalan = kodeAwalan;
            item.NamaLayanan = namaLayanan;
            item.Keterangan = keterangan;

            TempData["Success"] = $"Layanan '{namaLayanan}' berhasil diperbarui.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/layanan/hapus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hapus(int id)
    {
        var layanan = await _context.Layanan
            .Include(l => l.JenisPerangkatList)
            .Include(l => l.SumberPerolehanList)
            .Include(l => l.PenggunaList)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (layanan == null)
        {
            TempData["Error"] = "Data layanan tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (layanan.JenisPerangkatList.Any() ||
            layanan.SumberPerolehanList.Any() ||
            layanan.PenggunaList.Any())
        {
            TempData["Error"] = $"Layanan '{layanan.NamaLayanan}' tidak dapat dihapus karena masih digunakan oleh Jenis Perangkat, Sumber Perolehan, atau Pengguna.";
            return RedirectToAction(nameof(Index));
        }

        _context.Layanan.Remove(layanan);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Layanan '{layanan.NamaLayanan}' berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
