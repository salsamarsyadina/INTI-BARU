using System.Security.Claims;
using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Inti.Models.ViewModels;
using Inti.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = $"{Peran.Admin},{Peran.Pengawas}")]
public class PeralatanController : Controller
{
    private readonly AppDbContext _context;
    private readonly IFileStorageService _fileStorage;
    private readonly IQrService _qrService;

    public PeralatanController(AppDbContext context, IFileStorageService fileStorage, IQrService qrService)
    {
        _context = context;
        _fileStorage = fileStorage;
        _qrService = qrService;
    }

    [HttpGet("/peralatan")]
    public async Task<IActionResult> Index(string? search, int? layananId, string? jenisSumber)
    {
        var query = _context.Peralatan
            .Include(p => p.JenisPerangkat)
                .ThenInclude(j => j.Layanan)
            .Include(p => p.SumberPerolehan)
            .Include(p => p.BatchMasukList)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p =>
                p.JenisPerangkat.NamaPerangkat.ToLower().Contains(s) ||
                p.JenisPerangkat.KodePerangkat.ToLower().Contains(s) ||
                p.SumberPerolehan.NamaSumber.ToLower().Contains(s));
        }

        if (layananId.HasValue && layananId.Value > 0)
        {
            query = query.Where(p => p.JenisPerangkat.LayananId == layananId.Value);
        }

        if (!string.IsNullOrWhiteSpace(jenisSumber))
        {
            query = query.Where(p => p.SumberPerolehan.JenisSumber == jenisSumber);
        }

        var list = await query
            .OrderBy(p => p.JenisPerangkat.KodePerangkat)
            .Select(p => new PeralatanListItemDto
            {
                Id = p.Id,
                JenisPerangkatId = p.JenisPerangkatId,
                KodePerangkat = p.JenisPerangkat.KodePerangkat,
                NamaPerangkat = p.JenisPerangkat.NamaPerangkat,
                Satuan = p.JenisPerangkat.Satuan,
                LayananId = p.JenisPerangkat.LayananId,
                NamaLayanan = p.JenisPerangkat.Layanan.NamaLayanan,
                SumberPerolehanId = p.SumberPerolehanId,
                NamaSumber = p.SumberPerolehan.NamaSumber,
                JenisSumber = p.SumberPerolehan.JenisSumber,
                TotalSisaStok = p.BatchMasukList.Sum(b => b.SisaStok),
                BatchAktifCount = p.BatchMasukList.Count(b => b.SisaStok > 0)
            })
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.SelectedLayananId = layananId;
        ViewBag.SelectedJenisSumber = jenisSumber;

        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();
        ViewBag.JenisPerangkatList = await _context.JenisPerangkat.OrderBy(j => j.NamaPerangkat).ToListAsync();
        ViewBag.SumberList = await _context.SumberPerolehan.OrderBy(s => s.NamaSumber).ToListAsync();
        ViewBag.TempatList = await _context.TempatPenyimpanan.OrderBy(t => t.NamaTempat).ToListAsync();

        return View(list);
    }

    [HttpGet("/peralatan/detail/{id}")]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await _context.Peralatan
            .Include(p => p.JenisPerangkat)
                .ThenInclude(j => j.Layanan)
            .Include(p => p.SumberPerolehan)
            .Include(p => p.BatchMasukList)
                .ThenInclude(b => b.TempatPenyimpanan)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (item == null) return NotFound("Peralatan tidak ditemukan.");

        var totalStok = item.BatchMasukList.Sum(b => b.SisaStok);

        var batches = item.BatchMasukList
            .OrderBy(b => b.TanggalMasuk)
            .Select(b => new
            {
                b.Id,
                b.KodeBatch,
                TanggalMasuk = b.TanggalMasuk.ToString("dd MMM yyyy"),
                NamaTempat = b.TempatPenyimpanan.NamaTempat,
                b.NoDokumen,
                b.JumlahMasuk,
                b.SisaStok,
                b.FotoPath
            }).ToList();

        return Json(new
        {
            item.Id,
            item.JenisPerangkatId,
            item.SumberPerolehanId,
            item.JenisPerangkat.KodePerangkat,
            item.JenisPerangkat.NamaPerangkat,
            item.JenisPerangkat.Merek,
            item.JenisPerangkat.Satuan,
            item.JenisPerangkat.Spesifikasi,
            NamaLayanan = item.JenisPerangkat.Layanan.NamaLayanan,
            item.SumberPerolehan.JenisSumber,
            item.SumberPerolehan.NamaSumber,
            item.SumberPerolehan.InfoAsal,
            item.SumberPerolehan.NomorDokumen,
            item.SumberPerolehan.Vendor,
            TanggalMulai = item.SumberPerolehan.TanggalMulai?.ToString("dd MMM yyyy"),
            TanggalBerakhir = item.SumberPerolehan.TanggalBerakhir?.ToString("dd MMM yyyy"),
            TotalStok = $"{totalStok} {item.JenisPerangkat.Satuan}",
            Batches = batches
        });
    }

    [HttpGet("/peralatan/batch-label/{batchId}")]
    public async Task<IActionResult> GetBatchLabel(int batchId)
    {
        var batch = await _context.BatchMasuk
            .Include(b => b.Peralatan)
                .ThenInclude(p => p.JenisPerangkat)
            .Include(b => b.Peralatan)
                .ThenInclude(p => p.SumberPerolehan)
            .Include(b => b.TempatPenyimpanan)
            .FirstOrDefaultAsync(b => b.Id == batchId);

        if (batch == null) return NotFound("Batch tidak ditemukan.");

        var scanUrl = $"{Request.Scheme}://{Request.Host}/peralatan/scan/{Uri.EscapeDataString(batch.KodeBatch)}";

        var svg = _qrService.GenerateSvg(scanUrl, 160);

        var dto = new LabelQrDto
        {
            KodeBatch = batch.KodeBatch,
            NamaPerangkat = batch.Peralatan.JenisPerangkat.NamaPerangkat,
            KodePerangkat = batch.Peralatan.JenisPerangkat.KodePerangkat,
            NamaSumber = batch.Peralatan.SumberPerolehan.NamaSumber,
            JenisSumber = batch.Peralatan.SumberPerolehan.JenisSumber,
            TanggalMasuk = batch.TanggalMasuk,
            NamaTempat = batch.TempatPenyimpanan.NamaTempat,
            JumlahMasuk = batch.JumlahMasuk,
            SisaStok = batch.SisaStok,
            Satuan = batch.Peralatan.JenisPerangkat.Satuan,
            SvgQr = svg,
            RawQrContent = batch.KodeBatch
        };

        return Json(dto);
    }

    [HttpPost("/peralatan/barang-masuk")]
    [Authorize(Roles = Peran.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CatatBarangMasuk(CatatBarangMasukInputModel input)
    {
        if (input.JenisPerangkatId <= 0 || input.SumberPerolehanId <= 0 || input.TempatPenyimpananId <= 0 || input.JumlahMasuk <= 0)
        {
            TempData["Error"] = "Pastikan Jenis Perangkat, Sumber Perolehan, Tempat Penyimpanan, dan Jumlah Masuk valid (> 0).";
            return RedirectToAction(nameof(Index));
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);

        var jenis = await _context.JenisPerangkat.FindAsync(input.JenisPerangkatId);
        var sumber = await _context.SumberPerolehan.FindAsync(input.SumberPerolehanId);
        var tempat = await _context.TempatPenyimpanan.FindAsync(input.TempatPenyimpananId);

        if (jenis == null || sumber == null || tempat == null)
        {
            TempData["Error"] = "Data master perangkat, sumber, atau tempat penyimpanan tidak valid.";
            return RedirectToAction(nameof(Index));
        }

        // Upload foto alat jika ada
        string? fotoPath = null;
        if (input.FotoAlat != null)
        {
            try
            {
                fotoPath = await _fileStorage.SaveFileAsync(input.FotoAlat, "alat");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gagal mengunggah foto: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Cari atau buat kombinasi Peralatan (JenisPerangkatId + SumberPerolehanId)
            var peralatan = await _context.Peralatan
                .FirstOrDefaultAsync(p => p.JenisPerangkatId == input.JenisPerangkatId && p.SumberPerolehanId == input.SumberPerolehanId);

            bool isNewCombination = false;
            if (peralatan == null)
            {
                isNewCombination = true;
                peralatan = new Peralatan
                {
                    JenisPerangkatId = input.JenisPerangkatId,
                    SumberPerolehanId = input.SumberPerolehanId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Peralatan.Add(peralatan);
                await _context.SaveChangesAsync();
            }

            // 2. Buat kode batch unik B-yyyyMMdd-NNNN
            var todayStr = input.TanggalMasuk.ToString("yyyyMMdd");
            var prefix = $"B-{todayStr}-";

            var countToday = await _context.BatchMasuk
                .Where(b => b.KodeBatch.StartsWith(prefix))
                .CountAsync();

            var kodeBatch = $"{prefix}{(countToday + 1):D4}";

            // 3. Simpan BatchMasuk
            var batch = new BatchMasuk
            {
                KodeBatch = kodeBatch,
                PeralatanId = peralatan.Id,
                TanggalMasuk = input.TanggalMasuk,
                TempatPenyimpananId = input.TempatPenyimpananId,
                JumlahMasuk = input.JumlahMasuk,
                SisaStok = input.JumlahMasuk,
                FotoPath = fotoPath,
                NoDokumen = input.NoDokumen?.Trim(),
                Catatan = input.Catatan?.Trim(),
                DicatatOleh = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.BatchMasuk.Add(batch);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = $"Barang masuk berhasil dicatat dengan Kode Batch {kodeBatch}. {(isNewCombination ? "Kombinasi peralatan baru berhasil dibentuk!" : "")}";
            TempData["NewBatchId"] = batch.Id;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = $"Terjadi kesalahan saat menyimpan barang masuk: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpGet("/peralatan/scan/{kodeBatch}")]
    [AllowAnonymous]
    public async Task<IActionResult> Scan(string kodeBatch)
    {
        var batch = await _context.BatchMasuk
            .Include(b => b.Peralatan)
                .ThenInclude(p => p.JenisPerangkat)
            .FirstOrDefaultAsync(b => b.KodeBatch == kodeBatch);

        if (batch == null)
        {
            return NotFound("Data batch tidak ditemukan.");
        }

        ViewBag.KodeBatch = batch.KodeBatch;
        ViewBag.NamaPerangkat = batch.Peralatan.JenisPerangkat.NamaPerangkat;
        ViewBag.KodePerangkat = batch.Peralatan.JenisPerangkat.KodePerangkat;
        ViewBag.TanggalMasuk = batch.TanggalMasuk.ToString("dd MMMM yyyy");

        return View("Scan");
    }
}

