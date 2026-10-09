
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Parent
{
    public int ParentID { get; set; }

    public int UserID { get; set; }

    public string ContactNumber { get; set; }

    public string Address { get; set; }

    public Relationships Relationship { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<SignedForm> SignedForms { get; set; } = new List<SignedForm>();

    public virtual User User { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}