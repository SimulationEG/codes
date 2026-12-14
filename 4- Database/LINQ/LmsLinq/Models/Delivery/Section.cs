namespace LmsLinq.Models;

public sealed class Section
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public int TermId { get; set; }
    public string SectionCode { get; set; } = "";
    public short Capacity { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte DeliveryMode { get; set; }
    public byte Status { get; set; }
}

