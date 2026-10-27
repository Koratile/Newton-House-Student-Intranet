
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AttendanceStatus
{
    public byte StatusID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public bool IsPresent { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}