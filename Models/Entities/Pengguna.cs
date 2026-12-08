namespace Inti.Models.Entities;

public class Pengguna
{
    public int Id { get; set; }
    public string NamaLengkap { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Peran { get; set; } = string.Empty; // Admin / Pengguna / Pengawas
    public int? LayananId { get; set; }
    public Layanan? Layanan { get; set; }
    public string? Jabatan { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BatchMasuk> BatchMasukDicatatList { get; set; } = new List<BatchMasuk>();
    public ICollection<Pengajuan> PengajuanDibuatList { get; set; } = new List<Pengajuan>();
    public ICollection<Pengajuan> PengajuanDitinjauList { get; set; } = new List<Pengajuan>();
    public ICollection<BarangKeluar> BarangKeluarDicatatList { get; set; } = new List<BarangKeluar>();
}

