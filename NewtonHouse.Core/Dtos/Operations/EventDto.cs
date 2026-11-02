#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Operations;

// Maps to CalendarEvent entity
public class EventDto
{
    public int EventID { get; set; }
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string EventType { get; set; }
    public string Color { get; set; }
    public DateTime EventDate { get; set; }
    public string Location { get; set; }
    public bool IsPublic { get; set; }
    public int? CreatedByStaffID { get; set; }
    public string CreatedByStaffName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateEventDto
{
    [Required, StringLength(150)] public string Title { get; set; }
    [StringLength(150)] public string Subtitle { get; set; }
    [StringLength(30)] public string EventType { get; set; }
    [StringLength(20)] public string Color { get; set; }
    [Required] public DateTime EventDate { get; set; }
    [StringLength(200)] public string Location { get; set; }
    public bool IsPublic { get; set; }
    public int? CreatedByStaffID { get; set; }
}