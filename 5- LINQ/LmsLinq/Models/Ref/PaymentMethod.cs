namespace LmsLinq.Models;

public sealed class PaymentMethod
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool RequiresReference { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public bool IsOnline { get; set; }

    // Navigations
    public List<Payment> Payments { get; set; } = [];

    public override string ToString() => $"{Code} — {Name}";
}
