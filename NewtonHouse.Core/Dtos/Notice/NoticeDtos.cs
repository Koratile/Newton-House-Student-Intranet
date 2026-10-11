#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Notice;

public class NoticeDto
{
    [Display(Name = "Notice ID")]
    public int NoticeID { get; set; }

    [Display(Name = "Title")]
    public string NoticeName { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; }

    [Display(Name = "Notice Type")]
    public NoticeTypes NoticeType { get; set; }

    [Display(Name = "Posted By (ID)")]
    public int? StaffID { get; set; }

    [Display(Name = "Posted By")]
    public string StaffName { get; set; }

    [Display(Name = "Date Posted")]
    [DataType(DataType.DateTime)]
    public DateTime DatePosted { get; set; }
}