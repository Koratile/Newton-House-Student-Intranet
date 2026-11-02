
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Invoice
{
    public int InvoiceID { get; set; }

    public int StudentID { get; set; }

    public DateOnly IssueDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal Amount { get; set; }

    public decimal AmountPaid { get; set; }

    public byte StatusID { get; set; }

    public string Description { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual PaymentStatus Status { get; set; }

    public virtual Student Student { get; set; }
}