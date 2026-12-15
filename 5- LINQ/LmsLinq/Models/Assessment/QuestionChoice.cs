namespace LmsLinq.Models;

public sealed class QuestionChoice
{
    public long Id { get; set; }
    public long QuestionId { get; set; }
    public string ChoiceText { get; set; } = "";
    public bool IsCorrect { get; set; }
    public short SortOrder { get; set; }

    // Navigations
    public Question Question { get; set; } = null!;
    public List<AttemptAnswer> SelectedInAnswers { get; set; } = [];

    public override string ToString() => $"Choice {SortOrder}: {(ChoiceText.Length > 40 ? ChoiceText[..40] + "…" : ChoiceText)} Correct={IsCorrect}";
}
