namespace LmsLinq.Models;

public sealed class AssessmentQuestion
{
    public long Id { get; set; }
    public long AssessmentId { get; set; }
    public long QuestionId { get; set; }
    public decimal Points { get; set; }
    public short SortOrder { get; set; }

    // Navigations
    public Assessment Assessment { get; set; } = null!;
    public Question Question { get; set; } = null!;

    public override string ToString() => $"AQ AssessmentId={AssessmentId} Q={QuestionId} Points={Points}";
}
