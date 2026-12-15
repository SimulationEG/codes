namespace LmsLinq.Models;

public sealed class InvoiceItem
{
    public long Id { get; set; }
    public long InvoiceId { get; set; }
    public string Description { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? LineAmount { get; set; }
    public long? EnrollmentId { get; set; }
    public byte ItemType { get; set; }

    // Navigations
    public Invoice Invoice { get; set; } = null!;
    public Enrollment? Enrollment { get; set; }

    public override string ToString() => $"Item {Description} Qty={Quantity} @{UnitPrice}";
}
