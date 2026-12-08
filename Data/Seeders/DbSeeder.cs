
using Inti.Constants;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Inti.Data.Seeders;

public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IConfiguration config)
    {
        // 1. Membuat data layanan jika belum tersedia
        if (!await context.Layanan.AnyAsync())
        {
            var layanans = new List<Layanan>
            {
                new() { KodeAwalan = "CT", NamaLayanan = "CCTV" },
                new() { KodeAwalan = "JD", NamaLayanan = "JARINGAN" },
                new() { KodeAwalan = "MM", NamaLayanan = "MULTIMEDIA" },
                new() { KodeAwalan = "DC", NamaLayanan = "DATA CENTER" },
                new() { KodeAwalan = "IP", NamaLayanan = "IP PHONE" },
                new() { KodeAwalan = "HT", NamaLayanan = "RADIO HT" },
                new() { KodeAwalan = "AC", NamaLayanan = "ACS GATE" }
            };

            await context.Layanan.AddRangeAsync(layanans);
            await context.SaveChangesAsync();
        }

        // 2. Mengambil data layanan untuk relasi akun teknisi
        var layanan = await context.Layanan
            .ToDictionaryAsync(x => x.NamaLayanan, x => x.Id);

        // 3. Membuat akun jika username belum tersedia
        var hasher = new PasswordHasher<Pengguna>();

        var akunAwal = new List<Pengguna>
        {
            new()
            {
                NamaLengkap = "Administrator",
                Username = "admin",
                Peran = Peran.Admin,
                Jabatan = "Admin"
            },
            new()
            {
                NamaLengkap = "Pengawas",
                Username = "pengawas",
                Peran = Peran.Pengawas,
                Jabatan = "Pengawas"
            },
            new()
            {
                NamaLengkap = "Teknisi CCTV",
                Username = "teknisi_cctv",
                Peran = Peran.Pengguna,
                LayananId = layanan["CCTV"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi Jaringan",
                Username = "teknisi_jaringan",
                Peran = Peran.Pengguna,
                LayananId = layanan["JARINGAN"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi Multimedia",
                Username = "teknisi_multimedia",
                Peran = Peran.Pengguna,
                LayananId = layanan["MULTIMEDIA"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi Data Center",
                Username = "teknisi_datacenter",
                Peran = Peran.Pengguna,
                LayananId = layanan["DATA CENTER"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi IP Phone",
                Username = "teknisi_ipphone",
                Peran = Peran.Pengguna,
                LayananId = layanan["IP PHONE"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi Radio HT",
                Username = "teknisi_radioht",
                Peran = Peran.Pengguna,
                LayananId = layanan["RADIO HT"],
                Jabatan = "Teknisi"
            },
            new()
            {
                NamaLengkap = "Teknisi ACS Gate",
                Username = "teknisi_acsgate",
                Peran = Peran.Pengguna,
                LayananId = layanan["ACS GATE"],
                Jabatan = "Teknisi"
            }
        };

        foreach (var akun in akunAwal)
        {
            if (!await context.Pengguna.AnyAsync(
                x => x.Username == akun.Username))
            {
                akun.PasswordHash = hasher.HashPassword(
                    akun, "12345678");

                akun.IsActive = true;
                await context.Pengguna.AddAsync(akun);
            }
        }

        await context.SaveChangesAsync();
    }
}
