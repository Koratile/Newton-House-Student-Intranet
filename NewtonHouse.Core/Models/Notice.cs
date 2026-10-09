
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Notice
{
    public int NoticeID { get; set; }

    public string NoticeName { get; set; }

    public string Description { get; set; }

    public NoticeTypes NoticeType { get; set; }

    public int? StaffID { get; set; }

    public DateTime DatePosted { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Staff Staff { get; set; }
}