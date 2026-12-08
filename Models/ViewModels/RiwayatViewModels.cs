namespace Inti.Models.ViewModels;

public class TransaksiItemDto
{
    public DateOnly Tanggal { get; set; }
    public DateTime WaktuPencatatan { get; set; }
    public string JenisTransaksi { get; set; } = string.Empty; // Masuk / Keluar
    public string KodeBatch { get; set; } = string.Empty;
    public string KodePerangkat { get; set; } = string.Empty;
    public int JenisPerangkatId { get; set; }
    public string NamaPerangkat { get; set; } = string.Empty;
    public string NamaLayanan { get; set; } = string.Empty;
    public int LayananId { get; set; }
    public string NamaSumber { get; set; } = string.Empty;
    public string JenisSumber { get; set; } = string.Empty;
    public int Jumlah { get; set; }
    public string Satuan { get; set; } = "Unit";
    public string? Keterangan { get; set; }
    public string? Lokasi { get; set; }
    public string? NoDokumen { get; set; }
    public bool MelanggarUrutan { get; set; }
    public int SisaStok { get; set; }
    public string NamaPenerima { get; set; } = "-";
}

