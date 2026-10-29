
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class FeeType
{
    public byte FeeTypeID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public bool IsRecurring { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}