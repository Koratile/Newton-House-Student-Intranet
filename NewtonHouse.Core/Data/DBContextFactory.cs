using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NewtonHouse.Core.Data;

public class DBContextFactory : IDesignTimeDbContextFactory<DBContext>
{
    public DBContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DBContext>();

        // Use your Azure SQL connection string here
        // Note: It is recommended to read from environment variables or configuration files, hardcoding is only for testing
        optionsBuilder.UseSqlServer("Server=tcp:newtonhouse-server.database.windows.net,1433;Database=NewtonHouseDB;User ID=Group12;Password=Killmenow!;Encrypt=True;TrustServerCertificate=False;");

        return new DBContext(optionsBuilder.Options);
    }
}