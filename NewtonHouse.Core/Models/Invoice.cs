
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Invoice
{
    public int InvoiceID { get; set; }

    public string InvoiceNumber { get; set; }

    public int StudentID { get; set; }

    public byte FeeTypeID { get; set; }

    public string Description { get; set; }

    public decimal Amount { get; set; }

    public decimal AmountPaid { get; set; }

    public DateOnly IssueDate { get; set; }

    public DateOnly DueDate { get; set; }

    public short AcademicYear { get; set; }

    public string Term { get; set; }

    public byte StatusID { get; set; }

    public string Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual FeeType FeeType { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual PaymentStatus Status { get; set; }

    public virtual Student Student { get; set; }
}