#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.SignedForm;

public class SignedFormDto
{
    [Display(Name = "Signed Form ID")]
    public int SignedFormID { get; set; }

    [Display(Name = "Form ID")]
    public int FormID { get; set; }

    [Display(Name = "Form")]
    public string FormName { get; set; }

    [Display(Name = "Student ID")]
    public int StudentID { get; set; }

    [Display(Name = "Student")]
    public string StudentName { get; set; }

    [Display(Name = "Parent ID")]
    public int ParentID { get; set; }

    [Display(Name = "Signed By")]
    public string ParentName { get; set; }

    [Display(Name = "Date Signed")]
    [DataType(DataType.DateTime)]
    public DateTime SignedDate { get; set; }

    [Display(Name = "File Reference")]
    public string FileReference { get; set; }
}