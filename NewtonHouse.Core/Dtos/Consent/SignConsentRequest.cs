#nullable disable
namespace NewtonHouse.Core.Dtos.Consent;

public class SignConsentRequest
{
    public int StudentID { get; set; }
    public byte ConsentTypeID { get; set; }
    public string Notes { get; set; }
}