#nullable disable
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Payments;

// Maps to vw_InvoiceSummary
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
    public decimal? Balance { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public short AcademicYear { get; set; }
    public string Term { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public bool? IsOverdue { get; set; }
}

// Maps to Invoice entity (no FeeTypeID / Term / InvoiceNumber columns here)
public class CreateInvoiceDto
{
    [Required] public int StudentID { get; set; }
    public DateOnly IssueDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? DueDate { get; set; }
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public byte StatusID { get; set; }
    [StringLength(255)] public string Description { get; set; }
}

// Maps to Payment entity
public class PaymentHistoryDto
{
    public int PaymentID { get; set; }
    public int InvoiceID { get; set; }
    public string PaymentReference { get; set; }
    public DateTime PaidOn { get; set; }
    public decimal Amount { get; set; }
    public byte MethodID { get; set; }
    public string MethodName { get; set; }
    public byte StatusID { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public string Notes { get; set; }
    public string ProofFilePath { get; set; }   // first proof, if any
}

public class InitiatePaymentDto
{
    [Required] public int InvoiceID { get; set; }
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public byte MethodID { get; set; }    // byte, not int
}

public class ProofOfPaymentDto
{
    [Required] public int InvoiceID { get; set; }
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public IFormFile File { get; set; }
}