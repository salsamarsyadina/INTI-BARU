namespace Inti.Models.Entities;

public class BatchMasuk
{
    public int Id { get; set; }
    public string KodeBatch { get; set; } = string.Empty; // Unique QR content, e.g. B-yyyyMMdd-NNNN
    public int PeralatanId { get; set; }
    public Peralatan Peralatan { get; set; } = null!;
    public DateOnly TanggalMasuk { get; set; }
    public int TempatPenyimpananId { get; set; }
    public TempatPenyimpanan TempatPenyimpanan { get; set; } = null!;
    public int JumlahMasuk { get; set; }
    public int SisaStok { get; set; }
    public string? FotoPath { get; set; }
    public string? NoDokumen { get; set; }
    public string? Catatan { get; set; }
    public int DicatatOleh { get; set; }
    public Pengguna Pencatat { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BarangKeluarDetail> BarangKeluarDetailList { get; set; } = new List<BarangKeluarDetail>();
}

