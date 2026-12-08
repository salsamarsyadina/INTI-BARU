
using System.Text;
using Inti.Constants;
using Inti.Data;
using Inti.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = $"{Peran.Admin},{Peran.Pengawas}")]
public class LaporanController : Controller
{
    private readonly AppDbContext _context;

    public LaporanController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/laporan")]
    public async Task<IActionResult> Index(
        string? tab,
        int? layananId,
        DateOnly? dariTanggal,
        DateOnly? sampaiTanggal)
    {
        var vm = await BuildAsync(tab, layananId, dariTanggal, sampaiTanggal);

        ViewBag.LayananList = await _context.Layanan
            .OrderBy(l => l.NamaLayanan)
            .ToListAsync();

        return View(vm);
    }

    [HttpGet("/laporan/cetak")]
    public async Task<IActionResult> Cetak(
        string? tab,
        int? layananId,
        DateOnly? dariTanggal,
        DateOnly? sampaiTanggal)
    {
        var vm = await BuildAsync(tab, layananId, dariTanggal, sampaiTanggal);

        var layanan = await _context.Layanan.ToListAsync();

        ViewBag.NamaLayanan = layananId.HasValue
            ? layanan.FirstOrDefault(l => l.Id == layananId.Value)?.NamaLayanan
            : null;

        ViewBag.NamaPembuat = User.FindFirst("FullName")?.Value
            ?? User.Identity?.Name
            ?? "-";

        ViewBag.PeranPembuat = User.FindFirst(
            System.Security.Claims.ClaimTypes.Role)?.Value ?? "";

        return View("Cetak", vm);
    }

    private async Task<LaporanViewModel> BuildAsync(
        string? tab,
        int? layananId,
        DateOnly? dariTanggal,
        DateOnly? sampaiTanggal)
    {
        tab = string.IsNullOrWhiteSpace(tab)
            ? "stok"
            : tab.ToLowerInvariant();

        var vm = new LaporanViewModel
        {
            ActiveTab = tab,
            SelectedLayananId = layananId,
            DariTanggal = dariTanggal,
            SampaiTanggal = sampaiTanggal
        };

        // 1. Tab Stok: Akumulasi Stok dan Riwayat Transaksi
        if (tab == "stok")
        {
            // A. Ambil batch masuk beserta perangkat,
            // jenis perangkat, layanan, sumber perolehan,
            // dan rincian barang keluar.
            var qStok = _context.BatchMasuk
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.JenisPerangkat)
                        .ThenInclude(j => j.Layanan)
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.SumberPerolehan)
                .Include(b => b.BarangKeluarDetailList)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
            {
                qStok = qStok.Where(b =>
                    b.Peralatan.JenisPerangkat.LayananId == layananId.Value);
            }

            var dataBatchStok = await qStok.ToListAsync();

            // B. Kelompokkan berdasarkan jenis perangkat.
            var kelompokPerangkat = dataBatchStok
                .GroupBy(b => b.Peralatan.JenisPerangkatId)
                .OrderBy(g => g.First().Peralatan.JenisPerangkat.NamaPerangkat);

            foreach (var kelompok in kelompokPerangkat)
            {
                var batchPertama = kelompok.First();
                var jenis = batchPertama.Peralatan.JenisPerangkat;

                // Kelompokkan lagi berdasarkan sumber perolehan.
                var rincianSumber = kelompok
                    .GroupBy(b => b.Peralatan.SumberPerolehan.Id)
                    .Select(g =>
                    {
                        var batchList = g.ToList();
                        var sumber = batchList.First().Peralatan.SumberPerolehan;

                        var nomorDokumen = string.Join(
                            ", ",
                            batchList
                                .Select(b => b.NoDokumen)
                                .Where(n => !string.IsNullOrWhiteSpace(n))
                                .Distinct()
                        );

                        return new LaporanStokRincianSumberDto
                        {
                            SumberId = sumber.Id,
                            NamaSumber = sumber.NamaSumber,
                            JenisSumber = sumber.JenisSumber,
                            NomorDokumen = string.IsNullOrWhiteSpace(nomorDokumen)
                                ? null
                                : nomorDokumen,

                            TotalMasuk = batchList.Sum(b => b.JumlahMasuk),

                            TotalKeluar = batchList
                                .SelectMany(b => b.BarangKeluarDetailList)
                                .Sum(d => d.JumlahKeluar),

                            SisaStok = batchList.Sum(b => b.SisaStok),

                            JumlahBatchAktif = batchList.Count(b =>
                                b.SisaStok > 0)
                        };
                    })
                    .OrderBy(r => r.NamaSumber)
                    .ToList();

                vm.StokList.Add(new LaporanStokPerangkatIndukDto
                {
                    JenisPerangkatId = jenis.Id,
                    KodePerangkat = jenis.KodePerangkat,
                    NamaPerangkat = jenis.NamaPerangkat,
                    NamaLayanan = jenis.Layanan.NamaLayanan,
                    Satuan = jenis.Satuan,

                    TotalAkumulasiStok = rincianSumber.Sum(r => r.SisaStok),

                    RincianSumberList = rincianSumber
                });
            }

            // C. Ambil seluruh barang masuk untuk riwayat transaksi.
            var qMasuk = _context.BatchMasuk
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.JenisPerangkat)
                        .ThenInclude(j => j.Layanan)
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.SumberPerolehan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
            {
                qMasuk = qMasuk.Where(b =>
                    b.Peralatan.JenisPerangkat.LayananId == layananId.Value);
            }

            var dataMasuk = await qMasuk.ToListAsync();

            var riwayat = dataMasuk.Select(b =>
                new TransaksiItemDto
                {
                    Tanggal = b.TanggalMasuk,
                    WaktuPencatatan = b.CreatedAt,
                    JenisTransaksi = JenisTransaksi.Masuk,

                    JenisPerangkatId = b.Peralatan.JenisPerangkat.Id,
                    KodeBatch = b.KodeBatch,
                    KodePerangkat = b.Peralatan.JenisPerangkat.KodePerangkat,
                    NamaPerangkat = b.Peralatan.JenisPerangkat.NamaPerangkat,
                    NamaLayanan = b.Peralatan.JenisPerangkat.Layanan.NamaLayanan,
                    LayananId = b.Peralatan.JenisPerangkat.LayananId,

                    NamaSumber = b.Peralatan.SumberPerolehan.NamaSumber,
                    JenisSumber = b.Peralatan.SumberPerolehan.JenisSumber,

                    Jumlah = b.JumlahMasuk,
                    Satuan = b.Peralatan.JenisPerangkat.Satuan,
                    NamaPenerima = "-"
                }).ToList();

            // D. Ambil seluruh barang keluar.
            var qKeluar = _context.BarangKeluarDetail
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Pengajuan)
                        .ThenInclude(p => p.Pengguna)
                .Include(d => d.Batch)
                    .ThenInclude(b => b.Peralatan)
                        .ThenInclude(p => p.JenisPerangkat)
                            .ThenInclude(j => j.Layanan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
            {
                qKeluar = qKeluar.Where(d =>
                    d.Batch.Peralatan.JenisPerangkat.LayananId == layananId.Value);
            }

            var dataKeluar = await qKeluar.ToListAsync();

            var kelompokKeluar = dataKeluar.GroupBy(d => new
            {
                d.BarangKeluarId,
                JenisPerangkatId = d.Batch.Peralatan.JenisPerangkat.Id
            });

            foreach (var kelompok in kelompokKeluar)
            {
                var pertama = kelompok.First();
                var jenis = pertama.Batch.Peralatan.JenisPerangkat;
                var barangKeluar = pertama.BarangKeluar;

                riwayat.Add(new TransaksiItemDto
                {
                    Tanggal = barangKeluar.TanggalKeluar,
                    WaktuPencatatan = barangKeluar.CreatedAt,
                    JenisTransaksi = JenisTransaksi.Keluar,

                    JenisPerangkatId = jenis.Id,
                    KodePerangkat = jenis.KodePerangkat,
                    NamaPerangkat = jenis.NamaPerangkat,
                    NamaLayanan = jenis.Layanan.NamaLayanan,
                    LayananId = jenis.LayananId,

                    Jumlah = kelompok.Sum(d => d.JumlahKeluar),
                    Satuan = jenis.Satuan,

                    NamaPenerima = barangKeluar.Pengajuan.Pengguna.NamaLengkap
                });
            }

            // E. Urutkan transaksi berdasarkan tanggal dan waktu
            // untuk menghitung sisa stok berjalan.
            var riwayatUrut = riwayat
                .OrderBy(r => r.Tanggal)
                .ThenBy(r => r.WaktuPencatatan)
                .ThenBy(r => r.JenisTransaksi == JenisTransaksi.Masuk ? 0 : 1)
                .ThenBy(r => r.KodeBatch)
                .ToList();

            var stokBerjalan = new Dictionary<int, int>();

            foreach (var item in riwayatUrut)
            {
                if (!stokBerjalan.ContainsKey(item.JenisPerangkatId))
                {
                    stokBerjalan[item.JenisPerangkatId] = 0;
                }

                if (item.JenisTransaksi == JenisTransaksi.Masuk)
                {
                    stokBerjalan[item.JenisPerangkatId] += item.Jumlah;
                }
                else
                {
                    stokBerjalan[item.JenisPerangkatId] -= item.Jumlah;
                }

                item.SisaStok = stokBerjalan[item.JenisPerangkatId];
            }

            // F. Filter tanggal diterapkan setelah stok berjalan dihitung.
            var riwayatTerfilter = riwayatUrut
                .Where(r =>
                    (!dariTanggal.HasValue || r.Tanggal >= dariTanggal.Value) &&
                    (!sampaiTanggal.HasValue || r.Tanggal <= sampaiTanggal.Value))
                .ToList();

            // G. Urutan tampilan riwayat berdasarkan perangkat,
            // kemudian tanggal transaksi.
            vm.RiwayatList = riwayatTerfilter
                .OrderBy(r => r.NamaPerangkat)
                .ThenBy(r => r.JenisPerangkatId)
                .ThenBy(r => r.Tanggal)
                .ThenBy(r => r.WaktuPencatatan)
                .ThenBy(r => r.JenisTransaksi == JenisTransaksi.Masuk ? 0 : 1)
                .ThenBy(r => r.KodeBatch)
                .ToList();
        }

        // 2. Tab Barang Masuk
        if (tab == "masuk")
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
                qMasuk = qMasuk.Where(b =>
                    b.Peralatan.JenisPerangkat.LayananId == layananId.Value);
            }

            if (dariTanggal.HasValue)
                qMasuk = qMasuk.Where(b => b.TanggalMasuk >= dariTanggal.Value);

            if (sampaiTanggal.HasValue)
                qMasuk = qMasuk.Where(b => b.TanggalMasuk <= sampaiTanggal.Value);

            vm.MasukList = await qMasuk
                .OrderByDescending(b => b.TanggalMasuk)
                .Select(b => new TransaksiItemDto
                {
                    Tanggal = b.TanggalMasuk,
                    WaktuPencatatan = b.CreatedAt,
                    JenisTransaksi = JenisTransaksi.Masuk,

                    JenisPerangkatId = b.Peralatan.JenisPerangkat.Id,
                    KodeBatch = b.KodeBatch,
                    KodePerangkat = b.Peralatan.JenisPerangkat.KodePerangkat,
                    NamaPerangkat = b.Peralatan.JenisPerangkat.NamaPerangkat,
                    NamaLayanan = b.Peralatan.JenisPerangkat.Layanan.NamaLayanan,
                    LayananId = b.Peralatan.JenisPerangkat.LayananId,

                    NamaSumber = b.Peralatan.SumberPerolehan.NamaSumber,
                    JenisSumber = b.Peralatan.SumberPerolehan.JenisSumber,
                    Jumlah = b.JumlahMasuk,
                    Satuan = b.Peralatan.JenisPerangkat.Satuan,
                    Keterangan = b.Catatan ?? "-",
                    Lokasi = b.TempatPenyimpanan.NamaTempat,
                    NoDokumen = b.NoDokumen
                })
                .ToListAsync();
        }

        // 3. Tab Barang Keluar
        if (tab == "keluar")
        {
            var qKeluar = _context.BarangKeluarDetail
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Layanan)
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Pengajuan)
                        .ThenInclude(p => p.Pengguna)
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
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.LayananId == layananId.Value);
            }

            if (dariTanggal.HasValue)
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.TanggalKeluar >= dariTanggal.Value);

            if (sampaiTanggal.HasValue)
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.TanggalKeluar <= sampaiTanggal.Value);

            vm.KeluarList = await qKeluar
                .OrderByDescending(d => d.BarangKeluar.TanggalKeluar)
                .Select(d => new TransaksiItemDto
                {
                    Tanggal = d.BarangKeluar.TanggalKeluar,
                    WaktuPencatatan = d.BarangKeluar.CreatedAt,
                    JenisTransaksi = JenisTransaksi.Keluar,

                    JenisPerangkatId = d.Batch.Peralatan.JenisPerangkat.Id,
                    KodeBatch = d.Batch.KodeBatch,
                    KodePerangkat = d.Batch.Peralatan.JenisPerangkat.KodePerangkat,
                    NamaPerangkat = d.Batch.Peralatan.JenisPerangkat.NamaPerangkat,
                    NamaLayanan = d.BarangKeluar.Layanan.NamaLayanan,
                    LayananId = d.BarangKeluar.LayananId,

                    NamaSumber = d.Batch.Peralatan.SumberPerolehan.NamaSumber,
                    JenisSumber = d.Batch.Peralatan.SumberPerolehan.JenisSumber,
                    Jumlah = d.JumlahKeluar,
                    Satuan = d.Batch.Peralatan.JenisPerangkat.Satuan,

                    Keterangan = $"Diserahkan: {d.BarangKeluar.NoTransaksi} ({d.BarangKeluar.Pengajuan.NoPengajuan})",
                    Lokasi = d.Batch.TempatPenyimpanan.NamaTempat,
                    NoDokumen = d.BarangKeluar.NoTransaksi,
                    MelanggarUrutan = d.MelanggarUrutan,
                    NamaPenerima = d.BarangKeluar.Pengajuan.Pengguna.NamaLengkap
                })
                .ToListAsync();
        }

        return vm;
    }

    // 4. Ekspor laporan ke CSV
    [HttpGet("/laporan/ekspor")]
    public async Task<IActionResult> Ekspor(
        string tab,
        int? layananId,
        DateOnly? dariTanggal,
        DateOnly? sampaiTanggal)
    {
        tab = string.IsNullOrWhiteSpace(tab)
            ? "stok"
            : tab.ToLowerInvariant();

        var sb = new StringBuilder();
        sb.AppendLine("sep=,");

        // Ekspor tab Stok sebagai riwayat transaksi.
        if (tab == "stok")
        {
            var vm = await BuildAsync(
                tab, layananId, dariTanggal, sampaiTanggal);

            sb.AppendLine("No,Tanggal,Nama Perangkat,Bidang Layanan,Terima,Keluar,Sisa,Penerima Barang");

            var no = 1;

            foreach (var item in vm.RiwayatList)
            {
                var terima = item.JenisTransaksi == JenisTransaksi.Masuk
                    ? item.Jumlah.ToString()
                    : "-";

                var keluar = item.JenisTransaksi == JenisTransaksi.Keluar
                    ? item.Jumlah.ToString()
                    : "-";

                sb.AppendLine(string.Join(",", new[]
                {
                    no.ToString(),
                    Csv(item.Tanggal.ToString("dd/MM/yyyy")),
                    Csv(item.NamaPerangkat),
                    Csv(item.NamaLayanan),
                    Csv(terima),
                    Csv(keluar),
                    Csv(item.SisaStok.ToString()),
                    Csv(item.NamaPenerima)
                }));

                no++;
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(
                bytes,
                "text/csv",
                $"Laporan_Riwayat_Stok_INTI_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        // Ekspor tab Barang Masuk.
        if (tab == "masuk")
        {
            sb.AppendLine("Tanggal,Jenis Transaksi,Kode Batch,Kode Perangkat,Nama Perangkat,Layanan,Sumber,Jumlah,Satuan,No Dokumen");

            var qMasuk = _context.BatchMasuk
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.JenisPerangkat)
                        .ThenInclude(j => j.Layanan)
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.SumberPerolehan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
                qMasuk = qMasuk.Where(b =>
                    b.Peralatan.JenisPerangkat.LayananId == layananId.Value);

            if (dariTanggal.HasValue)
                qMasuk = qMasuk.Where(b => b.TanggalMasuk >= dariTanggal.Value);

            if (sampaiTanggal.HasValue)
                qMasuk = qMasuk.Where(b => b.TanggalMasuk <= sampaiTanggal.Value);

            var items = await qMasuk
                .OrderByDescending(b => b.TanggalMasuk)
                .ToListAsync();

            foreach (var b in items)
            {
                sb.AppendLine(string.Join(",", new[]
                {
                    Csv(b.TanggalMasuk.ToString("yyyy-MM-dd")),
                    Csv("Masuk"),
                    Csv(b.KodeBatch),
                    Csv(b.Peralatan.JenisPerangkat.KodePerangkat),
                    Csv(b.Peralatan.JenisPerangkat.NamaPerangkat),
                    Csv(b.Peralatan.JenisPerangkat.Layanan.NamaLayanan),
                    Csv(b.Peralatan.SumberPerolehan.NamaSumber),
                    b.JumlahMasuk.ToString(),
                    Csv(b.Peralatan.JenisPerangkat.Satuan),
                    Csv(b.NoDokumen ?? "-")
                }));
            }
        }
        // Ekspor tab Barang Keluar.
        else if (tab == "keluar")
        {
            sb.AppendLine("Tanggal,Jenis Transaksi,Kode Batch,Kode Perangkat,Nama Perangkat,Layanan,Sumber,Jumlah,Satuan,No Dokumen");

            var qKeluar = _context.BarangKeluarDetail
                .Include(d => d.BarangKeluar)
                    .ThenInclude(b => b.Layanan)
                .Include(d => d.Batch)
                    .ThenInclude(batch => batch.Peralatan)
                        .ThenInclude(p => p.JenisPerangkat)
                .Include(d => d.Batch)
                    .ThenInclude(batch => batch.Peralatan)
                        .ThenInclude(p => p.SumberPerolehan)
                .AsQueryable();

            if (layananId.HasValue && layananId.Value > 0)
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.LayananId == layananId.Value);

            if (dariTanggal.HasValue)
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.TanggalKeluar >= dariTanggal.Value);

            if (sampaiTanggal.HasValue)
                qKeluar = qKeluar.Where(d =>
                    d.BarangKeluar.TanggalKeluar <= sampaiTanggal.Value);

            var items = await qKeluar
                .OrderByDescending(d => d.BarangKeluar.TanggalKeluar)
                .ToListAsync();

            foreach (var d in items)
            {
                sb.AppendLine(string.Join(",", new[]
                {
                    Csv(d.BarangKeluar.TanggalKeluar.ToString("yyyy-MM-dd")),
                    Csv("Keluar"),
                    Csv(d.Batch.KodeBatch),
                    Csv(d.Batch.Peralatan.JenisPerangkat.KodePerangkat),
                    Csv(d.Batch.Peralatan.JenisPerangkat.NamaPerangkat),
                    Csv(d.BarangKeluar.Layanan.NamaLayanan),
                    Csv(d.Batch.Peralatan.SumberPerolehan.NamaSumber),
                    d.JumlahKeluar.ToString(),
                    Csv(d.Batch.Peralatan.JenisPerangkat.Satuan),
                    Csv(d.BarangKeluar.NoTransaksi)
                }));
            }
        }
        else
        {
            return BadRequest("Jenis laporan tidak dikenal.");
        }

        var hasil = Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();

        return File(
            hasil,
            "text/csv",
            $"Laporan_{tab.ToUpper()}_INTI_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    // Membantu mengamankan teks agar format CSV tidak rusak.
    private static string Csv(string? value)
    {
        value ??= "";
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
