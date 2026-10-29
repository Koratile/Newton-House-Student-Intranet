#nullable disable
namespace NewtonHouse.Core.Models;

public class CalendarEvent
{
    public DateTime Date { get; set; }
    public string Title { get; set; }
    public string Type { get; set; }     // "Notice" or "Assessment"
    public string Subtitle { get; set; }
    public string Color { get; set; }
}