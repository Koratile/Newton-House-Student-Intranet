
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_StudentPendingConsent
{
    public int StudentID { get; set; }

    public byte ConsentTypeID { get; set; }

    public string ConsentCode { get; set; }

    public string ConsentName { get; set; }

    public bool IsRequired { get; set; }

    public int CurrentFormVersion { get; set; }

    public DateTime? SignedAt { get; set; }

    public int? SignedVersion { get; set; }

    public bool? IsSigned { get; set; }

    public bool? IsSignedThisYear { get; set; }
}