using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VoltageMonitoringData;
using VoltageMonitoringImporter;
using VoltageMonitoringImporter.Database;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.AddTransient<VoltageImporter>();
builder.Services.AddScoped<IImportWriter, ImportWriter>();
builder.Services.AddVoltageMonitoringData(builder.Configuration);

using IHost host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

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
    await db.Database.MigrateAsync(cancellation.Token);
    logger.LogInformation("Database schema is up to date.");

    var importer = serviceScope.ServiceProvider.GetRequiredService<VoltageImporter>();

    await importer.RunAsync(filePath, cancellation.Token);

    logger.LogInformation("Voltage import process completed successfully.");
}
catch (OperationCanceledException)
{
    logger.LogWarning("Import was canceled.");
    Environment.ExitCode = 1;
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred while running the importer.");
    Environment.ExitCode = 1;
}
