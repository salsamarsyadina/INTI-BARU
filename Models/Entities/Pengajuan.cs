namespace Inti.Models.Entities;

public class Pengajuan
{
    public int Id { get; set; }
    public string NoPengajuan { get; set; } = string.Empty; // e.g. PGJ-2026-0001
    public DateOnly TanggalPengajuan { get; set; }
    public int PenggunaId { get; set; }
    public Pengguna Pengguna { get; set; } = null!;
    public int LayananId { get; set; }
    public Layanan Layanan { get; set; } = null!;
    public string Keperluan { get; set; } = string.Empty;
    public string Status { get; set; } = "Diajukan"; // Diajukan / Diserahkan / Ditolak
    public string? AlasanPenolakan { get; set; }
    public int? DitinjauOleh { get; set; }
    public Pengguna? Peninjau { get; set; }
    public DateOnly? TanggalSerah { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PengajuanDetail> Details { get; set; } = new List<PengajuanDetail>();
    public BarangKeluar? BarangKeluar { get; set; }
}

