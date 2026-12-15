namespace LmsLinq.Models;

public sealed class SectionMeetingSlot
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public char DayCode { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    // Navigations
    public Section Section { get; set; } = null!;

    public override string ToString() => $"Meet {DayCode} {StartTime}-{EndTime} Section={SectionId}";
}
