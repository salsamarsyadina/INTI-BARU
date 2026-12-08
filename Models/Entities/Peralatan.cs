namespace Inti.Models.Entities;

public class Peralatan
{
    public int Id { get; set; }
    public int JenisPerangkatId { get; set; }
    public JenisPerangkat JenisPerangkat { get; set; } = null!;
    public int SumberPerolehanId { get; set; }
    public SumberPerolehan SumberPerolehan { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BatchMasuk> BatchMasukList { get; set; } = new List<BatchMasuk>();
}

