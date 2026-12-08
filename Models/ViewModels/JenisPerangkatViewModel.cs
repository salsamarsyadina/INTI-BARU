using Inti.Models.Entities;

namespace Inti.Models.ViewModels;

public class JenisPerangkatItemDto
{
    public int Id { get; set; }
    public string KodePerangkat { get; set; } = string.Empty;
    public string? KodeInventarisPerusahaan { get; set; }
    public string NamaPerangkat { get; set; } = string.Empty;
    public string? Merek { get; set; }
    public string Satuan { get; set; } = "Unit";
    public string? Spesifikasi { get; set; }
    public int LayananId { get; set; }
    public string NamaLayanan { get; set; } = string.Empty;
    public string KodeAwalanLayanan { get; set; } = string.Empty;
    public int TotalStok { get; set; }
}

