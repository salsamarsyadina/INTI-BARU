using Inti.Models.Entities;

namespace Inti.Models.ViewModels;

public class BuatPengajuanItemInput
{
    public int JenisPerangkatId { get; set; }
    public int JumlahDiminta { get; set; }
}

public class BuatPengajuanInputModel
{
    public string Keperluan { get; set; } = string.Empty;
    public List<BuatPengajuanItemInput> Items { get; set; } = new();
}

public class TolakPengajuanInputModel
{
    public int PengajuanId { get; set; }
    public string AlasanPenolakan { get; set; } = string.Empty;
}

public class ItemKeluarBatchInput
{
    public int BatchId { get; set; }
    public int JumlahKeluar { get; set; }
    public bool MelanggarUrutan { get; set; }
    public string? AlasanPelanggaran { get; set; }
}

public class ProsesBarangKeluarInputModel
{
    public int PengajuanId { get; set; }
    public DateOnly TanggalKeluar { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public IFormFile FotoBukti { get; set; } = null!;
    public List<ItemKeluarBatchInput> Items { get; set; } = new();
}

public class StokPerangkatDto
{
    public int Id { get; set; }
    public string KodePerangkat { get; set; } = string.Empty;
    public string NamaPerangkat { get; set; } = string.Empty;
    public string? Merek { get; set; }
    public string NamaLayanan { get; set; } = string.Empty;
    public string Satuan { get; set; } = "Unit";
    public int TotalStok { get; set; }
    public bool IsAvailable => TotalStok > 0;
}

