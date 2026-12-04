using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VoltageMonitoringData;
using VoltageMonitoringImporter;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.AddTransient<VoltageImporter>();
builder.Services.AddVoltageMonitoringData(builder.Configuration);

using IHost host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();

try
{
    string? filePath = builder.Configuration["Import:FilePath"];

    if (string.IsNullOrWhiteSpace(filePath))
    {
        logger.LogError("Configuration error: 'Import:FilePath' is missing or empty.");
        Environment.ExitCode = 1;
        return;
    }

    if (!File.Exists(filePath))
    {
        logger.LogError("File not found at path: {FullPath}", Path.GetFullPath(filePath));
        Environment.ExitCode = 1;
        return;
    }

    using IServiceScope serviceScope = host.Services.CreateScope();
    var db = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();

    logger.LogInformation("Applying database migrations...");
    await db.Database.MigrateAsync();
    logger.LogInformation("Database schema is up to date.");

    var importer = serviceScope.ServiceProvider.GetRequiredService<VoltageImporter>();

    await importer.RunAsync(filePath, CancellationToken.None);

    logger.LogInformation("Voltage import process completed successfully.");
}
catch (OperationCanceledException)
{
    logger.LogWarning("Import was canceled.");
    Environment.ExitCode = 1;
    return;
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred while running the importer.");
    Environment.ExitCode = 1;
    return;
}
