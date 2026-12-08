# INTI (Inventaris Aset Teknologi Informasi)

> **Aplikasi Manajemen Inventaris Aset Teknologi Informasi pada PT Pertamina Patra Niaga Refinery Unit III Plaju Palembang**

Aplikasi web terpusat untuk mengelola aset teknologi informasi (perangkat IT), pelacakan batch barang masuk berbasis QR Code unik, alur pengajuan dan serah terima berfoto, serta pelaporan akumulasi multi-sumber (Kontrak Vendor dan Pembelian Aset Mandiri/Capex).

---

## 1. Teknologi & Arsitektur

* **Framework:** ASP.NET Core MVC (C#) target `net10.0` (SDK 10.0.402).
* **Database:** MariaDB 10.4.32 (XAMPP default) / MySQL 5.7+ (InnoDB, `utf8mb4_unicode_ci`).
* **ORM:** Entity Framework Core 9.0.0 + `Pomelo.EntityFrameworkCore.MySql` 9.0.0.
* **Antarmuka (UI):** Razor Views dengan CSS murni berbasis Design Tokens (`site.css`), ikon inline SVG Lucide-style, dan tipografi Inter. Tanpa Bootstrap / Tailwind.
* **Autentikasi & Otorisasi:** Cookie Authentication + `PasswordHasher<Pengguna>` dengan Role-Based Access Control (Admin, Pengguna, Pengawas).
* **QR Code:** Generator QR Server-side SVG, Scanner Kamera Browser (`html5-qrcode.min.js`), dan Export Label PDF/PNG (`jspdf.umd.min.js`).
* **Fitur Tambahan:** Pengambilan Foto Bukti Serah Terima langsung dari kamera perangkat (HTML5 MediaDevices API).

---

## 2. Struktur Direktori Proyek

```
inti/
├── Constants/               # Konstanta terpusat (Peran, StatusPengajuan, JenisSumber, Satuan)
├── Controllers/             # Account, Dashboard, Layanan, JenisPerangkat,
│                            # SumberPerolehan, TempatPenyimpanan, Peralatan,
│                            # Pengajuan, Riwayat, Laporan, Pengguna
├── Data/                    # AppDbContext, Configurations, Seeders (DbSeeder.cs)
├── Database/                # schema.sql, seed.sql (Dapat diimpor langsung via phpMyAdmin)
├── Models/
│   ├── Entities/            # 11 Entity database (Layanan, Peralatan, BatchMasuk, dll.)
│   └── ViewModels/          # ViewModel untuk form dan visualisasi View
├── Services/                # FileStorageService (upload foto aman), QrService (SVG QR)
├── Views/
│   ├── Account/             # Login (panel gradasi biru), AccessDenied (403)
│   ├── Dashboard/           # Dashboard peran Admin, Pengguna, Pengawas
│   ├── Layanan/             # CRUD Layanan IT
│   ├── JenisPerangkat/      # Katalog jenis perangkat & kode otomatis
│   ├── SumberPerolehan/     # Master Kontrak & Pembelian Aset
│   ├── TempatPenyimpanan/   # Master Rak & Lokasi Fisik
│   ├── Peralatan/           # Pasangan Perangkat+Sumber, Catat Masuk, Label QR
│   ├── Pengajuan/           # Stok Perangkat, Buat Pengajuan, Proses Keluar, Cek Batch
│   ├── Riwayat/             # Riwayat transaksi masuk & keluar terpadu
│   ├── Laporan/             # Laporan akumulasi multi-sumber, cetak A4, ekspor CSV
│   ├── Pengguna/            # Manajemen Pengguna & matriks hak akses
│   └── Shared/              # _Layout, _LoginLayout, _Sidebar, _Icon, _Toast, _Badge
├── wwwroot/
│   ├── css/site.css         # Token warna enterprise & sistem desain
│   ├── js/site.js           # Modal handler, drawer toggle, auto toast
│   └── uploads/             # uploads/alat, uploads/bukti (tersimpan di luar codebase)
├── appsettings.json         # Konfigurasi connection string & parameter aplikasi
├── INTI_AGENTS_PRD.md       # Product Requirements Document & Panduan Teknis
├── AGENTS.md                # AI Agent Instructions
└── Inti.csproj              # Project configuration .NET 10
```

---

## 3. Langkah Instalasi & Menjalankan Aplikasi

### Prasyarat
1. .NET 10 SDK (10.0.402 atau yang kompatibel)
2. XAMPP dengan Apache & MySQL (MariaDB 10.4.32)

### A. Persiapan Database
Pastikan modul **MySQL** pada XAMPP Control Panel telah diaktifkan (**Start**).

Anda dapat menyiapkan database melalui dua cara:
1. **Otomatis (Direkomendasikan):**
   Aplikasi akan otomatis membuat skema dan menginjeksi seeder data awal saat pertama kali dijalankan jika database `inti_db` belum ada.
2. **Manual (via phpMyAdmin):**
   * Buka browser ke `http://localhost/phpmyadmin`.
   * Eksekusi file skrip SQL yang disediakan:
     1. Impor `Database/schema.sql`
     2. Impor `Database/seed.sql`

### B. Konfigurasi Connection String
Connection string default pada `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=inti_db;user=root;password=;CharSet=utf8mb4;"
}
```
*Untuk environment development dengan kredensial terpisah, Anda dapat memanfaatkan .NET User Secrets:*
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;database=inti_db;user=root;password=rahasia;CharSet=utf8mb4;"
```

### C. Menjalankan Aplikasi
Buka terminal PowerShell pada direktori `c:\xampp\htdocs\inti`:
```bash
dotnet run
```
Buka browser Anda ke `https://localhost:5001` atau `http://localhost:5000`. Sistem akan otomatis mengarahkan ke halaman `/login`.

---

## 4. Akun Demo untuk Pengujian Peran

| Username | Kata Sandi | Peran | Layanan | Keterangan |
|---|---|---|---|---|
| `admin` | `AdminPassword@2026` | **Admin** | Semua Layanan | Pengelolaan penuh master data, catat barang masuk, tinjau pengajuan & serah terima |
| `teknisi.jd` | `UserPassword@2026` | **Pengguna** | Jaringan Data | Melihat stok akumulasi, membuat pengajuan, riwayat pengajuan mandiri |
| `teknisi.ct` | `UserPassword@2026` | **Pengguna** | CCTV | Teknisi layanan pengawasan CCTV |
| `pengawas` | `UserPassword@2026` | **Pengawas** | - | Mode Hanya Lihat (Dashboard, peralatan, pengajuan, riwayat, laporan cetak/ekspor) |

---

## 5. Menjalankan dengan HTTPS untuk Pengujian Kamera HP di Jaringan Lokal

Fitur pemindaian barcode/kamera pada peramban mobile (smartphone) membutuhkan koneksi aman HTTPS.

1. **Percayakan Sertifikat Development .NET:**
   ```bash
   dotnet dev-certs https --trust
   ```
2. **Jalankan Aplikasi dengan Port Spesifik:**
   ```bash
   dotnet run --urls "https://0.0.0.0:7154;http://0.0.0.0:5154"
   ```
3. Cari alamat IP lokal komputer Anda (misalnya `192.168.1.50` lewat `ipconfig`).
4. Hubungkan smartphone Anda ke jaringan Wi-Fi lokal yang sama, lalu buka `https://192.168.1.50:7154` di browser smartphone.

