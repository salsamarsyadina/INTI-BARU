namespace Inti.Models.Entities;

public class JenisPerangkat
{
    public int Id { get; set; }
    public string KodePerangkat { get; set; } = string.Empty; // e.g. CT-001
    public string? KodeInventarisPerusahaan { get; set; }
    public string NamaPerangkat { get; set; } = string.Empty;
    public string? Merek { get; set; }
    public string Satuan { get; set; } = "Unit";
    public string? Spesifikasi { get; set; }
    public int LayananId { get; set; }
    public Layanan Layanan { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Peralatan> PeralatanList { get; set; } = new List<Peralatan>();
    public ICollection<PengajuanDetail> PengajuanDetailList { get; set; } = new List<PengajuanDetail>();
}

