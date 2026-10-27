
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class PaymentMethod
{
    public byte MethodID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}