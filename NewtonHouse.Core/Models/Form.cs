
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Form
{
    public int FormID { get; set; }

    public string DigitalForm { get; set; }

    public Forms FormType { get; set; }

    public virtual ICollection<SignedForm> SignedForms { get; set; } = new List<SignedForm>();
}