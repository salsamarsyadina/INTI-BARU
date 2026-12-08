using System.Security.Claims;
using Inti.Constants;
using Inti.Data;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inti.Controllers;

[Authorize(Roles = Peran.Admin)]
public class PenggunaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Pengguna> _hasher;

    public PenggunaController(AppDbContext context, IPasswordHasher<Pengguna> hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    [HttpGet("/pengguna")]
    public async Task<IActionResult> Index()
    {
        var list = await _context.Pengguna
            .Include(u => u.Layanan)
            .OrderBy(u => u.Peran)
            .ThenBy(u => u.NamaLengkap)
            .ToListAsync();

        ViewBag.LayananList = await _context.Layanan.OrderBy(l => l.NamaLayanan).ToListAsync();
        return View(list);
    }

    [HttpPost("/pengguna/simpan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Simpan(
        int? id,
        string namaLengkap,
        string username,
        string peran,
        int? layananId,
        string? jabatan,
        string? password,
        bool isActive)
    {
        namaLengkap = namaLengkap?.Trim() ?? "";
        username = username?.Trim().ToLowerInvariant() ?? "";
        peran = peran?.Trim() ?? Peran.Pengguna;
        jabatan = jabatan?.Trim();

        if (string.IsNullOrWhiteSpace(namaLengkap) || string.IsNullOrWhiteSpace(username))
        {
            TempData["Error"] = "Nama lengkap dan username wajib diisi.";
            return RedirectToAction(nameof(Index));
        }

        if (peran == Peran.Pengguna && (!layananId.HasValue || layananId.Value <= 0))
        {
            TempData["Error"] = "Untuk peran Pengguna (Teknisi), bidang layanan wajib dipilih.";
            return RedirectToAction(nameof(Index));
        }

        if (peran != Peran.Pengguna)
        {
            layananId = null;
        }

        // Cek duplikasi username
        var isDuplicate = await _context.Pengguna
            .AnyAsync(u => u.Username == username && (!id.HasValue || u.Id != id.Value));

        if (isDuplicate)
        {
            TempData["Error"] = $"Username '{username}' sudah digunakan.";
            return RedirectToAction(nameof(Index));
        }

        var currentUserIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(currentUserIdStr, out var currentUserId);

        if (!id.HasValue || id.Value == 0)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                TempData["Error"] = "Kata sandi wajib diisi minimal 6 karakter saat membuat akun baru.";
                return RedirectToAction(nameof(Index));
            }

            var newUser = new Pengguna
            {
                NamaLengkap = namaLengkap,
                Username = username,
                Peran = peran,
                LayananId = layananId,
                Jabatan = jabatan,
                IsActive = isActive,
                CreatedAt = DateTime.UtcNow
            };

            newUser.PasswordHash = _hasher.HashPassword(newUser, password);
            _context.Pengguna.Add(newUser);
            TempData["Success"] = $"Pengguna '{namaLengkap}' ({username}) berhasil ditambahkan.";
        }
        else
        {
            var user = await _context.Pengguna.FindAsync(id.Value);
            if (user == null)
            {
                TempData["Error"] = "Pengguna tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            // Larangan: Admin tidak boleh menonaktifkan dirinya sendiri
            if (user.Id == currentUserId && !isActive)
            {
                TempData["Error"] = "Anda tidak dapat menonaktifkan akun Anda sendiri saat sedang aktif login.";
                return RedirectToAction(nameof(Index));
            }

            // Larangan: Selalu ada minimal satu Admin aktif
            if (user.Peran == Peran.Admin && (!isActive || peran != Peran.Admin))
            {
                var countActiveAdmin = await _context.Pengguna.CountAsync(u => u.Peran == Peran.Admin && u.IsActive && u.Id != user.Id);
                if (countActiveAdmin == 0)
                {
                    TempData["Error"] = "Sistem harus memiliki minimal satu Administrator aktif.";
                    return RedirectToAction(nameof(Index));
                }
            }

            user.NamaLengkap = namaLengkap;
            user.Username = username;
            user.Peran = peran;
            user.LayananId = layananId;
            user.Jabatan = jabatan;
            user.IsActive = isActive;

            if (!string.IsNullOrWhiteSpace(password))
            {
                if (password.Length < 6)
                {
                    TempData["Error"] = "Kata sandi baru minimal 6 karakter.";
                    return RedirectToAction(nameof(Index));
                }
                user.PasswordHash = _hasher.HashPassword(user, password);
            }

            TempData["Success"] = $"Data pengguna '{namaLengkap}' berhasil diperbarui.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/pengguna/hapus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hapus(int id)
    {
        var currentUserIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(currentUserIdStr, out var currentUserId);

        if (id == currentUserId)
        {
            TempData["Error"] = "Anda tidak dapat menghapus akun Anda sendiri saat sedang aktif login.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _context.Pengguna
            .Include(u => u.PengajuanDibuatList)
            .Include(u => u.BatchMasukDicatatList)
            .Include(u => u.BarangKeluarDicatatList)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            TempData["Error"] = "Pengguna tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        if (user.Peran == Peran.Admin)
        {
            var countActiveAdmin = await _context.Pengguna.CountAsync(u => u.Peran == Peran.Admin && u.IsActive && u.Id != user.Id);
            if (countActiveAdmin == 0)
            {
                TempData["Error"] = "Tidak dapat menghapus satu-satunya Administrator yang tersisa.";
                return RedirectToAction(nameof(Index));
            }
        }

        if (user.PengajuanDibuatList.Any() || user.BatchMasukDicatatList.Any() || user.BarangKeluarDicatatList.Any())
        {
            TempData["Error"] = $"Pengguna '{user.NamaLengkap}' tidak dapat dihapus karena sudah memiliki riwayat transaksi atau pengajuan inventaris. Anda dapat menonaktifkan akun tersebut.";
            return RedirectToAction(nameof(Index));
        }

        _context.Pengguna.Remove(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Pengguna '{user.NamaLengkap}' berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}

