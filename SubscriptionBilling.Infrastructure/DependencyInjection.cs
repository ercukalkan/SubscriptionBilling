using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Subscriptions.Jobs;
using SubscriptionBilling.Domain.Repositories;
using SubscriptionBilling.Infrastructure.BackgroundJobs;
using SubscriptionBilling.Infrastructure.Persistence;
using SubscriptionBilling.Infrastructure.Repositories;

namespace SubscriptionBilling.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("SubscriptionBillingDb"));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();

        services.AddScoped<ProcessDueBillingCyclesJob>();

        var intervalSeconds = configuration.GetValue<int>("BillingJob:IntervalSeconds", defaultValue: 86400);
        var interval = TimeSpan.FromSeconds(intervalSeconds);

        services.AddHostedService(sp =>
            new BillingCycleBackgroundJob(
                sp.GetRequiredService<IServiceScopeFactory>(),
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<BillingCycleBackgroundJob>>(),
                interval));

        return services;
    }
}
