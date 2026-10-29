
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AuditLog
{
    public long AuditID { get; set; }

    public string TableName { get; set; }

    public int RowID { get; set; }

    public string Action { get; set; }

    public int? ChangedBy { get; set; }

    public DateTime ChangedAt { get; set; }

    public string OldValues { get; set; }

    public string NewValues { get; set; }

    public virtual AppUser ChangedByNavigation { get; set; }
}