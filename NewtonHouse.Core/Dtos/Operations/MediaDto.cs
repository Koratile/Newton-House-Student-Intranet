#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.Operations;

public class MediaDto
{
    public int MediaID { get; set; }
    public string FileURL { get; set; }
    public string MediaType { get; set; }
    public string Description { get; set; }
    public int? GradeID { get; set; }
    public string GradeName { get; set; }
    public int? UploadedByStaffID { get; set; }
    public string UploadedByStaffName { get; set; }
    public DateOnly? EventDate { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class CreateMediaDto
{
    public string FileURL { get; set; }
    public string MediaType { get; set; }
    public string Description { get; set; }
    public int? GradeID { get; set; }
    public int? UploadedByStaffID { get; set; }
    public DateOnly? EventDate { get; set; }
}