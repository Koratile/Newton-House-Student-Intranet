
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Location
{
    public int LocationID { get; set; }

    public string LocationName { get; set; }

    public string LocationType { get; set; }

    public string MapURL { get; set; }

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
}