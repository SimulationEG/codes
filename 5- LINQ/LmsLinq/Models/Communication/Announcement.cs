namespace LmsLinq.Models;

public sealed class Announcement
{
    public long Id { get; set; }
    public long? SectionId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public byte Status { get; set; }

    // Navigations
    public Section? Section { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public override string ToString() => $"{Title} (Id={Id}, Status={Status})";
}
