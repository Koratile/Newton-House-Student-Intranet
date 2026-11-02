
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Parent
{
    public int ParentID { get; set; }

    public int UserID { get; set; }

    public string Relationship { get; set; }

    public string ContactNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string IDNumber { get; set; }

    public string Gender { get; set; }

    public string Ethnicity { get; set; }

    public string HomeLanguage { get; set; }

    public virtual ParentAddress ParentAddress { get; set; }

    public virtual ICollection<StudentConsent> StudentConsents { get; set; } = new List<StudentConsent>();

    public virtual ICollection<StudentConsent> StudentConsents { get; set; } = new List<StudentConsent>();

    public virtual AppUser User { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}