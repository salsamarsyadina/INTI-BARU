using Inti.Constants;
using Inti.Data;
using Inti.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = $"{Peran.Admin},{Peran.Pengawas}")]
public class RiwayatController : Controller
{
    private readonly AppDbContext _context;

    public RiwayatController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/riwayat")]
    public async Task<IActionResult> Index(string? tab, string? search, int? layananId, DateOnly? dariTanggal, DateOnly? sampaiTanggal)
    {
        tab = string.IsNullOrWhiteSpace(tab) ? "semua" : tab.ToLowerInvariant();

        var listMasuk = new List<TransaksiItemDto>();
        var listKeluar = new List<TransaksiItemDto>();

        // Query Barang Masuk
        if (tab == "semua" || tab == "masuk")
        {
            var qMasuk = _context.BatchMasuk
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.JenisPerangkat)
                        .ThenInclude(j => j.Layanan)
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.SumberPerolehan)
                .Include(b => b.TempatPenyimpanan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
            {
                qMasuk = qMasuk.Where(b => b.Peralatan.JenisPerangkat.LayananId == layananId.Value);
            }

            if (dariTanggal.HasValue)
            {
                qMasuk = qMasuk.Where(b => b.TanggalMasuk >= dariTanggal.Value);
            }

            if (sampaiTanggal.HasValue)
            {
                qMasuk = qMasuk.Where(b => b.TanggalMasuk <= sampaiTanggal.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                qMasuk = qMasuk.Where(b =>
                    b.KodeBatch.ToLower().Contains(s) ||
                    b.Peralatan.JenisPerangkat.NamaPerangkat.ToLower().Contains(s) ||
                    b.Peralatan.SumberPerolehan.NamaSumber.ToLower().Contains(s) ||
                    (b.NoDokumen != null && b.NoDokumen.ToLower().Contains(s)));
            }

            listMasuk = await qMasuk.Select(b => new TransaksiItemDto
            {
                Tanggal = b.TanggalMasuk,
                JenisTransaksi = JenisTransaksi.Masuk,
                KodeBatch = b.KodeBatch,
                KodePerangkat = b.Peralatan.JenisPerangkat.KodePerangkat,
                NamaPerangkat = b.Peralatan.JenisPerangkat.NamaPerangkat,
                NamaLayanan = b.Peralatan.JenisPerangkat.Layanan.NamaLayanan,
                LayananId = b.Peralatan.JenisPerangkat.LayananId,
                NamaSumber = b.Peralatan.SumberPerolehan.NamaSumber,
                JenisSumber = b.Peralatan.SumberPerolehan.JenisSumber,
                Jumlah = b.JumlahMasuk,
                Satuan = b.Peralatan.JenisPerangkat.Satuan,
                Keterangan = b.Catatan ?? "Penerimaan Barang Masuk",
                Lokasi = b.TempatPenyimpanan.NamaTempat,
                NoDokumen = b.NoDokumen
            }).ToListAsync();
        }

        // Query Barang Keluar
        if (tab == "semua" || tab == "keluar")
        {
            var qKeluar = _context.BarangKeluarDetail
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Layanan)
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Pengajuan)
                .Include(d => d.Batch)
                    .ThenInclude(batch => batch.Peralatan)
                        .ThenInclude(p => p.JenisPerangkat)
                .Include(d => d.Batch)
                    .ThenInclude(batch => batch.Peralatan)
                        .ThenInclude(p => p.SumberPerolehan)
                .Include(d => d.Batch)
                    .ThenInclude(batch => batch.TempatPenyimpanan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
            {
                qKeluar = qKeluar.Where(d => d.BarangKeluar.LayananId == layananId.Value);
            }

            if (dariTanggal.HasValue)
            {
                qKeluar = qKeluar.Where(d => d.BarangKeluar.TanggalKeluar >= dariTanggal.Value);
            }

            if (sampaiTanggal.HasValue)
            {
                qKeluar = qKeluar.Where(d => d.BarangKeluar.TanggalKeluar <= sampaiTanggal.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                qKeluar = qKeluar.Where(d =>
                    d.Batch.KodeBatch.ToLower().Contains(s) ||
                    d.BarangKeluar.NoTransaksi.ToLower().Contains(s) ||
                    d.Batch.Peralatan.JenisPerangkat.NamaPerangkat.ToLower().Contains(s) ||
                    d.Batch.Peralatan.SumberPerolehan.NamaSumber.ToLower().Contains(s));
            }

            listKeluar = await qKeluar.Select(d => new TransaksiItemDto
            {
                Tanggal = d.BarangKeluar.TanggalKeluar,
                JenisTransaksi = JenisTransaksi.Keluar,
                KodeBatch = d.Batch.KodeBatch,
                KodePerangkat = d.Batch.Peralatan.JenisPerangkat.KodePerangkat,
                NamaPerangkat = d.Batch.Peralatan.JenisPerangkat.NamaPerangkat,
                NamaLayanan = d.BarangKeluar.Layanan.NamaLayanan,
                LayananId = d.BarangKeluar.LayananId,
                NamaSumber = d.Batch.Peralatan.SumberPerolehan.NamaSumber,
                JenisSumber = d.Batch.Peralatan.SumberPerolehan.JenisSumber,
                Jumlah = d.JumlahKeluar,
                Satuan = d.Batch.Peralatan.JenisPerangkat.Satuan,
                Keterangan = $"Diserahkan via {d.BarangKeluar.NoTransaksi} ({d.BarangKeluar.Pengajuan.NoPengajuan})",
                Lokasi = d.Batch.TempatPenyimpanan.NamaTempat,
                NoDokumen = d.BarangKeluar.NoTransaksi,
                MelanggarUrutan = d.MelanggarUrutan
            }).ToListAsync();
        }

        var combined = listMasuk.Concat(listKeluar)
            .OrderByDescending(t => t.Tanggal)
            .ThenBy(t => t.KodeBatch)
            .ToList();

        ViewBag.ActiveTab = tab;
        ViewBag.Search = search;
        ViewBag.SelectedLayananId = layananId;
        ViewBag.DariTanggal = dariTanggal?.ToString("yyyy-MM-dd");
        ViewBag.SampaiTanggal = sampaiTanggal?.ToString("yyyy-MM-dd");
        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();

        return View(combined);
    }
}

