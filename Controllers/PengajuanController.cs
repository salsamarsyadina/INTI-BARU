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

[Authorize]
public class PengajuanController : Controller
{
    private readonly AppDbContext _context;
    private readonly IFileStorageService _fileStorage;
    private readonly IQrService _qrService;

    public PengajuanController(AppDbContext context, IFileStorageService fileStorage, IQrService qrService)
    {
        _context = context;
        _fileStorage = fileStorage;
        _qrService = qrService;
    }

    // 1. Stok Perangkat (Akumulasi Semua Sumber - Pengguna & All)
    [HttpGet("/stok")]
    public async Task<IActionResult> StokPerangkat(string? search, int? layananId)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        var userLayananIdStr = User.FindFirst("LayananId")?.Value;
        int.TryParse(userLayananIdStr, out var userLayananId);

        var query = _context.JenisPerangkat
            .Include(j => j.Layanan)
            .Include(j => j.PeralatanList)
                .ThenInclude(p => p.BatchMasukList)
            .AsQueryable();

        // Jika teknisi layanan, prioritaskan layanannya atau biarkan lihat semua sesuai PRD
        if (layananId.HasValue && layananId.Value > 0)
        {
            query = query.Where(j => j.LayananId == layananId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(j => j.NamaPerangkat.ToLower().Contains(s) || j.KodePerangkat.ToLower().Contains(s));
        }

        var list = await query
            .OrderBy(j => j.KodePerangkat)
            .Select(j => new StokPerangkatDto
            {
                Id = j.Id,
                KodePerangkat = j.KodePerangkat,
                NamaPerangkat = j.NamaPerangkat,
                Merek = j.Merek,
                NamaLayanan = j.Layanan.NamaLayanan,
                Satuan = j.Satuan,
                TotalStok = j.PeralatanList.SelectMany(p => p.BatchMasukList).Sum(b => b.SisaStok)
            })
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.SelectedLayananId = layananId;
        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();

        return View("StokPerangkat", list);
    }

    // 2. Daftar Pengajuan (Pengguna melihat data miliknya; Admin & Pengawas melihat semua)
    [HttpGet("/pengajuan")]
    public async Task<IActionResult> Index(string? status, string? search, int? openId)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);

        var query = _context.Pengajuan
            .Include(p => p.Pengguna)
            .Include(p => p.Layanan)
            .Include(p => p.Details)
                .ThenInclude(d => d.JenisPerangkat)
            .Include(p => p.BarangKeluar)
                .ThenInclude(b => b!.Details)
                    .ThenInclude(d => d.Batch)
            .AsQueryable();

        if (role == Peran.Pengguna)
        {
            query = query.Where(p => p.PenggunaId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "Semua")
        {
            query = query.Where(p => p.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p => p.NoPengajuan.ToLower().Contains(s) || p.Keperluan.ToLower().Contains(s));
        }

        var list = await query.OrderByDescending(p => p.Id).ToListAsync();

        ViewBag.CurrentStatus = status ?? "Semua";
        ViewBag.Search = search;
        ViewBag.OpenId = openId;
        ViewBag.UserRole = role;

        return View(list);
    }

    // 3. Form Buat Pengajuan (Khusus Pengguna / Teknisi Layanan)
    [HttpGet("/pengajuan/buat")]
    [Authorize(Roles = Peran.Pengguna)]
    public async Task<IActionResult> Create()
    {
        var userLayananIdStr = User.FindFirst("LayananId")?.Value;
        int.TryParse(userLayananIdStr, out var userLayananId);

        var layanan = await _context.Layanan.FindAsync(userLayananId);
        ViewBag.NamaLayanan = layanan?.NamaLayanan ?? "Layanan Belum Ditentukan";
        ViewBag.LayananId = userLayananId;
        ViewBag.TeknisiName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name;

        // Ambil perangkat dengan stok yang tersedia untuk layanan terkait atau umum
        var jenisList = await _context.JenisPerangkat
            .Include(j => j.PeralatanList)
                .ThenInclude(p => p.BatchMasukList)
            .Where(j => j.LayananId == userLayananId)
            .OrderBy(j => j.NamaPerangkat)
            .Select(j => new
            {
                j.Id,
                j.KodePerangkat,
                j.NamaPerangkat,
                j.Satuan,
                TotalStok = j.PeralatanList.SelectMany(p => p.BatchMasukList).Sum(b => b.SisaStok)
            })
            .ToListAsync();

        ViewBag.PerangkatList = jenisList;

        return View();
    }

    [HttpPost("/pengajuan/buat")]
    [Authorize(Roles = Peran.Pengguna)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BuatPengajuanInputModel model)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);
        var userLayananIdStr = User.FindFirst("LayananId")?.Value;
        int.TryParse(userLayananIdStr, out var userLayananId);

        if (string.IsNullOrWhiteSpace(model.Keperluan))
        {
            TempData["Error"] = "Keperluan pengajuan perangkat wajib diisi.";
            return RedirectToAction(nameof(Create));
        }

        var validItems = model.Items.Where(i => i.JenisPerangkatId > 0 && i.JumlahDiminta > 0).ToList();
        if (validItems.Count == 0)
        {
            TempData["Error"] = "Tambahkan minimal satu jenis perangkat dengan jumlah lebih dari 0.";
            return RedirectToAction(nameof(Create));
        }

        // Validasi stok di server
        foreach (var item in validItems)
        {
            var totalStok = await _context.Peralatan
                .Where(p => p.JenisPerangkatId == item.JenisPerangkatId)
                .SelectMany(p => p.BatchMasukList)
                .SumAsync(b => b.SisaStok);

            if (item.JumlahDiminta > totalStok)
            {
                var jenis = await _context.JenisPerangkat.FindAsync(item.JenisPerangkatId);
                TempData["Error"] = $"Jumlah diminta untuk '{jenis?.NamaPerangkat}' ({item.JumlahDiminta}) melebihi total stok yang tersedia ({totalStok}).";
                return RedirectToAction(nameof(Create));
            }
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var yearStr = DateTime.Now.ToString("yyyy");
            var prefix = $"PGJ-{yearStr}-";
            var countYear = await _context.Pengajuan
                .Where(p => p.NoPengajuan.StartsWith(prefix))
                .CountAsync();

            var noPengajuan = $"{prefix}{(countYear + 1):D4}";

            var pengajuan = new Pengajuan
            {
                NoPengajuan = noPengajuan,
                TanggalPengajuan = DateOnly.FromDateTime(DateTime.Now),
                PenggunaId = currentUserId,
                LayananId = userLayananId,
                Keperluan = model.Keperluan.Trim(),
                Status = StatusPengajuan.Diajukan,
                CreatedAt = DateTime.UtcNow
            };

            _context.Pengajuan.Add(pengajuan);
            await _context.SaveChangesAsync();

            foreach (var item in validItems)
            {
                var detail = new PengajuanDetail
                {
                    PengajuanId = pengajuan.Id,
                    JenisPerangkatId = item.JenisPerangkatId,
                    JumlahDiminta = item.JumlahDiminta
                };
                _context.PengajuanDetail.Add(detail);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = $"Pengajuan berhasil dikirim dengan Nomor {noPengajuan}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = $"Gagal menyimpan pengajuan: {ex.Message}";
            return RedirectToAction(nameof(Create));
        }
    }

    // 4. Detail Pengajuan (JSON untuk Modal)
    [HttpGet("/pengajuan/detail/{id}")]
    public async Task<IActionResult> Detail(int id)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);

        var p = await _context.Pengajuan
            .Include(x => x.Pengguna)
            .Include(x => x.Layanan)
            .Include(x => x.Peninjau)
            .Include(x => x.Details)
                .ThenInclude(d => d.JenisPerangkat)
            .Include(x => x.BarangKeluar)
                .ThenInclude(b => b!.Details)
                    .ThenInclude(d => d.Batch)
                        .ThenInclude(batch => batch.TempatPenyimpanan)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return NotFound("Pengajuan tidak ditemukan.");

        if (role == Peran.Pengguna && p.PenggunaId != currentUserId)
        {
            return Forbid();
        }

        // Detail items dengan saran batch tertua untuk setiap jenis perangkat
        var itemsResult = new List<object>();
        foreach (var d in p.Details)
        {
            var totalStok = await _context.Peralatan
                .Where(x => x.JenisPerangkatId == d.JenisPerangkatId)
                .SelectMany(x => x.BatchMasukList)
                .SumAsync(b => b.SisaStok);

            // Cari batch tertua yang masih memiliki stok
            var oldestBatch = await _context.Peralatan
                .Where(x => x.JenisPerangkatId == d.JenisPerangkatId)
                .SelectMany(x => x.BatchMasukList)
                .Include(b => b.Peralatan)
                    .ThenInclude(pr => pr.SumberPerolehan)
                .Where(b => b.SisaStok > 0)
                .OrderBy(b => b.TanggalMasuk)
                .ThenBy(b => b.Id)
                .FirstOrDefaultAsync();

            itemsResult.Add(new
            {
                d.Id,
                d.JenisPerangkatId,
                d.JenisPerangkat.KodePerangkat,
                d.JenisPerangkat.NamaPerangkat,
                d.JenisPerangkat.Satuan,
                d.JumlahDiminta,
                TotalStokTersedia = totalStok,
                OldestBatch = oldestBatch == null ? null : new
                {
                    oldestBatch.Id,
                    oldestBatch.KodeBatch,
                    TanggalMasuk = oldestBatch.TanggalMasuk.ToString("dd MMM yyyy"),
                    oldestBatch.SisaStok,
                    NamaSumber = oldestBatch.Peralatan.SumberPerolehan.NamaSumber,
                    JenisSumber = oldestBatch.Peralatan.SumberPerolehan.JenisSumber
                }
            });
        }

        // Data barang keluar jika sudah diserahkan
        object? barangKeluarData = null;
        if (p.BarangKeluar != null)
        {
            var pencatat = await _context.Pengguna.FindAsync(p.BarangKeluar.DicatatOleh);
            barangKeluarData = new
            {
                p.BarangKeluar.NoTransaksi,
                TanggalKeluar = p.BarangKeluar.TanggalKeluar.ToString("dd MMM yyyy"),
                p.BarangKeluar.FotoBuktiPath,
                DicatatOleh = pencatat?.NamaLengkap ?? "Admin",
                Batches = p.BarangKeluar.Details.Select(bd => new
                {
                    bd.Batch.KodeBatch,
                    bd.JumlahKeluar,
                    bd.MelanggarUrutan,
                    bd.AlasanPelanggaran,
                    Lokasi = bd.Batch.TempatPenyimpanan.NamaTempat
                }).ToList()
            };
        }

        return Json(new
        {
            p.Id,
            p.NoPengajuan,
            TanggalPengajuan = p.TanggalPengajuan.ToString("dd MMM yyyy"),
            Pengaju = p.Pengguna.NamaLengkap,
            Layanan = p.Layanan.NamaLayanan,
            p.Keperluan,
            p.Status,
            p.AlasanPenolakan,
            Peninjau = p.Peninjau?.NamaLengkap,
            TanggalSerah = p.TanggalSerah?.ToString("dd MMM yyyy"),
            Items = itemsResult,
            BarangKeluar = barangKeluarData
        });
    }

    // 5. Tolak Pengajuan (Admin Only)
    [HttpPost("/pengajuan/tolak")]
    [Authorize(Roles = Peran.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tolak(TolakPengajuanInputModel input)
    {
        if (string.IsNullOrWhiteSpace(input.AlasanPenolakan))
        {
            TempData["Error"] = "Alasan penolakan pengajuan wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        var p = await _context.Pengajuan.FindAsync(input.PengajuanId);
        if (p == null)
        {
            TempData["Error"] = "Pengajuan tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (p.Status != StatusPengajuan.Diajukan)
        {
            TempData["Error"] = $"Pengajuan dengan status {p.Status} tidak dapat diubah lagi.";
            return RedirectToAction(nameof(Index));
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);

        p.Status = StatusPengajuan.Ditolak;
        p.AlasanPenolakan = input.AlasanPenolakan.Trim();
        p.DitinjauOleh = currentUserId;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Pengajuan {p.NoPengajuan} berhasil ditolak.";
        return RedirectToAction(nameof(Index));
    }

    // 6. Proses Barang Keluar (Admin Only - Atomik)
    [HttpPost("/pengajuan/proses-keluar")]
    [Authorize(Roles = Peran.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProsesKeluar(ProsesBarangKeluarInputModel input)
    {
        if (input.FotoBukti == null || input.FotoBukti.Length == 0)
        {
            TempData["Error"] = "Foto bukti serah terima wajib dilampirkan sebelum menyelesaikan transaksi.";
            return RedirectToAction(nameof(Index));
        }

        var validItems = input.Items.Where(i => i.BatchId > 0 && i.JumlahKeluar > 0).ToList();
        if (validItems.Count == 0)
        {
            TempData["Error"] = "Pilih minimal satu batch dengan jumlah keluar lebih dari 0.";
            return RedirectToAction(nameof(Index));
        }

        var p = await _context.Pengajuan
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == input.PengajuanId);

        if (p == null || p.Status != StatusPengajuan.Diajukan)
        {
            TempData["Error"] = "Pengajuan tidak valid atau sudah diproses sebelumnya.";
            return RedirectToAction(nameof(Index));
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var currentUserId);

        // Upload foto serah terima
        string? fotoPath;
        try
        {
            fotoPath = await _fileStorage.SaveFileAsync(input.FotoBukti, "bukti");
            if (string.IsNullOrEmpty(fotoPath))
            {
                TempData["Error"] = "Gagal mengunggah foto bukti serah terima.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Gagal mengunggah foto bukti: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }

        // Eksekusi transaksi atomik database dengan conditional update
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var yearStr = DateTime.Now.ToString("yyyy");
            var prefix = $"OUT-{yearStr}-";
            var countOut = await _context.BarangKeluar
                .Where(b => b.NoTransaksi.StartsWith(prefix))
                .CountAsync();

            var noTransaksi = $"{prefix}{(countOut + 1):D4}";

            var bk = new BarangKeluar
            {
                NoTransaksi = noTransaksi,
                PengajuanId = p.Id,
                TanggalKeluar = input.TanggalKeluar,
                LayananId = p.LayananId,
                FotoBuktiPath = fotoPath,
                DicatatOleh = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.BarangKeluar.Add(bk);
            await _context.SaveChangesAsync();

            // Pengurangan stok bersyarat atomik per batch
            foreach (var item in validItems)
            {
                // Eksekusi raw SQL conditional update: pastikan sisa_stok >= jumlah_keluar
                var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE batch_masuk SET sisa_stok = sisa_stok - {0} WHERE id = {1} AND sisa_stok >= {0}",
                    item.JumlahKeluar, item.BatchId);

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException($"Stok pada batch ID {item.BatchId} tidak mencukupi untuk jumlah keluar {item.JumlahKeluar}. Transaksi dibatalkan.");
                }

                var bkDetail = new BarangKeluarDetail
                {
                    BarangKeluarId = bk.Id,
                    BatchId = item.BatchId,
                    JumlahKeluar = item.JumlahKeluar,
                    MelanggarUrutan = item.MelanggarUrutan,
                    AlasanPelanggaran = item.AlasanPelanggaran?.Trim()
                };

                _context.BarangKeluarDetail.Add(bkDetail);
            }

            // Kunci pengajuan menjadi Diserahkan
            p.Status = StatusPengajuan.Diserahkan;
            p.TanggalSerah = input.TanggalKeluar;
            p.DitinjauOleh = currentUserId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = $"Barang keluar berhasil diserahkan dengan Nomor Transaksi {noTransaksi}. Stok aset telah diperbarui secara aman.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _fileStorage.DeleteFile(fotoPath); // Bersihkan file jika transaksi gagal
            TempData["Error"] = $"Gagal memproses barang keluar: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    // 7. Cek Batch Info (API untuk modal Cek Batch / Barcode Scanner)
    [HttpGet("/api/batch/cek/{kode}")]
    public async Task<IActionResult> CekBatch(string kode)
    {
        if (string.IsNullOrWhiteSpace(kode)) return BadRequest("Kode batch tidak boleh kosong.");

        var batch = await _context.BatchMasuk
            .Include(b => b.Peralatan)
                .ThenInclude(p => p.JenisPerangkat)
                    .ThenInclude(j => j.Layanan)
            .Include(b => b.Peralatan)
                .ThenInclude(p => p.SumberPerolehan)
            .Include(b => b.TempatPenyimpanan)
            .FirstOrDefaultAsync(b => b.KodeBatch == kode.Trim());

        if (batch == null) return NotFound("Kode batch tidak ditemukan dalam sistem.");

        // Cek apakah ada batch lebih tua untuk peralatan ini yang masih punya stok
        var oldestBatch = await _context.BatchMasuk
            .Where(b => b.PeralatanId == batch.PeralatanId && b.SisaStok > 0)
            .OrderBy(b => b.TanggalMasuk)
            .ThenBy(b => b.Id)
            .FirstOrDefaultAsync();

        bool isOldest = oldestBatch == null || oldestBatch.Id == batch.Id;

        return Json(new
        {
            batch.Id,
            batch.KodeBatch,
            batch.PeralatanId,
            batch.Peralatan.JenisPerangkatId,
            batch.Peralatan.JenisPerangkat.KodePerangkat,
            batch.Peralatan.JenisPerangkat.NamaPerangkat,
            batch.Peralatan.JenisPerangkat.Satuan,
            NamaLayanan = batch.Peralatan.JenisPerangkat.Layanan.NamaLayanan,
            batch.Peralatan.SumberPerolehan.NamaSumber,
            batch.Peralatan.SumberPerolehan.JenisSumber,
            TanggalMasuk = batch.TanggalMasuk.ToString("dd MMM yyyy"),
            TanggalMasukRaw = batch.TanggalMasuk.ToString("yyyy-MM-dd"),
            batch.TempatPenyimpanan.NamaTempat,
            batch.JumlahMasuk,
            batch.SisaStok,
            IsOldest = isOldest,
            OldestBatchCode = isOldest ? null : oldestBatch?.KodeBatch
        });
    }
}

