namespace CinemaApp.Models;

public class Review
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int MovieId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public bool? IsSpoiler { get; set; }
    public string? Language { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
