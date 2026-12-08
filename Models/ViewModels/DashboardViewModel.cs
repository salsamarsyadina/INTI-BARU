using Inti.Models.Entities;

namespace Inti.Models.ViewModels;

public class DashboardViewModel
{
    public string UserRole { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string? NamaLayanan { get; set; }

    // Admin & Pengawas Stats
    public int TotalJenisPerangkat { get; set; }
    public int TotalBarangMasuk { get; set; }
    public int TotalBarangKeluar { get; set; }
    public int TotalPengajuanMenunggu { get; set; }

    // Pengguna Stats
    public int TotalPengajuanSaya { get; set; }
    public int PengajuanSayaDiajukan { get; set; }
    public int PengajuanSayaDiserahkan { get; set; }
    public int PengajuanSayaDitolak { get; set; }

    // Lists
    public List<Pengajuan> PengajuanMenungguList { get; set; } = new();
    public List<Pengajuan> PengajuanTerbaruList { get; set; } = new();
    public List<BatchMasuk> BatchMasukTerbaruList { get; set; } = new();
    public List<BarangKeluar> BarangKeluarTerbaruList { get; set; } = new();
}

