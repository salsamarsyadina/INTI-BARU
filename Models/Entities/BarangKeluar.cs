namespace Inti.Models.Entities;

public class BarangKeluar
{
    public int Id { get; set; }
    public string NoTransaksi { get; set; } = string.Empty; // e.g. OUT-2026-0001
    public int PengajuanId { get; set; }
    public Pengajuan Pengajuan { get; set; } = null!;
    public DateOnly TanggalKeluar { get; set; }
    public int LayananId { get; set; }
    public Layanan Layanan { get; set; } = null!;
    public string FotoBuktiPath { get; set; } = string.Empty;
    public int DicatatOleh { get; set; }
    public Pengguna Pencatat { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BarangKeluarDetail> Details { get; set; } = new List<BarangKeluarDetail>();
}

