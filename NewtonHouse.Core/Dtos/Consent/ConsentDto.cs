#nullable disable
namespace NewtonHouse.Core.Dtos.Consent;

public class ConsentDto
{
    public int ConsentID { get; set; }
    public int StudentID { get; set; }
    public int ConsentTypeID { get; set; }
    public string ConsentCode { get; set; }
    public string ConsentName { get; set; }
    public int? ConsentVersion { get; set; }
    public DateTime? SignedAt { get; set; }
    public short? SignedYear { get; set; }
    public int? SignedByParentID { get; set; }
    public string SignedByParentName { get; set; }
    public string IpAddress { get; set; }
    public string Notes { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public class ConsentCurrentDto
{
    public int StudentID { get; set; }
    public int ConsentTypeID { get; set; }
    public string ConsentCode { get; set; }
    public string ConsentName { get; set; }
    public bool IsRequired { get; set; }
    public int CurrentFormVersion { get; set; }
    public DateTime? SignedAt { get; set; }
    public int? SignedVersion { get; set; }
    public bool? IsSigned { get; set; }
    public bool? IsSignedThisYear { get; set; }
}

public class SignConsentRequest
{
    public int StudentID { get; set; }
    public int ConsentTypeID { get; set; }
    public string Notes { get; set; }
}

public class ConsentReceiptDto
{
    public int ConsentID { get; set; }
    public string ConsentTypeName { get; set; }
    public DateTime SignedAt { get; set; }
    public string IpAddress { get; set; }
    public string StudentName { get; set; }
    public string ParentName { get; set; }
}