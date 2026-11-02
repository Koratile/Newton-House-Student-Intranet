
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ParentAddress
{
    public int AddressID { get; set; }

    public int ParentID { get; set; }

    public string AddressType { get; set; }

    public string Line1 { get; set; }

    public string Line2 { get; set; }

    public string Suburb { get; set; }

    public string City { get; set; }

    public string Province { get; set; }

    public string PostalCode { get; set; }

    public string Country { get; set; }

    public bool IsPrimary { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual Parent Parent { get; set; }

    public virtual ICollection<StudentAddress> StudentAddresses { get; set; } = new List<StudentAddress>();
}