#nullable disable
namespace NewtonHouse.Core.Dtos.Consent;

public class ConsentReceiptDto
{
    public int ConsentID { get; set; }
    public string ConsentTypeName { get; set; }
    public DateTime SignedAt { get; set; }
    public string IpAddress { get; set; }
    public string StudentName { get; set; }
    public string ParentName { get; set; }
}