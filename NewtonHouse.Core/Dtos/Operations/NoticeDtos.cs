#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.Operations;

public class NoticeDto
{
    public int NoticeID { get; set; }
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public int? StaffID { get; set; }
    public string StaffName { get; set; }
    public DateTime DatePosted { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsPinned { get; set; }
}

public class CreateNoticeDto
{
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public int? StaffID { get; set; }
    public bool IsPinned { get; set; }
}

public class UpdateNoticeDto
{
    public int NoticeID { get; set; }
    public string NoticeName { get; set; }
    public string NoticeType { get; set; }
    public string Description { get; set; }
    public bool IsPinned { get; set; }
}