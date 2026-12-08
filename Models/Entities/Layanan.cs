
namespace Inti.Models.Entities;

public class Layanan
{
    public int Id { get; set; }
    public string KodeAwalan { get; set; } = string.Empty;
    public string NamaLayanan { get; set; } = string.Empty;
    public string? Keterangan { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<JenisPerangkat> JenisPerangkatList { get; set; } = new List<JenisPerangkat>();
    public ICollection<SumberPerolehan> SumberPerolehanList { get; set; } = new List<SumberPerolehan>();
    public ICollection<Pengguna> PenggunaList { get; set; } = new List<Pengguna>();
    public ICollection<Pengajuan> PengajuanList { get; set; } = new List<Pengajuan>();
    public ICollection<BarangKeluar> BarangKeluarList { get; set; } = new List<BarangKeluar>();
}
