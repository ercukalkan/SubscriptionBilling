using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SubscriptionBilling.Application.Subscriptions.Jobs;

namespace SubscriptionBilling.Infrastructure.BackgroundJobs;

/// <summary>
/// Hosted service that runs ProcessDueBillingCyclesJob on a fixed interval.
/// Each tick creates its own DI scope so scoped services (repositories, DbContext)
/// are properly disposed after every execution.
/// </summary>
internal sealed class BillingCycleBackgroundJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BillingCycleBackgroundJob> _logger;
    private readonly TimeSpan _interval;

    public BillingCycleBackgroundJob(
        IServiceScopeFactory scopeFactory,
        ILogger<BillingCycleBackgroundJob> logger,
        TimeSpan interval)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _interval = interval;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Billing cycle job started. Interval: {Interval}.", _interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            await RunJobAsync(stoppingToken);
            await Task.Delay(_interval, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task RunJobAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Billing cycle job executing at {UtcNow}.", DateTime.UtcNow);

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var job = scope.ServiceProvider.GetRequiredService<ProcessDueBillingCyclesJob>();
            await job.ExecuteAsync(DateTime.UtcNow, cancellationToken);

            _logger.LogInformation("Billing cycle job completed successfully.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Log and continue — a transient failure should not crash the host.
            _logger.LogError(ex, "Billing cycle job encountered an error.");
        }
    }
}
