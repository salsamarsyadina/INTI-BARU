using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Inti.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = Peran.Admin)]
public class JenisPerangkatController : Controller
{
    private readonly AppDbContext _context;

    public JenisPerangkatController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/jenis-perangkat")]
    public async Task<IActionResult> Index()
    {
        var rawList = await _context.JenisPerangkat
            .Include(j => j.Layanan)
            .Include(j => j.PeralatanList)
                .ThenInclude(p => p.BatchMasukList)
            .OrderBy(j => j.KodePerangkat)
            .ToListAsync();

        var dtoList = rawList.Select(j => new JenisPerangkatItemDto
        {
            Id = j.Id,
            KodePerangkat = j.KodePerangkat,
            KodeInventarisPerusahaan = j.KodeInventarisPerusahaan,
            NamaPerangkat = j.NamaPerangkat,
            Merek = j.Merek,
            Satuan = j.Satuan,
            Spesifikasi = j.Spesifikasi,
            LayananId = j.LayananId,
            NamaLayanan = j.Layanan.NamaLayanan,
            KodeAwalanLayanan = j.Layanan.KodeAwalan,
            TotalStok = j.PeralatanList.SelectMany(p => p.BatchMasukList).Sum(b => b.SisaStok)
        }).ToList();

        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();
        return View(dtoList);
    }

    [HttpGet("/api/jenis-perangkat/next-kode")]
    public async Task<IActionResult> GetNextKode(int layananId)
    {
        var layanan = await _context.Layanan.FindAsync(layananId);
        if (layanan == null) return BadRequest("Layanan tidak ditemukan");

        var prefix = $"{layanan.KodeAwalan}-";
        var existingCodes = await _context.JenisPerangkat
            .Where(j => j.LayananId == layananId && j.KodePerangkat.StartsWith(prefix))
            .Select(j => j.KodePerangkat)
            .ToListAsync();

        int maxNum = 0;
        foreach (var c in existingCodes)
        {
            var part = c.Substring(prefix.Length);
            if (int.TryParse(part, out int num) && num > maxNum)
            {
                maxNum = num;
            }
        }

        var nextCode = $"{prefix}{(maxNum + 1):D3}";
        return Json(new { kode = nextCode });
    }

    [HttpPost("/jenis-perangkat/simpan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Simpan(
        int? id,
        int layananId,
        string kodePerangkat,
        string? kodeInventarisPerusahaan,
        string namaPerangkat,
        string? merek,
        string satuan,
        string? spesifikasi)
    {
        namaPerangkat = namaPerangkat?.Trim() ?? "";
        satuan = string.IsNullOrWhiteSpace(satuan) ? SatuanBarang.Unit : satuan.Trim();
        merek = merek?.Trim();
        kodeInventarisPerusahaan = kodeInventarisPerusahaan?.Trim();
        spesifikasi = spesifikasi?.Trim();

        var isTambah = !id.HasValue || id.Value == 0;

        if (string.IsNullOrWhiteSpace(namaPerangkat))
        {
            TempData["Error"] = "Nama Perangkat wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        // Layanan hanya dibutuhkan saat tambah baru. Saat edit, layanan tidak diubah
        // (dropdown dikunci di form sehingga tidak ikut terkirim).
        Layanan? layanan = null;
        if (isTambah)
        {
            if (layananId <= 0)
            {
                TempData["Error"] = "Bidang Layanan wajib dipilih.";
                return RedirectToAction(nameof(Index));
            }

            layanan = await _context.Layanan.FindAsync(layananId);
            if (layanan == null)
            {
                TempData["Error"] = "Layanan tidak valid.";
                return RedirectToAction(nameof(Index));
            }
        }

        if (isTambah)
        {
            // Buat kode otomatis di server
            var prefix = $"{layanan!.KodeAwalan}-";
            var existingCodes = await _context.JenisPerangkat
                .Where(j => j.LayananId == layananId && j.KodePerangkat.StartsWith(prefix))
                .Select(j => j.KodePerangkat)
                .ToListAsync();

            int maxNum = 0;
            foreach (var c in existingCodes)
            {
                var part = c.Substring(prefix.Length);
                if (int.TryParse(part, out int num) && num > maxNum)
                {
                    maxNum = num;
                }
            }

            var generatedKode = $"{prefix}{(maxNum + 1):D3}";

            var newItem = new JenisPerangkat
            {
                KodePerangkat = generatedKode,
                KodeInventarisPerusahaan = kodeInventarisPerusahaan,
                NamaPerangkat = namaPerangkat,
                Merek = merek,
                Satuan = satuan,
                Spesifikasi = spesifikasi,
                LayananId = layananId,
                CreatedAt = DateTime.UtcNow
            };
            _context.JenisPerangkat.Add(newItem);
            TempData["Success"] = $"Jenis perangkat '{namaPerangkat}' ({generatedKode}) berhasil ditambahkan.";
        }
        else
        {
            var item = await _context.JenisPerangkat.FindAsync(id!.Value);
            if (item == null)
            {
                TempData["Error"] = "Data tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            item.NamaPerangkat = namaPerangkat;
            item.Merek = merek;
            item.Satuan = satuan;
            item.KodeInventarisPerusahaan = kodeInventarisPerusahaan;
            item.Spesifikasi = spesifikasi;

            TempData["Success"] = $"Jenis perangkat '{namaPerangkat}' ({item.KodePerangkat}) berhasil diperbarui.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/jenis-perangkat/hapus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hapus(int id)
    {
        var item = await _context.JenisPerangkat
            .Include(j => j.PeralatanList)
            .Include(j => j.PengajuanDetailList)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (item == null)
        {
            TempData["Error"] = "Data tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (item.PeralatanList.Any() || item.PengajuanDetailList.Any())
        {
            TempData["Error"] = $"Perangkat '{item.NamaPerangkat}' ({item.KodePerangkat}) tidak dapat dihapus karena sudah memiliki peralatan atau riwayat pengajuan.";
            return RedirectToAction(nameof(Index));
        }

        _context.JenisPerangkat.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Jenis perangkat '{item.NamaPerangkat}' berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}

