#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Attendance;

public class AttendanceRecordDto
{
    [Display(Name = "Attendance ID")]
    public int AttendanceID { get; set; }

    [Display(Name = "Student ID")]
    public int StudentID { get; set; }

    [Display(Name = "Student")]
    public string StudentName { get; set; }

    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateOnly AttendanceDate { get; set; }

    [Display(Name = "Status")]
    public AttendanceStatus Status { get; set; }

    [Display(Name = "Remarks")]
    public string Remarks { get; set; }

    [Display(Name = "Recorded By")]
    public int? RecordedByStaffID { get; set; }

    [Display(Name = "Recorded By")]
    public string RecordedByStaffName { get; set; }
}