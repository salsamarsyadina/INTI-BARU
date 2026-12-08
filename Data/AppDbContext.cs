
using Inti.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inti.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Layanan> Layanan => Set<Layanan>();
    public DbSet<TempatPenyimpanan> TempatPenyimpanan => Set<TempatPenyimpanan>();
    public DbSet<JenisPerangkat> JenisPerangkat => Set<JenisPerangkat>();
    public DbSet<SumberPerolehan> SumberPerolehan => Set<SumberPerolehan>();
    public DbSet<Peralatan> Peralatan => Set<Peralatan>();
    public DbSet<Pengguna> Pengguna => Set<Pengguna>();
    public DbSet<BatchMasuk> BatchMasuk => Set<BatchMasuk>();
    public DbSet<Pengajuan> Pengajuan => Set<Pengajuan>();
    public DbSet<PengajuanDetail> PengajuanDetail => Set<PengajuanDetail>();
    public DbSet<BarangKeluar> BarangKeluar => Set<BarangKeluar>();
    public DbSet<BarangKeluarDetail> BarangKeluarDetail => Set<BarangKeluarDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Layanan
        modelBuilder.Entity<Layanan>(entity =>
        {
            entity.ToTable("layanan");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KodeAwalan).HasColumnName("kode_awalan").HasMaxLength(10).IsRequired();
            entity.Property(e => e.NamaLayanan).HasColumnName("nama_layanan").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Keterangan).HasColumnName("keterangan").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.KodeAwalan).IsUnique();
            entity.HasIndex(e => e.NamaLayanan).IsUnique();
        });

        // TempatPenyimpanan
        modelBuilder.Entity<TempatPenyimpanan>(entity =>
        {
            entity.ToTable("tempat_penyimpanan");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NamaTempat).HasColumnName("nama_tempat").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Keterangan).HasColumnName("keterangan").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.NamaTempat).IsUnique();
        });

        // JenisPerangkat
        modelBuilder.Entity<JenisPerangkat>(entity =>
        {
            entity.ToTable("jenis_perangkat");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KodePerangkat).HasColumnName("kode_perangkat").HasMaxLength(50).IsRequired();
            entity.Property(e => e.KodeInventarisPerusahaan).HasColumnName("kode_inventaris_perusahaan").HasMaxLength(100);
            entity.Property(e => e.NamaPerangkat).HasColumnName("nama_perangkat").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Merek).HasColumnName("merek").HasMaxLength(100);
            entity.Property(e => e.Satuan).HasColumnName("satuan").HasMaxLength(50).IsRequired().HasDefaultValue("Unit");
            entity.Property(e => e.Spesifikasi).HasColumnName("spesifikasi").HasColumnType("text");
            entity.Property(e => e.LayananId).HasColumnName("layanan_id").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.KodePerangkat).IsUnique();

            entity.HasOne(e => e.Layanan)
                .WithMany(l => l.JenisPerangkatList)
                .HasForeignKey(e => e.LayananId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SumberPerolehan
        modelBuilder.Entity<SumberPerolehan>(entity =>
        {
            entity.ToTable("sumber_perolehan");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.JenisSumber).HasColumnName("jenis_sumber").HasMaxLength(50).IsRequired();
            entity.Property(e => e.NamaSumber).HasColumnName("nama_sumber").HasMaxLength(200).IsRequired();
            entity.Property(e => e.NomorDokumen).HasColumnName("nomor_dokumen").HasMaxLength(100);
            entity.Property(e => e.InfoAsal).HasColumnName("info_asal").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Vendor).HasColumnName("vendor").HasMaxLength(150);
            entity.Property(e => e.LayananId).HasColumnName("layanan_id").IsRequired();
            entity.Property(e => e.TanggalMulai).HasColumnName("tanggal_mulai");
            entity.Property(e => e.TanggalBerakhir).HasColumnName("tanggal_berakhir");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasOne(e => e.Layanan)
                .WithMany(l => l.SumberPerolehanList)
                .HasForeignKey(e => e.LayananId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Peralatan
        modelBuilder.Entity<Peralatan>(entity =>
        {
            entity.ToTable("peralatan");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.JenisPerangkatId).HasColumnName("jenis_perangkat_id").IsRequired();
            entity.Property(e => e.SumberPerolehanId).HasColumnName("sumber_perolehan_id").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => new { e.JenisPerangkatId, e.SumberPerolehanId }).IsUnique();

            entity.HasOne(e => e.JenisPerangkat)
                .WithMany(j => j.PeralatanList)
                .HasForeignKey(e => e.JenisPerangkatId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SumberPerolehan)
                .WithMany(s => s.PeralatanList)
                .HasForeignKey(e => e.SumberPerolehanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Pengguna
        modelBuilder.Entity<Pengguna>(entity =>
        {
            entity.ToTable("pengguna");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NamaLengkap).HasColumnName("nama_lengkap").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Peran).HasColumnName("peran").HasMaxLength(50).IsRequired();
            entity.Property(e => e.LayananId).HasColumnName("layanan_id");
            entity.Property(e => e.Jabatan).HasColumnName("jabatan").HasMaxLength(100);
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.Username).IsUnique();

            entity.HasOne(e => e.Layanan)
                .WithMany(l => l.PenggunaList)
                .HasForeignKey(e => e.LayananId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // BatchMasuk
        modelBuilder.Entity<BatchMasuk>(entity =>
        {
            entity.ToTable("batch_masuk");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KodeBatch).HasColumnName("kode_batch").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PeralatanId).HasColumnName("peralatan_id").IsRequired();
            entity.Property(e => e.TanggalMasuk).HasColumnName("tanggal_masuk").IsRequired();
            entity.Property(e => e.TempatPenyimpananId).HasColumnName("tempat_penyimpanan_id").IsRequired();
            entity.Property(e => e.JumlahMasuk).HasColumnName("jumlah_masuk").IsRequired();
            entity.Property(e => e.SisaStok).HasColumnName("sisa_stok").IsRequired();
            entity.Property(e => e.FotoPath).HasColumnName("foto_path").HasMaxLength(255);
            entity.Property(e => e.NoDokumen).HasColumnName("no_dokumen").HasMaxLength(100);
            entity.Property(e => e.Catatan).HasColumnName("catatan").HasMaxLength(255);
            entity.Property(e => e.DicatatOleh).HasColumnName("dicatat_oleh").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.KodeBatch).IsUnique();
            entity.HasIndex(e => new { e.PeralatanId, e.TanggalMasuk });

            entity.HasOne(e => e.Peralatan)
                .WithMany(p => p.BatchMasukList)
                .HasForeignKey(e => e.PeralatanId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TempatPenyimpanan)
                .WithMany(t => t.BatchMasukList)
                .HasForeignKey(e => e.TempatPenyimpananId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Pencatat)
                .WithMany(u => u.BatchMasukDicatatList)
                .HasForeignKey(e => e.DicatatOleh)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Pengajuan
        modelBuilder.Entity<Pengajuan>(entity =>
        {
            entity.ToTable("pengajuan");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NoPengajuan).HasColumnName("no_pengajuan").HasMaxLength(50).IsRequired();
            entity.Property(e => e.TanggalPengajuan).HasColumnName("tanggal_pengajuan").IsRequired();
            entity.Property(e => e.PenggunaId).HasColumnName("pengguna_id").IsRequired();
            entity.Property(e => e.LayananId).HasColumnName("layanan_id").IsRequired();
            entity.Property(e => e.Keperluan).HasColumnName("keperluan").HasColumnType("text").IsRequired();
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50).IsRequired().HasDefaultValue("Diajukan");
            entity.Property(e => e.AlasanPenolakan).HasColumnName("alasan_penolakan").HasMaxLength(255);
            entity.Property(e => e.DitinjauOleh).HasColumnName("ditinjau_oleh");
            entity.Property(e => e.TanggalSerah).HasColumnName("tanggal_serah");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.NoPengajuan).IsUnique();

            entity.HasOne(e => e.Pengguna)
                .WithMany(u => u.PengajuanDibuatList)
                .HasForeignKey(e => e.PenggunaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Layanan)
                .WithMany(l => l.PengajuanList)
                .HasForeignKey(e => e.LayananId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Peninjau)
                .WithMany(u => u.PengajuanDitinjauList)
                .HasForeignKey(e => e.DitinjauOleh)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PengajuanDetail
        modelBuilder.Entity<PengajuanDetail>(entity =>
        {
            entity.ToTable("pengajuan_detail");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PengajuanId).HasColumnName("pengajuan_id").IsRequired();
            entity.Property(e => e.JenisPerangkatId).HasColumnName("jenis_perangkat_id").IsRequired();
            entity.Property(e => e.JumlahDiminta).HasColumnName("jumlah_diminta").IsRequired();

            entity.HasOne(e => e.Pengajuan)
                .WithMany(p => p.Details)
                .HasForeignKey(e => e.PengajuanId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.JenisPerangkat)
                .WithMany(j => j.PengajuanDetailList)
                .HasForeignKey(e => e.JenisPerangkatId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // BarangKeluar
        modelBuilder.Entity<BarangKeluar>(entity =>
        {
            entity.ToTable("barang_keluar");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NoTransaksi).HasColumnName("no_transaksi").HasMaxLength(50).IsRequired();
            entity.Property(e => e.PengajuanId).HasColumnName("pengajuan_id").IsRequired();
            entity.Property(e => e.TanggalKeluar).HasColumnName("tanggal_keluar").IsRequired();
            entity.Property(e => e.LayananId).HasColumnName("layanan_id").IsRequired();
            entity.Property(e => e.FotoBuktiPath).HasColumnName("foto_bukti_path").HasMaxLength(255).IsRequired();
            entity.Property(e => e.DicatatOleh).HasColumnName("dicatat_oleh").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasIndex(e => e.NoTransaksi).IsUnique();

            entity.HasOne(e => e.Pengajuan)
                .WithOne(p => p.BarangKeluar)
                .HasForeignKey<BarangKeluar>(e => e.PengajuanId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Layanan)
                .WithMany(l => l.BarangKeluarList)
                .HasForeignKey(e => e.LayananId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Pencatat)
                .WithMany(u => u.BarangKeluarDicatatList)
                .HasForeignKey(e => e.DicatatOleh)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // BarangKeluarDetail
        modelBuilder.Entity<BarangKeluarDetail>(entity =>
        {
            entity.ToTable("barang_keluar_detail");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BarangKeluarId).HasColumnName("barang_keluar_id").IsRequired();
            entity.Property(e => e.BatchId).HasColumnName("batch_id").IsRequired();
            entity.Property(e => e.JumlahKeluar).HasColumnName("jumlah_keluar").IsRequired();
            entity.Property(e => e.MelanggarUrutan).HasColumnName("melanggar_urutan").IsRequired().HasDefaultValue(false);
            entity.Property(e => e.AlasanPelanggaran).HasColumnName("alasan_pelanggaran").HasMaxLength(255);

            entity.HasOne(e => e.BarangKeluar)
                .WithMany(b => b.Details)
                .HasForeignKey(e => e.BarangKeluarId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Batch)
                .WithMany(b => b.BarangKeluarDetailList)
                .HasForeignKey(e => e.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
