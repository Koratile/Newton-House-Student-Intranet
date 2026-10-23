#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.Operations;

public class AttendanceRecordDto
{
    public int AttendanceID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public byte StatusID { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
    public string RecordedByStaffName { get; set; }
}

public class CreateAttendanceDto
{
    public int StudentID { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
}

public class UpdateAttendanceDto
{
    public int AttendanceID { get; set; }
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
}