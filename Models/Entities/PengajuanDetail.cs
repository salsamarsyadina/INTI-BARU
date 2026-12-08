namespace Inti.Models.Entities;

public class PengajuanDetail
{
    public int Id { get; set; }
    public int PengajuanId { get; set; }
    public Pengajuan Pengajuan { get; set; } = null!;
    public int JenisPerangkatId { get; set; }
    public JenisPerangkat JenisPerangkat { get; set; } = null!;
    public int JumlahDiminta { get; set; }
}

