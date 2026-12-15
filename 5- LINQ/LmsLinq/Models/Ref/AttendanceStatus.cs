namespace LmsLinq.Models;

public sealed class AttendanceStatus
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool CountsAsPresent { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public bool RequiresReason { get; set; }

    // Navigations
    public List<AttendanceRecord> Records { get; set; } = [];

    public override string ToString() => $"{Code} — {Name}";
}
