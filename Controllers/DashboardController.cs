using System.Security.Claims;
using Inti.Constants;
using Inti.Data;
using Inti.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/")]
    [HttpGet("/dashboard")]
    public async Task<IActionResult> Index()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var userId);
        var fullName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name ?? "Pengguna";
        var namaLayanan = User.FindFirst("NamaLayanan")?.Value;

        var vm = new DashboardViewModel
        {
            UserRole = role,
            UserName = User.Identity?.Name ?? "",
            UserFullName = fullName,
            NamaLayanan = namaLayanan
        };

        if (role == Peran.Pengguna)
        {
            var myPengajuan = await _context.Pengajuan
                .Include(p => p.Layanan)
                .Include(p => p.Details)
                    .ThenInclude(d => d.JenisPerangkat)
                .Where(p => p.PenggunaId == userId)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            vm.TotalPengajuanSaya = myPengajuan.Count;
            vm.PengajuanSayaDiajukan = myPengajuan.Count(p => p.Status == StatusPengajuan.Diajukan);
            vm.PengajuanSayaDiserahkan = myPengajuan.Count(p => p.Status == StatusPengajuan.Diserahkan);
            vm.PengajuanSayaDitolak = myPengajuan.Count(p => p.Status == StatusPengajuan.Ditolak);
            vm.PengajuanTerbaruList = myPengajuan.Take(10).ToList();
        }
        else
        {
            // Admin & Pengawas
            vm.TotalJenisPerangkat = await _context.JenisPerangkat.CountAsync();
            vm.TotalBarangMasuk = await _context.BatchMasuk.SumAsync(b => b.JumlahMasuk);
            vm.TotalBarangKeluar = await _context.BarangKeluarDetail.SumAsync(d => d.JumlahKeluar);
            vm.TotalPengajuanMenunggu = await _context.Pengajuan.CountAsync(p => p.Status == StatusPengajuan.Diajukan);

            vm.PengajuanMenungguList = await _context.Pengajuan
                .Include(p => p.Pengguna)
                .Include(p => p.Layanan)
                .Include(p => p.Details)
                    .ThenInclude(d => d.JenisPerangkat)
                .Where(p => p.Status == StatusPengajuan.Diajukan)
                .OrderByDescending(p => p.Id)
                .Take(5)
                .ToListAsync();

            vm.PengajuanTerbaruList = await _context.Pengajuan
                .Include(p => p.Pengguna)
                .Include(p => p.Layanan)
                .Include(p => p.Details)
                    .ThenInclude(d => d.JenisPerangkat)
                .OrderByDescending(p => p.Id)
                .Take(5)
                .ToListAsync();

            vm.BatchMasukTerbaruList = await _context.BatchMasuk
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.JenisPerangkat)
                .Include(b => b.Peralatan)
                    .ThenInclude(p => p.SumberPerolehan)
                .Include(b => b.TempatPenyimpanan)
                .OrderByDescending(b => b.Id)
                .Take(5)
                .ToListAsync();
        }

        return View(vm);
    }
}

