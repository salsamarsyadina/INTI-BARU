# AGENTS.md + PRD — INTI (Inventaris Aset Teknologi Informasi)

> Dokumen gabungan untuk AI coding agent. **Bagian I** menjelaskan kebutuhan produk (apa yang dibuat). **Bagian II** menjelaskan panduan teknis dan aturan pengerjaan (bagaimana membuatnya). Baca seluruh dokumen sebelum menulis kode.

**Nama Produk:** INTI (Inventaris Aset Teknologi Informasi)
**Judul Penelitian:** Aplikasi Manajemen Inventaris Aset Teknologi Informasi pada PT Pertamina Patra Niaga Refinery Unit III Plaju Palembang
**Klien/Pengguna:** Bagian Teknologi Informasi, PT Pertamina Patra Niaga Refinery Unit III Plaju
**Platform:** Web Application (desktop-first, responsif untuk tablet dan HP)
**Stack:** C# · ASP.NET Core MVC (Razor, HTML/CSS/JS) · MySQL/MariaDB 10.4.32 (XAMPP)
**Bahasa antarmuka:** Bahasa Indonesia (teks UI dikumpulkan di satu tempat agar mudah diubah).

---

# BAGIAN I — PRODUCT REQUIREMENTS

## 1. Tujuan & Ringkasan Proyek

### Tujuan
1. **Digitalisasi:** Mengganti pencatatan inventaris perangkat IT yang sekarang manual (Excel dan dokumentasi foto) menjadi aplikasi web terpusat.
2. **Ketertelusuran:** Setiap perangkat yang masuk dan keluar tercatat lengkap (sumber perolehan, tanggal masuk, tempat penyimpanan, foto, layanan penerima) sehingga riwayat dapat ditelusuri.
3. **Identifikasi dengan kode:** Setiap batch barang masuk memiliki kode unik berbentuk QR untuk mempercepat pencarian data saat barang keluar.
4. **Alur pengajuan terstruktur:** Pengguna (Teknisi Layanan) mengajukan kebutuhan perangkat lewat aplikasi, Admin meninjau dan memproses, serah terima dibuktikan dengan foto.
5. **Laporan akurat:** Stok dari sumber berbeda diakumulasikan per jenis perangkat untuk laporan, dengan rincian per sumber.
6. **Pengawasan:** Pengawas dapat memantau stok, transaksi, dan laporan tanpa dapat mengubah data.

**Di luar cakupan tahap ini:** metode prediksi, peramalan, ranking, atau optimasi stok. Metode penelitian ditetapkan di tahap berikutnya.

### Ringkasan dan Konsep Inti

INTI adalah aplikasi web untuk mengelola inventaris aset teknologi informasi di Bagian Teknologi Informasi. **Aset** adalah perangkat IT yang berasal dari dua sumber perolehan: **Kontrak** atau **Pembelian Aset**. Perangkat dikelompokkan per **layanan** di Bagian IT: Jaringan Data, PABX, Jaringan Telepon, IP Phone, Radio HT, Server, CCTV, ACS Gate, dan Sound System (daftar dikelola sebagai master data dan dapat ditambah).

Konsep inti:
- **Jenis Perangkat** adalah katalog perangkat (bukan per unit). Kodenya otomatis dari awalan layanan.
- **Sumber Perolehan** adalah asal perolehan (kontrak atau pembelian aset).
- **Peralatan** adalah pasangan Jenis Perangkat + Sumber Perolehan (unik). Perangkat sama dari sumber berbeda menjadi dua peralatan terpisah, namun laporan dapat menjumlahkannya per jenis.
- **Batch** dibuat pada setiap barang masuk dan memiliki kode QR unik. Stok disimpan per batch.
- **Pengajuan** dibuat Pengguna per jenis perangkat. **Barang keluar** dicatat Admin dari pengajuan dengan memindai QR batch.
- Urutan pengeluaran disarankan dari batch dengan **tanggal masuk paling lama**.

## 2. Pengguna & Hak Akses (User Roles)

Tiga peran. Hak akses wajib ditegakkan di server (bukan hanya menyembunyikan tombol).

### A. Admin
* **Perangkat:** PC/Laptop di kantor. Admin juga dapat memakai HP untuk memindai QR.
* **Wewenang:** mengelola semua master data (Layanan, Jenis Perangkat, Sumber Perolehan, Tempat Penyimpanan), mencatat barang masuk dan mencetak label QR, meninjau pengajuan (tolak atau proses), mencatat barang keluar (pindai QR, foto bukti serah terima), melihat riwayat dan laporan (cetak, ekspor), serta mengelola pengguna.

### B. Pengguna (Teknisi Layanan)
* **Perangkat:** HP/tablet atau desktop. Tampilan memakai layout yang sama dengan Admin dan tetap responsif.
* **Akun:** akun individual yang terhubung ke satu layanan.
* **Wewenang:** melihat stok perangkat (akumulasi semua sumber, hanya lihat), membuat pengajuan, melihat status dan riwayat pengajuannya sendiri.
* **Batasan:** tidak mengubah master data, tidak mencatat barang masuk atau keluar, tidak memilih sumber atau batch, tidak melihat pengajuan milik pengguna lain, tidak melihat sumber perolehan, batch, atau lokasi.

### C. Pengawas
* **Perangkat:** PC/Laptop.
* **Wewenang:** hanya lihat dan memantau: dashboard, data peralatan (dengan detail), pengajuan dan barang keluar, riwayat transaksi, laporan. Boleh mencetak dan mengekspor laporan.
* **Batasan:** tidak ada aksi tambah, ubah, hapus, tinjau, tolak, proses, maupun catat barang masuk.

### Matriks hak akses

| Fitur | Admin | Pengguna | Pengawas |
|---|---|---|---|
| Dashboard | Lengkap | Ringkas (data sendiri) | Lengkap |
| Lihat data peralatan dan stok | Ya | Stok akumulasi saja | Ya |
| Kelola master data | Ya | Tidak | Tidak |
| Catat barang masuk dan cetak label | Ya | Tidak | Tidak |
| Buat pengajuan | Tidak | Ya | Tidak |
| Tinjau pengajuan dan proses barang keluar | Ya | Tidak | Tidak |
| Pantau pengajuan dan barang keluar | Semua | Milik sendiri | Semua (hanya lihat) |
| Riwayat transaksi | Ya | Tidak | Ya |
| Laporan (lihat, cetak, ekspor) | Ya | Tidak | Ya |
| Manajemen pengguna | Ya | Tidak | Tidak |

## 3. Alur Sistem (End-to-End)
1. **Master data siap:** Admin mengisi Layanan, Jenis Perangkat, Sumber Perolehan, dan Tempat Penyimpanan.
2. **Barang masuk:** Admin memilih **Jenis Perangkat** dan **Sumber Perolehan** secara terpisah, mengisi tanggal masuk, jumlah, tempat penyimpanan (dropdown dari master), nomor dokumen, dan foto alat. Bila kombinasi jenis + sumber belum ada, peralatan baru terbentuk otomatis. Sistem membuat satu **batch** (kode `B-yyyyMMdd-NNNN`) dan menampilkan label QR untuk dicetak dan ditempel pada barang.
3. **Pengajuan:** Pengguna membuat pengajuan (layanan, keperluan, daftar jenis perangkat dan jumlah). Status awal **Diajukan**.
4. **Tinjau:** Admin menekan **Tinjau** pada pengajuan Diajukan, lalu memilih **Tolak** (alasan wajib, status **Ditolak**) atau **Proses Barang Keluar**.
5. **Barang keluar:** sistem menyarankan batch tertua untuk tiap jenis. Admin memindai QR batch (atau input manual). Sistem menampilkan data batch dan sumbernya. Admin mengisi jumlah dan tanggal keluar. Bila batch bukan yang tertua, tampil **peringatan** (tetap boleh dilanjutkan).
6. **Serah terima:** Admin melampirkan **foto bukti serah terima** (wajib) lalu menyelesaikan. Stok batch berkurang, status menjadi **Diserahkan**, dan data terkunci.
7. **Riwayat dan laporan:** semua transaksi tercatat dan dapat difilter. Laporan stok diakumulasi per jenis dengan rincian per sumber.

## 4. Fitur Utama (Core Features)

### Modul Umum
1. **Login:** halaman dua kolom (panel gradasi biru berisi logo, slogan, tiga poin fitur; kartu form di kanan). Field Username dan Kata Sandi (tombol tampil/sembunyi), "Ingat saya", "Lupa kata sandi?" (modal: atur ulang oleh Admin), tombol Masuk. Tanpa tombol daftar. State: validasi, kredensial salah, akun nonaktif, loading. Setelah login, arahkan ke dashboard sesuai peran. Tersedia versi mobile.
2. **Logout dan sesi:** menu profil di top bar (nama, badge peran, Keluar), modal konfirmasi, halaman "Sesi Berakhir" saat tidak aktif.
3. **Halaman 403 (Akses Ditolak)** dan 404.

### Modul Admin (Desktop)
Sidebar berurutan: MENU UTAMA, MASTER DATA, PENGELOLAAN ASET, RIWAYAT & LAPORAN, PENGATURAN SISTEM.

1. **Dashboard:** empat kartu (Jenis Perangkat, Jumlah Barang Masuk, Jumlah Barang Keluar, Pengajuan Menunggu); kartu Pengajuan Menunggu (klik baris membuka detail); kartu Riwayat Transaksi Terbaru dengan tombol Lihat Semua.
2. **Layanan:** CRUD. Kolom: No, Kode, Layanan, Kelompok, Keterangan, Jumlah Jenis Perangkat. Nama dan kode awalan unik. Menghapus ditolak bila masih dipakai jenis perangkat atau sumber.
3. **Jenis Perangkat:** CRUD. Kolom: Kode, Kode Inventaris, Perangkat, Merek, Layanan, Satuan, Stok. Form: layanan, kode otomatis terkunci yang berubah mengikuti layanan (saat tambah), nama, merek, satuan, kode inventaris perusahaan (opsional), spesifikasi. Hapus ditolak bila sudah dipakai peralatan atau transaksi.
4. **Sumber Perolehan:** CRUD. Kolom: Jenis (badge), Sumber, No. Dokumen, Info Asal, Penyedia, Layanan, Masa Kontrak. Form: jenis, layanan, nama, nomor dokumen, penyedia, info asal, tanggal mulai dan berakhir (date picker, nonaktif untuk Pembelian Aset).
5. **Tempat Penyimpanan:** CRUD. Kolom: Nama Tempat, Keterangan, Batch Tersimpan. Mengubah nama memperbarui tampilan batch terkait. Hapus ditolak bila masih dipakai batch. Menjadi dropdown pada form barang masuk.
6. **Peralatan & Barang Masuk:**
   * Daftar peralatan dengan filter pencarian, layanan, jenis sumber. Kolom: ikon, Kode, Perangkat, Layanan, Sumber, Stok, Batch Aktif, Detail.
   * **Detail peralatan (modal):** gambar, stok tersedia, kartu Layanan & Jenis Perangkat, kartu Sumber Perolehan (jenis, nama, asal, nomor dokumen, penyedia, layanan, masa kontrak), tabel batch (Barcode, Tgl Masuk, Lokasi, No. Dokumen, Jumlah, Sisa, tombol Label), tombol Barang Masuk (jenis dan sumber terisi).
   * **Form Catat Barang Masuk:** jenis perangkat dan sumber perolehan dipilih terpisah, tanggal, jumlah, tempat penyimpanan, nomor dokumen, foto alat. Hasil: modal sukses berisi perubahan stok, keterangan "Peralatan baru terbentuk" bila kombinasi baru, label QR (QR, kode batch, perangkat, sumber, tanggal, lokasi, jumlah), dan tombol Cetak Label.
7. **Pengajuan & Barang Keluar (satu tabel):**
   * Kartu **Cek Batch** (input kode, Cari, pindai) membuka modal Data Batch (label QR, detail sumber, sisa stok).
   * Filter status dropdown (Semua, Diajukan, Diserahkan, Ditolak). Kolom: No, Tanggal, Pengguna/Layanan, Perangkat Diminta, Status, Barang Keluar (tanggal dan batch), Aksi (**Tinjau** untuk Diajukan, **Detail** untuk lainnya).
   * **Detail pengajuan (modal):** keperluan, perangkat diminta dengan stok tersedia, alasan penolakan atau data barang keluar. Tombol **Tolak** (modal alasan wajib) dan **Proses Barang Keluar**.
   * **Proses Barang Keluar (modal):** per perangkat tampil diminta, terpenuhi, dan saran batch tertua; input kode barcode, pindai kamera, input manual; tabel batch terpindai (batch, perangkat dan sumber, tanggal masuk, jumlah yang dapat diubah, hapus); peringatan kuning bila bukan batch tertua; tanggal keluar; foto bukti serah terima (wajib); tombol Serahkan & Selesai.
8. **Riwayat Transaksi:** tab Semua Transaksi, Barang Masuk, Barang Keluar; filter pencarian, layanan, dari dan sampai tanggal. Kolom: Tanggal, Jenis (badge), Barcode Batch, Perangkat, Layanan, Sumber, Jumlah, Keterangan.
9. **Laporan Inventaris:** tab Stok Perangkat (baris induk per jenis dengan total akumulasi semua sumber, baris rincian per sumber), Barang Masuk, Barang Keluar. Tombol Cetak (pratinjau A4 dengan kop "INTI – Laporan Inventaris", periode, tabel) dan Ekspor (Excel/PDF).
10. **Manajemen Pengguna:** CRUD. Kolom: Nama, Username, Peran (badge), Layanan, Jabatan/Unit, Aksi. Form: nama, username unik, peran, layanan (aktif hanya untuk Pengguna), jabatan, kata sandi (wajib saat tambah; opsional saat edit). Kartu **Hak Akses per Peran** di bawah tabel.

### Modul Pengguna (Teknisi Layanan)
Sidebar: MENU UTAMA (Dashboard), PENGAJUAN PERANGKAT (Stok Perangkat, Buat Pengajuan, Pengajuan Saya).
1. **Dashboard:** sapaan, tombol Buat Pengajuan, kartu Pengajuan Saya / Menunggu / Selesai / Ditolak, tabel Pengajuan Terbaru.
2. **Stok Perangkat:** Kode, Perangkat, Layanan, Stok akumulasi + satuan, badge Tersedia/Habis. Hanya lihat.
3. **Buat Pengajuan:** teknisi (terkunci), layanan, keperluan (wajib), baris dinamis perangkat (dropdown menampilkan stok) dan jumlah, tombol Tambah Perangkat. Validasi jumlah > 0 dan tidak melebihi stok. Hasil: toast dan pengajuan baru berstatus Diajukan.
4. **Pengajuan Saya:** filter status, tabel pengajuan miliknya, Detail (perangkat diminta, alasan penolakan, batch dan tanggal serah, keterangan foto bukti). Tanpa tombol edit atau batal.

### Modul Pengawas (Hanya Lihat)
Sidebar: MENU UTAMA (Dashboard), PEMANTAUAN ASET (Data Peralatan, Pengajuan & Barang Keluar), RIWAYAT & LAPORAN (Riwayat Transaksi, Laporan Inventaris). Badge "Hanya Lihat" di top bar.
* Dashboard seperti Admin tanpa aksi. Data Peralatan dengan detail yang sama tanpa tombol Barang Masuk. Pengajuan & Barang Keluar tanpa Cek Batch, Tinjau, Tolak, Proses (hanya Detail). Riwayat dan Laporan sama dengan Admin, boleh Cetak dan Ekspor.

## 5. Struktur Database Utama

Semua tabel: InnoDB, `utf8mb4_unicode_ci`, kolom `id` auto-increment sebagai primary key, `created_at` (UTC). Relasi master memakai `ON DELETE RESTRICT`.

* **`layanan`**: `kode_awalan` (unik, 2–3 huruf), `nama_layanan` (unik), `kelompok`, `keterangan`.
* **`tempat_penyimpanan`**: `nama_tempat` (unik), `keterangan`.
* **`jenis_perangkat`**: `kode_perangkat` (unik, otomatis, mis. CT-001), `kode_inventaris_perusahaan` (nullable), `nama_perangkat`, `merek`, `satuan` (Unit/Meter/Pcs/Roll/Set), `spesifikasi`, `layanan_id` (FK). Tanpa stok minimum.
* **`sumber_perolehan`**: `jenis_sumber` (`Kontrak`/`Pembelian Aset`), `nama_sumber`, `nomor_dokumen` (nullable), `info_asal`, `vendor` (nullable), `layanan_id` (FK), `tanggal_mulai` dan `tanggal_berakhir` (nullable, wajib bila Kontrak; berakhir tidak boleh sebelum mulai).
* **`peralatan`**: `jenis_perangkat_id` (FK), `sumber_perolehan_id` (FK). **Unik (jenis_perangkat_id, sumber_perolehan_id)**. Dibuat otomatis saat barang masuk.
* **`batch_masuk`**: `kode_batch` (unik, isi QR), `peralatan_id` (FK), `tanggal_masuk`, `tempat_penyimpanan_id` (FK), `jumlah_masuk`, `sisa_stok`, `foto_path` (nullable), `no_dokumen` (nullable), `catatan` (nullable), `dicatat_oleh` (FK pengguna). Indeks pada (`peralatan_id`, `tanggal_masuk`) untuk pencarian batch tertua.
* **`pengguna`**: `nama_lengkap`, `username` (unik), `password_hash`, `peran` (`Admin`/`Pengguna`/`Pengawas`), `layanan_id` (nullable, wajib bila Pengguna), `jabatan` (nullable), `is_active`.
* **`pengajuan`**: `no_pengajuan` (unik, mis. PGJ-2026-0003), `tanggal_pengajuan`, `pengguna_id` (FK), `layanan_id` (FK), `keperluan`, `status` (`Diajukan`/`Diserahkan`/`Ditolak`), `alasan_penolakan` (nullable), `ditinjau_oleh` (FK, nullable), `tanggal_serah` (nullable).
* **`pengajuan_detail`**: `pengajuan_id` (FK), `jenis_perangkat_id` (FK), `jumlah_diminta`.
* **`barang_keluar`**: `no_transaksi` (unik), `pengajuan_id` (FK), `tanggal_keluar`, `layanan_id` (FK), `foto_bukti_path`, `dicatat_oleh` (FK).
* **`barang_keluar_detail`**: `barang_keluar_id` (FK), `batch_id` (FK), `jumlah_keluar`, `melanggar_urutan` (boolean), `alasan_pelanggaran` (nullable).

**Catatan relasi dan perhitungan:**
* Stok per jenis perangkat = `SUM(batch_masuk.sisa_stok)` melalui peralatan. Jangan menyimpan stok sebagai satu angka terpisah.
* Laporan akumulasi: kelompokkan per `jenis_perangkat`, rincian per `sumber_perolehan`.
* Detail sumber untuk barang keluar ditarik lewat `batch_masuk → peralatan → sumber_perolehan`.
* Masa kontrak ditampilkan sebagai rentang tanggal plus durasi yang dihitung (contoh: "01 Jan 2026 – 31 Des 2028 (3 tahun)").

## 6. Aturan Bisnis & Validasi
* Jumlah barang keluar per batch tidak boleh melebihi `sisa_stok`. Total per pengajuan harus sama dengan jumlah diminta. Validasi dilakukan **di server**.
* Pengurangan stok dan perubahan status pengajuan dilakukan dalam **satu transaksi database**. Pengurangan memakai update bersyarat (`sisa_stok >= jumlah`) agar tidak terjadi stok negatif saat ada akses bersamaan.
* Pengajuan berstatus **Diserahkan** atau **Ditolak** terkunci (tidak dapat diedit).
* Foto bukti serah terima **wajib** sebelum pengajuan diselesaikan. Foto alat saat barang masuk disarankan.
* Alasan penolakan **wajib** saat menolak pengajuan.
* Pengguna hanya dapat membuka pengajuan miliknya sendiri (filter di server).
* Master data yang sudah dipakai transaksi **tidak dapat dihapus** (tampilkan pesan error).
* Kode perangkat, kode batch, nomor pengajuan, dan nomor transaksi dibuat otomatis, unik, dan dibuat di dalam transaksi database.
* Kombinasi Jenis Perangkat + Sumber Perolehan harus unik pada tabel peralatan.
* Tanggal berakhir kontrak tidak boleh sebelum tanggal mulai. Kolom kontrak hanya wajib untuk sumber berjenis Kontrak.
* Username unik. Selalu ada minimal satu Admin aktif. Admin tidak dapat menghapus atau menonaktifkan dirinya sendiri.
* Peringatan urutan tanggal masuk (batch bukan yang tertua) tidak memblokir proses. Pelanggaran dicatat.

## 7. Data Awal (Seeder, Data Dummy)
* 9 layanan beserta kode awalan dan kelompok.
* Beberapa jenis perangkat per layanan, contoh: Kamera IP Dome 4MP (CT-001), Switch Network 24 Port PoE (JD-001), Kabel UTP Cat6 (JD-002, Meter), Radio HT (HT-001), Reader RFID ACS Gate (AC-001).
* Tiga sumber contoh: dua Kontrak (dengan tanggal mulai dan berakhir) dan satu Pembelian Aset.
* Beberapa tempat penyimpanan (Rak A-01, B-01, C-01, dan sebagainya).
* Batch contoh dengan tanggal masuk berbeda (termasuk satu jenis dari dua sumber berbeda).
* Pengajuan contoh dengan tiga status (Diajukan, Diserahkan, Ditolak) dan satu transaksi barang keluar.
* Tiga akun contoh (Admin, Pengguna, Pengawas). Kata sandi awal diambil dari konfigurasi, bukan di-hardcode.
* Semua data adalah dummy dan tidak boleh memakai data internal perusahaan sebenarnya.


---

# BAGIAN II — PANDUAN TEKNIS UNTUK AGENT

## 8. Tech Stack

| Bagian | Pilihan |
|---|---|
| Bahasa & Framework | **C#** dengan **ASP.NET Core MVC** (Razor Views). Lingkungan pemilik proyek memakai **.NET SDK 10.0.402**; target framework `net10.0`. |
| Tampilan | **HTML + CSS + JavaScript** murni di Razor Views. Styling lewat `wwwroot/css/site.css` dengan design token CSS variables. Tanpa Bootstrap/Tailwind. |
| Database | **MySQL/MariaDB — versi server 10.4.32-MariaDB** (XAMPP). Lihat bagian 9, wajib patuh batasan versi ini. |
| ORM | Entity Framework Core 9.0.x + **Pomelo.EntityFrameworkCore.MySql 9.0.0** (berjalan di `net10.0`). Lihat catatan kompatibilitas di bawah tabel. |
| Autentikasi | Cookie authentication + `PasswordHasher<T>`; otorisasi berbasis role/policy |
| QR Code | Pembuatan di server (QRCoder atau ZXing.Net); pemindaian kamera di browser (html5-qrcode atau ZXing-js) |
| Laporan | Cetak (halaman print CSS), PDF (QuestPDF), Excel (ClosedXML). Cek lisensi paket sebelum dipakai. |
| Ikon | SVG inline bergaya garis (lucide-style) sebagai partial view. Jangan memakai emoji. |
| Font | Inter (self-host di `wwwroot/fonts` atau Google Fonts) |
| Arsitektur | Monolit MVC: Controller → Service → DbContext. ViewModel untuk View, Entity untuk database. |

> **Catatan kompatibilitas EF Core dan Pomelo (penting):** per pengecekan terakhir, Pomelo belum merilis versi untuk EF Core 10. Pomelo 9.0.0 hanya menerima paket `Microsoft.EntityFrameworkCore.*` versi **9.0.x**. Karena itu:
> - Target aplikasi tetap `net10.0`, tetapi **semua paket EF Core** (`Microsoft.EntityFrameworkCore`, `.Design`, `.Relational`, `.Tools`) harus dipatok ke **9.0.x yang sama**. Jangan menambahkan paket EF Core 10 (juga yang masuk secara tidak langsung).
> - Jangan menyembunyikan peringatan NU1608/NU1107 dengan `NoWarn`. Aplikasi bisa gagal saat dijalankan dengan `MissingMethodException`.
> - Alternatif bila Pomelo tetap belum mendukung EF Core 10: fork **Microting.EntityFrameworkCore.MySql 10.0.x**. Jika dipakai, uji dulu koneksi ke MariaDB 10.4.32.
> - Dukungan EF Core 9 berakhir sekitar 10 November 2026. Untuk tugas akhir ini tidak masalah, tetapi catat di dokumentasi.
> - Versi paket lain jangan ditebak dari memori. Periksa dengan `dotnet add package` dan `dotnet list package`.

## 9. Referensi Desain & Identitas Visual

### Referensi Desain

- Tampilan mengikuti **prototype HTML INTI** yang diberikan pemilik proyek (file/lampiran terpisah). Cocokkan struktur sidebar, nama menu, tabel, modal, badge, dan alur klik dengan prototype tersebut.
- Jangan mengubah nama menu, urutan menu, istilah (Kontrak, Pembelian Aset, Sumber Perolehan, Tempat Penyimpanan), atau status tanpa persetujuan pemilik proyek.
- Hindari tampilan generik. Setiap keputusan visual harus punya alasan (hierarki, ritme, kontras).

### Identitas Visual

**Tema:** enterprise dashboard modern, minimalis, profesional. Banyak ruang kosong, tabel rapi, hierarki informasi jelas.

### Token warna (`:root` di `site.css`)

| Token | Nilai | Pemakaian |
|---|---|---|
| `--bg` | `#F1F4F9` | Latar halaman |
| `--surface` | `#FFFFFF` | Kartu, panel, modal |
| `--text` | `#0F1B33` | Teks utama |
| `--muted` | `#64718A` | Teks sekunder, label |
| `--border` | `#E2E7F0` | Garis, border tabel |
| `--navy` | `#0B2A5B` | Header sidebar |
| `--primary` | `#1D6BF3` | Tombol utama, aksen |
| `--primary-soft` | `#E8F0FE` | Latar badge info |
| `--nav-active` | gradasi `#0B4A99` ke `#0A9BE0` | Menu aktif |
| `--ok` / `--ok-soft` | `#12A150` / `#E3F6EA` | Sukses, Diserahkan, Masuk |
| `--warn` / `--warn-soft` | `#D98200` / `#FFF3DC` | Peringatan, Keluar |
| `--danger` / `--danger-soft` | `#D92D3A` / `#FDE8EA` | Error, Ditolak, hapus |

Sediakan juga nilai mode gelap dengan `@media (prefers-color-scheme: dark)`.

### Aturan komponen
- Font Inter. Sudut kartu 12–14 px, tombol 9–10 px. Bayangan sangat halus.
- Sidebar 260 px: blok atas navy (logo huruf "I" biru, teks "INTI", "INVENTARIS ASET TEKNOLOGI INFORMASI"), badan putih, label bagian abu-abu huruf kapital, menu berikon, menu aktif berlatar gradasi biru dengan teks putih.
- Badge status: Diajukan (biru), Diserahkan (hijau), Ditolak (merah). Jenis sumber: Kontrak (biru), Pembelian Aset (abu-abu). Peran: Admin (biru), Pengguna (abu-abu), Pengawas (kuning). Jenis transaksi: Masuk (hijau), Keluar (oranye).
- Komponen reusable (partial view / tag helper): tombol, input, dropdown, kartu statistik, badge, tabel, tab, modal (form, konfirmasi, detail), toast, empty state.
- Kontras teks minimal WCAG AA. Target sentuh minimal 44 px pada layar kecil.

### Larangan gaya
- Jangan memakai emoji di UI, heading, atau tombol.
- Jangan memakai gradien neon, glow berlebihan, atau animasi yang mengganggu. Transisi 150–300 ms.

## 10. Struktur Halaman & Navigasi

Semua peran memakai layout desktop yang sama (sidebar kiri + top bar). Layout tetap responsif di layar kecil (sidebar menjadi menu geser). Menu dibangun dari role pengguna yang login.

### Admin
| Bagian | Menu | Route |
|---|---|---|
| MENU UTAMA | Dashboard | `/dashboard` |
| MASTER DATA | Layanan | `/layanan` |
| | Jenis Perangkat | `/jenis-perangkat` |
| | Sumber Perolehan | `/sumber-perolehan` |
| | Tempat Penyimpanan | `/tempat-penyimpanan` |
| PENGELOLAAN ASET | Peralatan & Barang Masuk | `/peralatan` |
| | Pengajuan & Barang Keluar | `/pengajuan` |
| RIWAYAT & LAPORAN | Riwayat Transaksi | `/riwayat` |
| | Laporan Inventaris | `/laporan` |
| PENGATURAN SISTEM | Manajemen Pengguna | `/pengguna` |

### Pengguna (Teknisi Layanan)
MENU UTAMA: Dashboard. PENGAJUAN PERANGKAT: Stok Perangkat (`/stok`), Buat Pengajuan (`/pengajuan/buat`), Pengajuan Saya (`/pengajuan`).

### Pengawas (hanya lihat)
MENU UTAMA: Dashboard. PEMANTAUAN ASET: Data Peralatan (`/peralatan`), Pengajuan & Barang Keluar (`/pengajuan`). RIWAYAT & LAPORAN: Riwayat Transaksi, Laporan Inventaris.

### Halaman publik
`/login` (layout dua kolom: panel gradasi biru + kartu form), `/logout`, halaman "Akses Ditolak" (403), halaman 404.

Pengawas memakai action/view yang sama dengan Admin untuk halaman lihat, tetapi tombol aksi (tambah, edit, hapus, tinjau, tolak, proses, catat barang masuk, cek batch) tidak dirender **dan** endpoint aksinya tetap ditolak di server.

## 11. Model Data & Konstanta

Satu entity per tabel di `/Models/Entities`. Contoh inti:

```csharp
public class JenisPerangkat
{
    public int Id { get; set; }
    public string Kode { get; set; } = "";              // CT-001 (otomatis, unik)
    public string? KodeInventarisPerusahaan { get; set; }
    public string Nama { get; set; } = "";
    public string? Merek { get; set; }
    public string Satuan { get; set; } = "Unit";        // Unit/Meter/Pcs/Roll/Set
    public string? Spesifikasi { get; set; }
    public int LayananId { get; set; }
    public Layanan Layanan { get; set; } = null!;
}

public class BatchMasuk
{
    public int Id { get; set; }
    public string KodeBatch { get; set; } = "";         // isi QR, unik
    public int PeralatanId { get; set; }
    public DateOnly TanggalMasuk { get; set; }
    public int TempatPenyimpananId { get; set; }
    public int JumlahMasuk { get; set; }
    public int SisaStok { get; set; }
    public string? FotoPath { get; set; }
    public string? NoDokumen { get; set; }
    public string? Catatan { get; set; }
    public int DicatatOleh { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

Konstanta terpusat (`/Constants`):

```csharp
public static class Peran { public const string Admin = "Admin", Pengguna = "Pengguna", Pengawas = "Pengawas"; }
public static class StatusPengajuan { public const string Diajukan = "Diajukan", Diserahkan = "Diserahkan", Ditolak = "Ditolak"; }
public static class JenisSumber { public const string Kontrak = "Kontrak", PembelianAset = "Pembelian Aset"; }
```

Daftar lengkap tabel dan kolom ada di bagian 5 dokumen ini.

## 12. Autentikasi & Otorisasi

- Login dengan username dan kata sandi. Tidak ada registrasi mandiri; akun dibuat Admin.
- Kata sandi disimpan sebagai hash (`PasswordHasher<T>`). Jangan pernah menyimpan atau menampilkan kata sandi asli.
- Cookie authentication dengan batas waktu tidak aktif yang diatur lewat konfigurasi.
- Otorisasi dengan `[Authorize(Roles = ...)]` atau policy. Terapkan `[ValidateAntiForgeryToken]` pada semua POST.
- **Filter data di server:** Pengguna hanya boleh membaca pengajuan miliknya sendiri (filter berdasarkan id pengguna dari klaim, bukan dari parameter URL).
- Pengguna tidak melihat sumber perolehan, batch, atau lokasi. Stok yang ditampilkan adalah akumulasi.
- "Lupa kata sandi": atur ulang dilakukan oleh Admin (tidak ada pemulihan lewat surel).
- Admin tidak boleh menghapus atau menonaktifkan dirinya sendiri, dan harus selalu ada minimal satu Admin aktif.

## 13. Database: MariaDB 10.4.32 (WAJIB DIPATUHI)

- Konfigurasikan provider dengan versi **eksplisit**, jangan `AutoDetect`:
  `UseMySql(connectionString, ServerVersion.Create(new Version(10, 4, 32), ServerType.MariaDb))`
- Gunakan charset `utf8mb4` dan collation `utf8mb4_unicode_ci`. Jangan memakai collation khusus MySQL 8 (mis. `utf8mb4_0900_ai_ci`).
- Hindari fitur yang tidak tersedia di MariaDB 10.4: tipe/fungsi khusus MySQL 8, `JSON` sebagai tipe asli (di MariaDB hanya alias `LONGTEXT`), dan sintaks khusus MySQL 8. Jangan menyimpan data inti dalam kolom JSON.
- Semua tabel memakai engine **InnoDB** dengan foreign key. Gunakan `DeleteBehavior.Restrict` untuk relasi master data.
- Gunakan **EF Core Migrations**. Sediakan juga skrip SQL pembuatan skema dan data awal (`/Database/schema.sql`, `/Database/seed.sql`) yang dapat dijalankan di phpMyAdmin XAMPP.
- Buat user database khusus aplikasi dengan hak seperlunya. Jangan memakai `root` tanpa kata sandi di konfigurasi.
- Connection string diambil dari **User Secrets (development)** atau **environment variable**, bukan dari file yang di-commit.
- **Pengurangan stok harus atomik** di dalam satu transaksi database. Gunakan update bersyarat:
  `UPDATE batch_masuk SET sisa_stok = sisa_stok - @n WHERE id = @id AND sisa_stok >= @n` dan pastikan baris terpengaruh = 1. Bila tidak, batalkan transaksi dan tampilkan pesan stok tidak cukup.
- Stok per jenis perangkat **dihitung** dari `SUM(sisa_stok)` batch. Jangan menyimpan stok sebagai satu angka terpisah.
- Nomor otomatis (kode perangkat, kode batch, nomor pengajuan, nomor transaksi) dibuat di dalam transaksi dengan indeks unik sebagai pengaman.
- Waktu: simpan `CreatedAt` dalam UTC, tampilkan dalam WIB (zona waktu dari konfigurasi). Tanggal murni memakai `DateOnly`.

## 14. Upload File, QR, dan Pemindaian

- Foto alat (barang masuk) dan foto bukti serah terima: validasi tipe (jpg/png/webp), batasi ukuran, ubah nama file menjadi nama acak, simpan di folder yang dikonfigurasi (di luar kode sumber). Jangan mempercayai nama file dari pengguna.
- Label QR: tampilkan QR (PNG/SVG), kode batch, nama perangkat, sumber, tanggal masuk, lokasi, jumlah. Sediakan halaman cetak label dengan CSS print.
- Pemindaian kamera di browser hanya berfungsi di **HTTPS**. Untuk pengujian dari HP di jaringan lokal, gunakan sertifikat pengembangan atau dev tunnel, dan dokumentasikan langkahnya di README.
- Jangan mengklaim integrasi scanner perangkat keras. Input dari scanner USB berperilaku seperti keyboard, jadi cukup fokuskan input kode.
- Isi QR hanya `kode_batch`. Semua detail diambil dari database. Wajib ada input kode manual sebagai cadangan.

## 15. Struktur Folder

```
/Constants            # Peran, StatusPengajuan, JenisSumber, TeksUi, pesan error
/Controllers          # AccountController, DashboardController, LayananController,
                      # JenisPerangkatController, SumberPerolehanController,
                      # TempatPenyimpananController, PeralatanController,
                      # PengajuanController, RiwayatController, LaporanController,
                      # PenggunaController
/Data                 # AppDbContext, Configurations, Migrations, Seeders
/Models
  /Entities           # entity database
  /ViewModels         # model untuk View
/Services             # PeralatanService, BatchService, PengajuanService,
                      # LaporanService, QrService, FileStorageService
/Views
  /Shared             # _Layout, _LoginLayout, _Sidebar, _Icon, _Modal, _Toast, _Badge
  /<NamaController>   # view per halaman
/wwwroot
  /css  /js  /fonts  /images
/Database             # schema.sql, seed.sql
```

## 16. Aturan Kode

- C# dengan nullable reference types aktif. Hindari `dynamic` dan `object` tanpa alasan.
- Controller tipis, logika bisnis di Service. ViewModel terpisah dari Entity.
- **Tidak ada hardcoding:** nilai dinamis (connection string, zona waktu, folder upload, batas ukuran file, batas waktu sesi, kata sandi awal seeder) diambil dari konfigurasi.
- Teks UI, pesan error, label status, dan opsi dropdown ditaruh di konstanta atau resource terpusat.
- Validasi di **server** untuk semua input (DataAnnotations atau FluentValidation) dan tampilkan pesan di bawah field. Validasi klien hanya pelengkap.
- Gunakan Razor encoding default untuk mencegah XSS; query lewat EF Core (terparameter).
- Gunakan `async/await` untuk operasi database dan file.
- Tampilkan toast untuk setiap hasil aksi (sukses, error, peringatan, info) dan empty state saat data kosong.
- Jangan menambah dependensi besar tanpa alasan; sebutkan alasannya di pesan commit.
- Komentar hanya untuk logika yang tidak jelas.
- Jalankan `dotnet build` dan uji alur utama sebelum menyatakan pekerjaan selesai.
- Sediakan README berisi cara menjalankan (XAMPP, connection string lewat User Secrets, migrasi, seeder) dan langkah menyalakan HTTPS untuk uji pemindaian dari HP.

## 17. Urutan Pengerjaan yang Disarankan

1. Setup proyek MVC, koneksi MariaDB 10.4.32, `site.css` dengan token, font, layout (sidebar, top bar), partial komponen.
2. Skema database, entity, migration, dan seeder data dummy (9 layanan, jenis perangkat, sumber, tempat, batch, pengajuan dengan tiga status, tiga akun contoh).
3. Login, logout, cookie auth, policy tiga peran, halaman 403.
4. Master data: Layanan, Tempat Penyimpanan, Jenis Perangkat (kode otomatis), Sumber Perolehan (tanggal kontrak).
5. Peralatan & Barang Masuk: daftar, detail, form barang masuk, pembuatan batch, label QR.
6. Pengajuan (Pengguna), peninjauan dan proses barang keluar (pindai QR, saran urutan tanggal masuk, foto bukti, pengurangan stok atomik).
7. Dashboard tiga peran, Riwayat Transaksi, Laporan Inventaris (cetak, Excel, PDF).
8. Manajemen Pengguna dan kartu Hak Akses.
9. Polishing: responsif, aksesibilitas, pengujian alur lengkap per peran, pengujian pemindaian dari HP, README.

## 18. Hal yang Tidak Boleh Dilakukan

- Menyimpan connection string, kata sandi, atau kunci rahasia di kode atau repository.
- Memakai fitur database yang tidak didukung MariaDB 10.4.32.
- Mengurangi stok tanpa transaksi atau tanpa pengecekan stok di server.
- Mengandalkan penyembunyian tombol sebagai satu-satunya pembatasan hak akses.
- Menghapus permanen data master yang sudah dipakai transaksi.
- Menambahkan metode prediksi, ranking, atau optimasi stok.
- Memakai emoji sebagai dekorasi atau mengubah identitas visual tanpa persetujuan pemilik proyek.
- Mengklaim kamera atau scanner terintegrasi bila belum benar-benar diuji.
- Menampilkan atau mencatat kata sandi asli di log.

## 19. Asumsi & Hal yang Belum Dikonfirmasi (ubah bila perlu)

- **Lingkup:** semester ini fokus pada fitur dan alur kerja. Metode penelitian lanjutan ditetapkan kemudian.
- **Versi .NET:** SDK 10.0.402 (`net10.0`) dengan EF Core 9.0.x dan Pomelo 9.0.0 (lihat catatan di bagian 8). Bila diganti ke Microting 10.0.x, uji dulu terhadap MariaDB 10.4.32.
- **Jenis kode:** QR Code (belum final dari pembimbing perusahaan). Jenis kode dan format label dibuat sebagai konfigurasi sehingga bisa diganti ke Code 128 tanpa mengubah alur.
- **Urutan tanggal masuk:** hanya peringatan, tidak diblokir. Perlu konfirmasi pembimbing.
- **Kode batch:** `B-yyyyMMdd-NNNN`, nomor urut per hari.
- **Lupa kata sandi:** diatur ulang oleh Admin. Batas sesi tidak aktif mengikuti konfigurasi.
- **Peran:** tiga peran (Admin, Pengguna, Pengawas). Admin dapat memakai HP untuk memindai. Peran Kepala Bagian tidak ada pada tahap ini.
- **Belum didukung:** kondisi perangkat dan nomor seri per unit, peminjaman dan pengembalian, serta koreksi salah input barang masuk. Perlu konfirmasi pembimbing.
- **Database:** wajib kompatibel dengan MariaDB 10.4.32 (tanpa fitur khusus MySQL 8).
- **Pemindaian kamera:** hanya berfungsi di HTTPS. Jangan mengklaim integrasi scanner perangkat keras bila belum diuji.
- **Kunci data:** pengajuan berstatus Diserahkan atau Ditolak tidak dapat diubah.
- **Data awal:** dummy, bukan data perusahaan sebenarnya. Deployment awal lokal (XAMPP) untuk demonstrasi.
