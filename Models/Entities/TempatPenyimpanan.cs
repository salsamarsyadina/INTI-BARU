namespace Inti.Models.Entities;

public class TempatPenyimpanan
{
    public int Id { get; set; }
    public string NamaTempat { get; set; } = string.Empty;
    public string? Keterangan { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BatchMasuk> BatchMasukList { get; set; } = new List<BatchMasuk>();
}

