#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Payments;

public class InvoiceSummaryDto
{
    public int InvoiceID { get; set; }
    public string InvoiceNumber { get; set; }
    public string StudentName { get; set; }
    public string GradeName { get; set; }
    public string FeeTypeName { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal Balance { get; set; }
    public DateTime DueDate { get; set; }
    public string StatusCode { get; set; } // e.g., 'Outstanding', 'Paid'
    public string Term { get; set; }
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

public class PaymentHistoryDto
{
    public int PaymentID { get; set; }
    public string PaymentReference { get; set; }
    public decimal Amount { get; set; }
    public string MethodName { get; set; } // e.g., 'EFT', 'Card'
    public string StatusName { get; set; } // e.g., 'Verified', 'Pending'
    public DateTime PaidOn { get; set; }
    public string Notes { get; set; }
}

public class InitiatePaymentDto
{
    public int InvoiceID { get; set; }
    public decimal Amount { get; set; }
    public int MethodID { get; set; } // 1 = Card, 2 = EFT
}

public class ProofOfPaymentDto
{
    public int ProofID { get; set; }
    public int PaymentID { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; } // The URL to view/download the file
    public DateTime UploadedAt { get; set; }
}