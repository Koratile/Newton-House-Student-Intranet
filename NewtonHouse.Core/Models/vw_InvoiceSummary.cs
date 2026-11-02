
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_InvoiceSummary
{
    public int InvoiceID { get; set; }

    public string InvoiceNumber { get; set; }

    public int StudentID { get; set; }

    public string StudentName { get; set; }

    public string GradeName { get; set; }

    public string FeeTypeName { get; set; }

    public decimal Amount { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal? Balance { get; set; }

    public DateOnly IssueDate { get; set; }

    public DateOnly DueDate { get; set; }

    public short AcademicYear { get; set; }

    public string Term { get; set; }

    public string StatusCode { get; set; }

    public string StatusName { get; set; }

    public bool? IsOverdue { get; set; }
}