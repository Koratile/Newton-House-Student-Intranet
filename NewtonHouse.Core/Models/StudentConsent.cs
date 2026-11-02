
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class StudentConsent
{
    public int ConsentID { get; set; }

    public int StudentID { get; set; }

    public byte ConsentTypeID { get; set; }

    public int ConsentVersion { get; set; }

    public DateTime SignedAt { get; set; }

    public int? SignedByParentID { get; set; }

    public string IpAddress { get; set; }

    public string Notes { get; set; }

    public DateTime? RevokedAt { get; set; }

    public string RevokedReason { get; set; }

    public int? SignedYear { get; set; }

    public virtual ConsentType ConsentType { get; set; }

    public virtual Parent SignedByParent { get; set; }

    public int? SignedByParentID { get; set; }

    public DateTime? RevokedAt { get; set; }

    public string Notes { get; set; }

    public string IpAddress { get; set; }

    public int? ConsentVersion { get; set; }

    public virtual Parent SignedByParent { get; set; }

    public virtual Student Student { get; set; }
    public virtual ConsentType ConsentType { get; set; }
}