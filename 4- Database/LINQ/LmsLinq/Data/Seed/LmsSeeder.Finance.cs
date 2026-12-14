using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedFinance(LmsDb db, Random rng, DateTime now)
    {
        long invoiceId = 1, itemId = 1, paymentId = 1;
        var cashierId = db.UserList.First(u => u.Email.StartsWith("staff", StringComparison.Ordinal)).Id;

        foreach (var student in db.StudentList)
        {
            foreach (var term in db.AcademicTermList.Where(t => t.Id >= 3))
            {
                if (rng.NextDouble() < 0.25) continue;

                var tuition = 4500 + rng.Next(0, 8) * 250;
                var labFee = rng.Next(0, 3) * 150;
                var total = tuition + labFee;
                var paidRatio = rng.NextDouble();
                var paid = paidRatio < 0.15 ? 0
                    : paidRatio < 0.35 ? Math.Round(total * 0.5m, 2)
                    : total;

                var invoice = new Invoice
                {
                    Id = invoiceId++,
                    InvoiceNumber = $"INV-{term.TermCode}-{student.StudentNumber}",
                    StudentId = student.Id,
                    TermId = term.Id,
                    CurrencyCode = "EGP",
                    IssuedAtUtc = term.RegistrationStartDate.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc),
                    DueAtUtc = term.StartDate.ToDateTime(new TimeOnly(23, 59), DateTimeKind.Utc),
                    TotalAmount = total,
                    PaidAmount = paid,
                    CreatedAtUtc = term.RegistrationStartDate.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc),
                    Status = (byte)(paid >= total ? 3 : paid > 0 ? 2 : 1)
                };
                db.InvoiceList.Add(invoice);

                db.InvoiceItemList.Add(new InvoiceItem
                {
                    Id = itemId++,
                    InvoiceId = invoice.Id,
                    Description = $"Tuition — {term.Name}",
                    Quantity = 1,
                    UnitPrice = tuition,
                    LineAmount = tuition,
                    ItemType = 1
                });
                if (labFee > 0)
                {
                    db.InvoiceItemList.Add(new InvoiceItem
                    {
                        Id = itemId++,
                        InvoiceId = invoice.Id,
                        Description = "Lab / platform fee",
                        Quantity = 1,
                        UnitPrice = labFee,
                        LineAmount = labFee,
                        ItemType = 2
                    });
                }

                if (paid > 0)
                {
                    var chunks = paid == total && rng.NextDouble() < 0.2 ? 2 : 1;
                    var remaining = paid;
                    for (var c = 0; c < chunks; c++)
                    {
                        var amount = c == chunks - 1 ? remaining : Math.Round(paid / chunks, 2);
                        remaining -= amount;
                        db.PaymentList.Add(new Payment
                        {
                            Id = paymentId++,
                            InvoiceId = invoice.Id,
                            PaymentMethodId = (byte)rng.Next(1, db.PaymentMethodList.Count + 1),
                            Amount = amount,
                            CurrencyCode = "EGP",
                            ExternalReference = $"PAY-{term.Id}-{student.Id}-{c + 1}-{rng.Next(1000, 9999)}",
                            PaidAtUtc = invoice.IssuedAtUtc?.AddDays(rng.Next(1, 25)),
                            CreatedByUserId = cashierId,
                            CreatedAtUtc = now.AddDays(-rng.Next(5, 200)),
                            Kind = 1,
                            Status = 2
                        });
                    }
                }
            }
        }
    }
}
