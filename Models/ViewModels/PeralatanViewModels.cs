using Inti.Models.Entities;

namespace Inti.Models.ViewModels;

public class PeralatanListItemDto
{
    public int Id { get; set; }
    public int JenisPerangkatId { get; set; }
    public string KodePerangkat { get; set; } = string.Empty;
    public string NamaPerangkat { get; set; } = string.Empty;
    public string Satuan { get; set; } = "Unit";
    public string NamaLayanan { get; set; } = string.Empty;
    public int LayananId { get; set; }
    public int SumberPerolehanId { get; set; }
    public string NamaSumber { get; set; } = string.Empty;
    public string JenisSumber { get; set; } = string.Empty;
    public int TotalSisaStok { get; set; }
    public int BatchAktifCount { get; set; }
}

public class CatatBarangMasukInputModel
{
    public int JenisPerangkatId { get; set; }
    public int SumberPerolehanId { get; set; }
    public DateOnly TanggalMasuk { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int TempatPenyimpananId { get; set; }
    public int JumlahMasuk { get; set; }
    public string? NoDokumen { get; set; }
    public string? Catatan { get; set; }
    public IFormFile? FotoAlat { get; set; }
}

public class LabelQrDto
{
    public string KodeBatch { get; set; } = string.Empty;
    public string NamaPerangkat { get; set; } = string.Empty;
    public string KodePerangkat { get; set; } = string.Empty;
    public string NamaSumber { get; set; } = string.Empty;
    public string JenisSumber { get; set; } = string.Empty;
    public DateOnly TanggalMasuk { get; set; }
    public string NamaTempat { get; set; } = string.Empty;
    public int JumlahMasuk { get; set; }
    public int SisaStok { get; set; }
    public string Satuan { get; set; } = "Unit";
    public string SvgQr { get; set; } = string.Empty;
    public string RawQrContent { get; set; } = string.Empty;
}

