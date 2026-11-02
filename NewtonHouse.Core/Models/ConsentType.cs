
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ConsentType
{
    public byte ConsentTypeID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public bool IsRequired { get; set; }

    public int Version { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<ConsentType> ConsentTypes { get; set; } = [];

    public virtual ICollection<StudentConsent> StudentConsents { get; set; } = new List<StudentConsent>();
}