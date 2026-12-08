namespace Inti.Models.Entities;

public class BarangKeluarDetail
{
    public int Id { get; set; }
    public int BarangKeluarId { get; set; }
    public BarangKeluar BarangKeluar { get; set; } = null!;
    public int BatchId { get; set; }
    public BatchMasuk Batch { get; set; } = null!;
    public int JumlahKeluar { get; set; }
    public bool MelanggarUrutan { get; set; } = false;
    public string? AlasanPelanggaran { get; set; }
}

