
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Payment
{
    public int PaymentID { get; set; }

    public string PaymentReference { get; set; }

    public int InvoiceID { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidOn { get; set; }

    public byte MethodID { get; set; }

    public byte StatusID { get; set; }

    public string ExternalReference { get; set; }

    public int? ReceivedByStaffID { get; set; }

    public string Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Invoice Invoice { get; set; }

    public virtual PaymentMethod Method { get; set; }

    public virtual Staff ReceivedByStaff { get; set; }

    public virtual PaymentStatus Status { get; set; }

    public virtual ICollection<ProofOfPayment> ProofsOfPayments { get; set; } = new List<ProofOfPayment>();
}