
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_StudentWellnessSummary
{
    public int StudentID { get; set; }

    public string StudentName { get; set; }

    public bool WellnessFlag { get; set; }

    public bool? HasMedicalAlert { get; set; }

    public int? OpenIncidents { get; set; }

    public byte? LatestMoodScore { get; set; }

    public DateTime? LastCheckinAt { get; set; }
}