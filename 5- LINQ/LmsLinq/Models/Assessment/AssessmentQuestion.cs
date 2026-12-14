namespace LmsLinq.Models;

public sealed class AssessmentQuestion
{
    public long Id { get; set; }
    public long AssessmentId { get; set; }
    public long QuestionId { get; set; }
    public decimal Points { get; set; }
    public short SortOrder { get; set; }
}

