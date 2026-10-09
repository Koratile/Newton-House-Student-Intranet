using System.Data.Common;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NewtonHouse.Core.Data;

namespace NewtonHouse.Infrastructure;

public static class DatabaseInitializer
{
    public const string InitializeSchemaKey = "Database:InitializeSchema";
    public const string ScriptRelativePath = "Data/NewtonHouseDB.sql";

    private static readonly Regex BatchSeparator = new(@"^\s*GO\s*;?\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
    private static readonly Regex ServerLevelStatement = new(@"^\s*(CREATE\s+DATABASE|USE)\s+\S+.*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);

    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var environment = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));

        if (!configuration.GetValue<bool>(InitializeSchemaKey))
        {
            return;
        }

        var db = scope.ServiceProvider.GetRequiredService<DBContext>();
        if (!db.Database.IsRelational())
        {
            return;
        }

        var scriptPath = Path.Combine(environment.ContentRootPath, ScriptRelativePath);
        if (!File.Exists(scriptPath))
        {
            logger.LogWarning("Schema script not found at {Path}. Skipping database initialisation.", scriptPath);
            return;
        }

        try
        {
            await db.Database.OpenConnectionAsync(cancellationToken);
            var connection = db.Database.GetDbConnection();

            if (await SchemaExistsAsync(connection, cancellationToken))
            {
                logger.LogInformation("Database schema already exists. No initialisation needed.");
                return;
            }

            var batches = SplitBatches(await File.ReadAllTextAsync(scriptPath, cancellationToken));
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            foreach (var batch in batches)
            {
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = batch;
                command.CommandTimeout = 120;
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Database schema created from {Script} ({Count} batches).", ScriptRelativePath, batches.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database initialisation failed. The app will start, but data pages may be unavailable until the database is reachable.");
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    public static IReadOnlyList<string> SplitBatches(string script)
    {
        var withoutServerStatements = ServerLevelStatement.Replace(script.Replace("\r\n", "\n"), string.Empty);

        return BatchSeparator
            .Split(withoutServerStatements)
            .Select(batch => batch.Trim())
            .Where(HasExecutableSql)
            .ToList();
    }

    private static bool HasExecutableSql(string batch)
    {
        var builder = new StringBuilder();
        foreach (var line in batch.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith("--", StringComparison.Ordinal))
            {
                builder.Append(trimmed);
            }
        }

        return builder.Length > 0;
    }

    private static async Task<bool> SchemaExistsAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.[User]', N'U') IS NULL THEN 0 ELSE 1 END";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result) == 1;
    }
}
