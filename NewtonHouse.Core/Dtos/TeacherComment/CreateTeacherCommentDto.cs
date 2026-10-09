#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.TeacherComment;

public class CreateTeacherCommentDto
{
    [Required]
    [Display(Name = "Student")]
    public int StudentID { get; set; }

    [Required]
    [Display(Name = "Staff")]
    public int StaffID { get; set; }

    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateOnly CommentDate { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 2)]
    [Display(Name = "Comment")]
    public string CommentText { get; set; }
}