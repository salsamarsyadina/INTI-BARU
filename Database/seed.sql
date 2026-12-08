-- Seed Data Awal INTI
-- Target: MariaDB 10.4.32 (XAMPP) / MySQL 5.7+
-- Data awal: 7 Layanan (akun dibuat otomatis oleh DbSeeder.cs)
-- Aman dijalankan berulang kali (idempotent).

USE `inti_db`;

-- 1. Data Layanan
-- ON DUPLICATE KEY UPDATE dengan nilai sendiri = tidak mengubah data yang sudah ada,
-- dan tidak error 1062 bila DbSeeder.cs sudah lebih dulu mengisi tabel ini.
INSERT INTO `layanan` (`kode_awalan`, `nama_layanan`, `keterangan`, `created_at`)
VALUES
    ('CT', 'CCTV',        NULL, UTC_TIMESTAMP()),
    ('JD', 'JARINGAN',    NULL, UTC_TIMESTAMP()),
    ('MM', 'MULTIMEDIA',  NULL, UTC_TIMESTAMP()),
    ('DC', 'DATA CENTER', NULL, UTC_TIMESTAMP()),
    ('IP', 'IP PHONE',    NULL, UTC_TIMESTAMP()),
    ('HT', 'RADIO HT',    NULL, UTC_TIMESTAMP()),
    ('AC', 'ACS GATE',    NULL, UTC_TIMESTAMP())
ON DUPLICATE KEY UPDATE `kode_awalan` = `kode_awalan`;

-- 2. Data Akun
-- Password seluruh akun: 12345678 (hash dibuat ASP.NET Core PasswordHasher).
-- Akun TIDAK dimasukkan lewat SQL. Jalankan aplikasi (dotnet run) agar
-- DbSeeder.cs membuat 9 akun awal: admin, pengawas, dan 7 teknisi.