#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Notice;

public class EditNoticeDto
{
    [Required]
    [Display(Name = "Notice ID")]
    public int NoticeID { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    [Display(Name = "Title")]
    public string Title { get; set; }

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; }

    [Required]
    [Display(Name = "Notice Type")]
    public NoticeTypes NoticeType { get; set; }
}