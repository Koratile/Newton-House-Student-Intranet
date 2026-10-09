#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.TeacherComment;

public class UpdateTeacherCommentDto
{
    [Required]
    [Display(Name = "Comment ID")]
    public int CommentID { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 2)]
    [Display(Name = "Comment")]
    public string CommentText { get; set; }
}