
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ReportCardStatus
{
    public byte StatusID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<ReportCard> ReportCards { get; set; } = new List<ReportCard>();
}