using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class RssBackgroundWorkerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IFileLoggerService _logger;
        private static readonly TimeSpan PollingInterval = TimeSpan.FromMinutes(30);

        public RssBackgroundWorkerService(
            IServiceProvider serviceProvider,
            IFileLoggerService logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RssBackgroundWorkerService started with 30-minute polling interval.", nameof(RssBackgroundWorkerService));

            // Wait 15 seconds after app startup before first fetch so DB connections & services are fully warmed up
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("RssBackgroundWorkerService initiating scheduled feed sync...", nameof(RssBackgroundWorkerService));

                    using var scope = _serviceProvider.CreateScope();
                    var rssService = scope.ServiceProvider.GetRequiredService<IRssFeedService>();

                    var results = await rssService.FetchAllActiveFeedsAsync(stoppingToken);

                    int totalFetched = 0;
                    int totalNew = 0;
                    int failedFeeds = 0;

                    foreach (var r in results)
                    {
                        if (r.IsSuccess)
                        {
                            totalFetched += r.ItemsFetched;
                            totalNew += r.NewItemsAdded;
                        }
                        else
                        {
                            failedFeeds++;
                        }
                    }

                    _logger.LogInformation(
                        $"RssBackgroundWorkerService sync complete: {results.Count} feeds processed ({failedFeeds} failed), {totalFetched} items retrieved, {totalNew} new articles saved.",
                        nameof(RssBackgroundWorkerService));
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"RssBackgroundWorkerService error during feed sync: {ex.Message}", ex, nameof(RssBackgroundWorkerService));
                }

                try
                {
                    await Task.Delay(PollingInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            _logger.LogInformation("RssBackgroundWorkerService stopped.", nameof(RssBackgroundWorkerService));
        }
    }
}
