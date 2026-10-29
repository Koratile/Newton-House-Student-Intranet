
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class StudentAddress
{
    public int StudentID { get; set; }

    public int AddressID { get; set; }

    public bool IsPrimary { get; set; }

    public virtual ParentAddress ParentAddress { get; set; }

    public virtual Student Student { get; set; }
}