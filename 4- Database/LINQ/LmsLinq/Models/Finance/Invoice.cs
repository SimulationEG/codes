namespace LmsLinq.Models;

public sealed class Invoice
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long StudentId { get; set; }
    public int TermId { get; set; }
    public string CurrencyCode { get; set; } = "EGP";
    public DateTime? IssuedAtUtc { get; set; }
    public DateTime? DueAtUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; }
}

