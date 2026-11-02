
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class WellnessCategory
{
    public byte CategoryID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = new List<WellnessCheckin>();
}