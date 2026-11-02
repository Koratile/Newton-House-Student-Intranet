
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Location
{
    public int LocationID { get; set; }

    public string LocationName { get; set; }

<<<<<<< HEAD
    public string Description { get; set; }
=======
    public string LocationType { get; set; }

    public string MapURL { get; set; }

>>>>>>> parent of d7abfff (DB Change)
    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
}