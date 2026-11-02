
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_StudentBalance
{
    public int StudentID { get; set; }

    public string StudentName { get; set; }

    public string GradeName { get; set; }

    public int? InvoiceCount { get; set; }

    public decimal? TotalInvoiced { get; set; }

    public decimal? TotalPaid { get; set; }

    public decimal? OutstandingBalance { get; set; }

    public int? OverdueCount { get; set; }
}