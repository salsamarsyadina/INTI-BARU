namespace Inti.Models.Entities;

public class SumberPerolehan
{
    public int Id { get; set; }
    public string JenisSumber { get; set; } = string.Empty; // Kontrak / Pembelian Aset
    public string NamaSumber { get; set; } = string.Empty;
    public string? NomorDokumen { get; set; }
    public string InfoAsal { get; set; } = string.Empty;
    public string? Vendor { get; set; }
    public int LayananId { get; set; }
    public Layanan Layanan { get; set; } = null!;
    public DateOnly? TanggalMulai { get; set; }
    public DateOnly? TanggalBerakhir { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Peralatan> PeralatanList { get; set; } = new List<Peralatan>();
}

