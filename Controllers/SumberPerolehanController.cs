using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = Peran.Admin)]
public class SumberPerolehanController : Controller
{
    private readonly AppDbContext _context;

    public SumberPerolehanController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/sumber-perolehan")]
    public async Task<IActionResult> Index()
    {
        var list = await _context.SumberPerolehan
            .Include(s => s.Layanan)
            .Include(s => s.PeralatanList)
            .OrderByDescending(s => s.Id)
            .ToListAsync();

        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();
        return View(list);
    }

    [HttpPost("/sumber-perolehan/simpan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Simpan(
        int? id,
        string jenisSumber,
        string namaSumber,
        string? nomorDokumen,
        string infoAsal,
        string? vendor,
        int layananId,
        DateOnly? tanggalMulai,
        DateOnly? tanggalBerakhir)
    {
        jenisSumber = jenisSumber?.Trim() ?? "";
        namaSumber = namaSumber?.Trim() ?? "";
        nomorDokumen = nomorDokumen?.Trim();
        infoAsal = infoAsal?.Trim() ?? "";
        vendor = vendor?.Trim();

        if (string.IsNullOrWhiteSpace(namaSumber) || string.IsNullOrWhiteSpace(infoAsal) || layananId <= 0)
        {
            TempData["Error"] = "Nama sumber, info asal, dan layanan wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        if (jenisSumber == JenisSumber.Kontrak)
        {
            if (!tanggalMulai.HasValue || !tanggalBerakhir.HasValue)
            {
                TempData["Error"] = "Untuk sumber berjenis Kontrak, tanggal mulai dan tanggal berakhir wajib diisi.";
                return RedirectToAction(nameof(Index));
            }

            if (tanggalBerakhir.Value < tanggalMulai.Value)
            {
                TempData["Error"] = "Tanggal berakhir kontrak tidak boleh sebelum tanggal mulai.";
                return RedirectToAction(nameof(Index));
            }
        }
        else
        {
            // Untuk Pembelian Aset, tanggal kontrak dikosongkan
            tanggalMulai = null;
            tanggalBerakhir = null;
            jenisSumber = JenisSumber.PembelianAset;
            // Pembelian Aset tidak memiliki vendor (hanya berlaku untuk Kontrak)
            vendor = null;
        }

        if (!id.HasValue || id.Value == 0)
        {
            var newItem = new SumberPerolehan
            {
                JenisSumber = jenisSumber,
                NamaSumber = namaSumber,
                NomorDokumen = nomorDokumen,
                InfoAsal = infoAsal,
                Vendor = vendor,
                LayananId = layananId,
                TanggalMulai = tanggalMulai,
                TanggalBerakhir = tanggalBerakhir,
                CreatedAt = DateTime.UtcNow
            };
            _context.SumberPerolehan.Add(newItem);
            TempData["Success"] = $"Sumber perolehan '{namaSumber}' berhasil ditambahkan.";
        }
        else
        {
            var item = await _context.SumberPerolehan.FindAsync(id.Value);
            if (item == null)
            {
                TempData["Error"] = "Data tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            item.JenisSumber = jenisSumber;
            item.NamaSumber = namaSumber;
            item.NomorDokumen = nomorDokumen;
            item.InfoAsal = infoAsal;
            item.Vendor = vendor;
            item.LayananId = layananId;
            item.TanggalMulai = tanggalMulai;
            item.TanggalBerakhir = tanggalBerakhir;
            TempData["Success"] = $"Sumber perolehan '{namaSumber}' berhasil diperbarui.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/sumber-perolehan/hapus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hapus(int id)
    {
        var item = await _context.SumberPerolehan
            .Include(s => s.PeralatanList)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (item == null)
        {
            TempData["Error"] = "Data tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (item.PeralatanList.Any())
        {
            TempData["Error"] = $"Sumber '{item.NamaSumber}' tidak dapat dihapus karena sudah terhubung dengan data peralatan aset.";
            return RedirectToAction(nameof(Index));
        }

        _context.SumberPerolehan.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Sumber perolehan '{item.NamaSumber}' berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}

