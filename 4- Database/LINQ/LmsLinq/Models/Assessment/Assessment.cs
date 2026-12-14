namespace LmsLinq.Models;

public sealed class Assessment
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public byte AssessmentTypeId { get; set; }
    public string Title { get; set; } = "";
    public string? Instructions { get; set; }
    public decimal MaximumScore { get; set; }
    public decimal WeightPercent { get; set; }
    public byte MaximumAttempts { get; set; } = 1;
    public short? DurationMinutes { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public DateTime? AvailableUntilUtc { get; set; }
    public bool IsPublished { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

