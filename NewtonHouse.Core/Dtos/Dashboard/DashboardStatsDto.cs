namespace NewtonHouse.Core.Dtos.Dashboard;

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int Students { get; set; }
    public int Parents { get; set; }
    public int PendingApprovals { get; set; }
    public StaffStatsDto Staff { get; set; } = new();
}

public class StaffStatsDto
{
    public int Teachers { get; set; }
    public int Support { get; set; }
    public int Leadership { get; set; }
}