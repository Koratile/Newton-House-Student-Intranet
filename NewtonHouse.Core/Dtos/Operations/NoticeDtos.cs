#nullable disable
namespace NewtonHouse.Core.Dtos.Operations;

// Maps to Notice entity
public class NoticeDto
{
    public int NoticeID { get; set; }
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public int? StaffID { get; set; }
    public string StaffName { get; set; }
    public int? GradeID { get; set; }
    public string GradeLevel { get; set; }
    public DateTime DatePosted { get; set; }
    public bool IsPinned { get; set; }
}

public class CreateNoticeDto
{
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public int? StaffID { get; set; }
    public int? GradeID { get; set; }
    public bool IsPinned { get; set; }
}

public class UpdateNoticeDto
{
    public int NoticeID { get; set; }
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public int? GradeID { get; set; }
    public bool IsPinned { get; set; }
}