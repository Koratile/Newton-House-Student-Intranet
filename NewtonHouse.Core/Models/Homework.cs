
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Homework
{
    public int HomeworkID { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateOnly DueDate { get; set; }

    public int GradeID { get; set; }

    public int SubjectID { get; set; }

    public int AssignedByStaffID { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual Staff AssignedByStaff { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Subject Subject { get; set; }
}