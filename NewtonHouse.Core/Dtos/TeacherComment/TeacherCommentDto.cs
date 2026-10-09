#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.TeacherComment;

public class TeacherCommentDto
{
    [Display(Name = "Comment ID")]
    public int CommentID { get; set; }

    [Display(Name = "Student ID")]
    public int StudentID { get; set; }

    [Display(Name = "Student")]
    public string StudentName { get; set; }

    [Display(Name = "Staff ID")]
    public int StaffID { get; set; }

    [Display(Name = "Staff")]
    public string StaffName { get; set; }

    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateOnly CommentDate { get; set; }

    [Display(Name = "Comment")]
    public string CommentText { get; set; }
}