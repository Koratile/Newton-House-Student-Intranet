#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.People;

// Maps to ParentAddress entity
public class StudentAddressDto
{
    public int AddressID { get; set; }
    public int ParentID { get; set; }
    public string AddressType { get; set; }
    public string Line1 { get; set; }
    public string Line2 { get; set; }
    public string Suburb { get; set; }
    public string City { get; set; }
    public string Province { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
    public bool IsPrimary { get; set; }
}

// Maps to Student entity (+ joined fields)
public class StudentDto
{
    public int StudentID { get; set; }
    public int UserID { get; set; }
    public string StudentNumber { get; set; }        // computed
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Fullname { get; set; }
    public string Email { get; set; }
    public int ClassID { get; set; }
    public string ClassSymbol { get; set; }
    public int GradeID { get; set; }
    public string GradeLevel { get; set; }
    public string ClassTeacher { get; set; }
    public DateOnly DOB { get; set; }
    public DateOnly EnrolmentDate { get; set; }
    public string IDNumber { get; set; }
    public string Gender { get; set; }
    public string Ethnicity { get; set; }
    public string HomeLanguage { get; set; }
    public string MedicalAlert { get; set; }
    public string EmergencyName { get; set; }
    public string EmergencyPhone { get; set; }
    public bool WellnessFlag { get; set; }
    public bool IsActive { get; set; }
    public decimal? AttendanceRate { get; set; }      // from vw_StudentAttendanceRate
    public List<StudentAddressDto> Addresses { get; set; } = new();

    public int Age =>
        DateTime.Today.Year - DOB.Year -
        (DateTime.Today.DayOfYear < DOB.DayOfYear ? 1 : 0);
}