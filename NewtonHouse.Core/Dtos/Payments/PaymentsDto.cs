#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Payments;

public class InvoiceSummaryDto
{
    public int InvoiceID { get; set; }
    public string InvoiceNumber { get; set; }
    public string StudentName { get; set; }
    public string FeeTypeName { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal Balance { get; set; }
    public string StatusName { get; set; }   
    public DateOnly DueDate { get; set; }    
}
public class CreateInvoiceDto
{
    public int StudentID { get; set; }
    public byte FeeTypeID { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public string Term { get; set; }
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