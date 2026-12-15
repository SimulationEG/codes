namespace LmsLinq.Models;

public sealed class AssessmentType
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal? DefaultWeightPercent { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public byte DefaultMaximumAttempts { get; set; }
    public bool IsProctored { get; set; }

    // Navigations
    public List<Assessment> Assessments { get; set; } = [];

    public override string ToString() => $"{Code} — {Name}";
}
