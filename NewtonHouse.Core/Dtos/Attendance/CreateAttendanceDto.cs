#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Attendance;

public class CreateAttendanceDto
{
    [Required]
    [Display(Name = "Student")]
    public int StudentID { get; set; }

    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateOnly AttendanceDate { get; set; }

    [Required]
    [Display(Name = "Status")]
    public AttendanceStatus Status { get; set; }

    [StringLength(500)]
    [Display(Name = "Remarks")]
    public string Remarks { get; set; }

    [Display(Name = "Recorded By")]
    public int? RecordedByStaffID { get; set; }
}