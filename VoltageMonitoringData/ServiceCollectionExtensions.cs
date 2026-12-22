using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace VoltageMonitoringData
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddVoltageMonitoringData(
            this IServiceCollection services,
            IConfiguration configuration,
            bool enableSensitiveDataLogging = false)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options
                    .UseNpgsql(configuration.GetConnectionString("Default"))
                    .UseSnakeCaseNamingConvention();

                if (enableSensitiveDataLogging)
                {
                    options
                        .EnableSensitiveDataLogging()
                        .EnableDetailedErrors();
                }
            });

            return services;
        }
    }
}
