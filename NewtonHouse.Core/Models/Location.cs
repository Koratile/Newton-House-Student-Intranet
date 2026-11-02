
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Location
{
    public int LocationID { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public string MapURL { get; set; }

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
}