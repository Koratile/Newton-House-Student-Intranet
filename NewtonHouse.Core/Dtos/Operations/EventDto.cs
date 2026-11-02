#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Operations;

public class EventDto
{
    public int EventID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime EventDate { get; set; }
    public string Location { get; set; }
    public string CreatedByStaffName { get; set; }
}

public class CreateEventDto
{
    [Required, StringLength(150)]
    public string Title { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [Required]
    public DateTime EventDate { get; set; }

    [StringLength(200)]
    public string Location { get; set; }
}