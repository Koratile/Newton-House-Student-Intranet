#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Attendance;

public class UpdateAttendanceDto
{
    [Required]
    [Display(Name = "Attendance ID")]
    public int AttendanceID { get; set; }

    [Required]
    [Display(Name = "Status")]
    public AttendanceStatus Status { get; set; }

    [StringLength(500)]
    [Display(Name = "Remarks")]
    public string Remarks { get; set; }
}