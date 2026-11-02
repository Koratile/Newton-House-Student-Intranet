
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class PaymentStatus
{
    public byte StatusID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}