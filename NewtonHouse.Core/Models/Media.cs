
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Media
{
    public int MediaID { get; set; }

    public string FileURL { get; set; }

    public string MediaType { get; set; }

    public string Description { get; set; }

    public int? GradeID { get; set; }

    public int? UploadedByStaffID { get; set; }

    public DateOnly? EventDate { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Staff UploadedByStaff { get; set; }

}