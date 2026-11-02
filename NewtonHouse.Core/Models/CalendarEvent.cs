
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class CalendarEvent
{
    public int EventID { get; set; }

    public DateTime EventDate { get; set; }

    public string Title { get; set; }

    public string EventType { get; set; }

    public string Subtitle { get; set; }

    public string Color { get; set; }

    public bool IsPublic { get; set; }

    public string Location { get; set; }

    public int? CreatedByStaffID { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Staff CreatedByStaff { get; set; }
}