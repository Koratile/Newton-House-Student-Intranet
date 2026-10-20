#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Payments;

public class InvoiceSummaryDto
{
    public int InvoiceID { get; set; }
    public string InvoiceNumber { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public string GradeName { get; set; }
    public string FeeTypeName { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal Balance { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public bool IsOverdue { get; set; }
}

public class CreateInvoiceDto
{
    [Required]
    public int StudentID { get; set; }

    [Required]
    public byte FeeTypeID { get; set; }

    [StringLength(200)]
    public string Description { get; set; }

    [Required, Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly IssueDate { get; set; }

    [Required]
    public DateOnly DueDate { get; set; }

    [Required, Range(2000, 2100)]
    public short AcademicYear { get; set; }

    [StringLength(20)]
    public string Term { get; set; }

    [StringLength(500)]
    public string Notes { get; set; }
}

public class CreatePaymentDto
{
    [Required, Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    public DateTime? PaidOn { get; set; }

    [Required]
    public byte MethodID { get; set; }

    [StringLength(100)]
    public string ExternalReference { get; set; }

    [StringLength(500)]
    public string Notes { get; set; }
}