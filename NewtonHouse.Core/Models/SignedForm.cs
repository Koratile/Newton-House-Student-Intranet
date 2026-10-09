
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class SignedForm
{
    public int SignedFormID { get; set; }

    public int FormID { get; set; }

    public int StudentID { get; set; }

    public int ParentID { get; set; }

    public DateTime SignedDate { get; set; }

    public string FileReference { get; set; }

    public virtual Form Form { get; set; }

    public virtual Parent Parent { get; set; }

    public virtual Student Student { get; set; }
}