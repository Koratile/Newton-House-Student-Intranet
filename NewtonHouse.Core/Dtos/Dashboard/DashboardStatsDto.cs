#nullable disable
namespace NewtonHouse.Core.Dtos.Dashboard;

public class DashboardStatsDto
{
    // Common
    public string FullName { get; set; }
    public string UserRole { get; set; }

    // Admin Stats
    public int TotalUsers { get; set; }
    public int Students { get; set; }
    public int Parents { get; set; }
    public int PendingApprovals { get; set; }
    public StaffStatsDto Staff { get; set; } = new();

    // Academic Stats (Student/Parent)
    public double AttendanceRate { get; set; }
    public List<UpcomingAssessmentDto> UpcomingAssessments { get; set; } = [];
    public List<DashboardNoticeDto> Notices { get; set; } = [];
    public List<DashboardTimetableDto> Timetable { get; set; } = [];
    public List<DashboardEventDto> Events { get; set; } = [];

    // Teacher Stats
    public int ClassesToday { get; set; }
    public int PendingMarking { get; set; }
}

public class StaffStatsDto
{
    public int Teachers { get; set; }
    public int Support { get; set; }
    public int Leadership { get; set; }
}

public class UpcomingAssessmentDto
{
    public string Name { get; set; }
    public string Subject { get; set; }
    public DateOnly? DueDate { get; set; }
}

public class DashboardNoticeDto
{
    public string Title { get; set; }
    public DateTime Date { get; set; }
}

public class DashboardTimetableDto
{
    public string Time { get; set; }
    public string Subject { get; set; }
    public string Teacher { get; set; }
}

public class DashboardEventDto
{
    public string Title { get; set; }
    public DateTime Date { get; set; }
}