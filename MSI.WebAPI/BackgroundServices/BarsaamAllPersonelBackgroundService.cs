using Microsoft.Extensions.Options;
using MSI.Application.Interfaces;
using MSI.Domain.Entities.Personel;

namespace MSI.WebAPI.BackgroundServices
{
    public class BarsaamAllPersonelBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BarsaamAllPersonelBackgroundService> _logger;
        private readonly BarsaamAllPersonelSyncJobOptions _options;

        public BarsaamAllPersonelBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<BarsaamAllPersonelBackgroundService> logger,
            IOptions<BarsaamAllPersonelSyncJobOptions> options)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _options = options.Value;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Enabled)
            {
                _logger.LogWarning("BarsaamAllPersonel sync job is disabled (BarsaamAllPersonelSyncJob:Enabled=false).");
                return;
            }

            _logger.LogInformation("BarsaamAllPersonelBackgroundService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var delay = CalculateDelay();
                    _logger.LogInformation("Next BarsaamAllPersonel sync run in {Delay}.", delay);

                    await Task.Delay(delay, stoppingToken);

                    using var scope = _serviceProvider.CreateScope();
                    var syncService = scope.ServiceProvider.GetRequiredService<IPersonelHistoryService>();

                    _logger.LogInformation("BarsaamAllPersonel sync started at {Time}.", DateTimeOffset.Now);

                    if (_options.getEmployeeSpecGroup)
                        await syncService.GetEmployeeSpecGroupAsync();

                    //if (_options.getEmployeeSpec)
                    //    await syncService.getEmployeeSpec();

                    _logger.LogInformation("BarsaamAllPersonel sync finished at {Time}.", DateTimeOffset.Now);
                }
                catch (TaskCanceledException)
                {

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while running BarsaamAllPersonel sync job. Retrying in 10 minutes...");
                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
                }
            }
        }

        private TimeSpan CalculateDelay()
        {
            var now = DateTime.Now;

            if (_options.UseDailySchedule)
            {
                var nextRun = DateTime.Today.AddHours(_options.DailyRunHour);
                if (now >= nextRun)
                    nextRun = nextRun.AddDays(1);

                return nextRun - now;
            }

            // Interval mode
            if (_options.IntervalMinutes > 0)
                return TimeSpan.FromMinutes(_options.IntervalMinutes);

            return TimeSpan.FromHours(_options.IntervalHours);
        }
    }
}
