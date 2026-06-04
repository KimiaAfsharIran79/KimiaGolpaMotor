using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GolpaMotor.HostedServices
{
    public class DatabaseSeederHostedService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<DatabaseSeederHostedService> _logger;

        public DatabaseSeederHostedService(IServiceProvider services, ILogger<DatabaseSeederHostedService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Run seeding once during startup
            try
            {
                using var scope = _services.CreateScope();
                var seeder = scope.ServiceProvider.GetRequiredService<GolpaMotor.Services.IDatabaseSeeder>();
                await seeder.SeedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while running the database seeder hosted service.");
            }
        }
    }
}
