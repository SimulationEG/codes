namespace LmsLinq.Models;

public sealed class Payment
{
    public long Id { get; set; }
    public long InvoiceId { get; set; }
    public byte PaymentMethodId { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "EGP";
    public string? ExternalReference { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Kind { get; set; }
    public byte Status { get; set; }
}

