
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ProofOfPayment
{
    public int ProofID { get; set; }

    public int PaymentID { get; set; }

    public string FileName { get; set; }

    public string FilePath { get; set; }

    public string ContentType { get; set; }

    public DateTime UploadedAt { get; set; }

    public bool IsVerified { get; set; }

    public virtual Payment Payment { get; set; }
}