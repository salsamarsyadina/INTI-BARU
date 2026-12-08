namespace Inti.Models.ViewModels;

public class LaporanStokRincianSumberDto
{
    public int SumberId { get; set; }
    public string NamaSumber { get; set; } = string.Empty;
    public string JenisSumber { get; set; } = string.Empty;
    public string? NomorDokumen { get; set; }

    public int TotalMasuk { get; set; }
    public int TotalKeluar { get; set; }
    public int SisaStok { get; set; }

    public int JumlahBatchAktif { get; set; }
}

public class LaporanStokPerangkatIndukDto
{
    public int JenisPerangkatId { get; set; }
    public string KodePerangkat { get; set; } = string.Empty;
    public string NamaPerangkat { get; set; } = string.Empty;
    public string? Merek { get; set; }
    public string NamaLayanan { get; set; } = string.Empty;
    public string Satuan { get; set; } = "Unit";
    public int TotalAkumulasiStok { get; set; }
    public List<LaporanStokRincianSumberDto> RincianSumberList { get; set; } = new();
}

public class LaporanViewModel
{
    public string ActiveTab { get; set; } = "stok";
    public List<LaporanStokPerangkatIndukDto> StokList { get; set; } = new();
    public List<TransaksiItemDto> RiwayatList { get; set; } = new();
    public List<TransaksiItemDto> MasukList { get; set; } = new();
    public List<TransaksiItemDto> KeluarList { get; set; } = new();
    public DateOnly? DariTanggal { get; set; }
    public DateOnly? SampaiTanggal { get; set; }

    public int? SelectedLayananId { get; set; }
}

