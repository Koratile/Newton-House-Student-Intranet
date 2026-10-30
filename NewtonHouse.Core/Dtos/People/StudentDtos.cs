#nullable disable
using NewtonHouse;
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.People;

public class StudentAddressDto
{
    public int AddressID { get; set; }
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

public class StudentDto
{
    public int StudentID { get; set; }
    [Display(Name = "User ID")]
    public string StudentNumber { get; set; }
    [Display(Name = "Student Number")]
    public int UserID { get; set; }
    [Display(Name = "Fullname")]
    public string IDNumber { get; set; }
    [Display(Name = "ID Number")]
    public string Fullname { get; set; }
    [DataType(DataType.Date)]
    public DateOnly DOB { get; set; }
    [DataType(DataType.Date)]
    public string Gender { get; set; }
    public string Ethnicity { get; set; }
    public string HomeLanguage { get; set; }
    public DateOnly EnrolmentDate { get; set; }
    public int GradeID { get; set; }
    [Display(Name = "Grade")]
    public string GradeLevel { get; set; }
    [Display(Name = "Class")]
    public string ClassSymbol { get; set; }
    [Display(Name = "Class Teacher")]
    public string ClassTeacher { get; set; }
    [DisplayFormat(DataFormatString = "{0:0.0}%")]
    public decimal? AttendanceRate { get; set; }
    // Medical & Emergency
    public string MedicalAlert { get; set; }
    public string EmergencyName { get; set; }
    public string EmergencyPhone { get; set; }
    // Addresses
    public List<StudentAddressDto> Addresses { get; set; } = new();
    public int Age =>
        DateTime.Today.Year - DOB.Year -
        (DateTime.Today.DayOfYear < DOB.DayOfYear ? 1 : 0);
}