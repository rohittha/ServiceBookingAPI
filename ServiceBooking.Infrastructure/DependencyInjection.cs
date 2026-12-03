using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceBooking.Application.Common.Interfaces;
using ServiceBooking.Infrastructure.Caching;
using ServiceBooking.Infrastructure.Messaging;
using ServiceBooking.Infrastructure.Monitoring;
using ServiceBooking.Infrastructure.Persistence;
using ServiceBooking.Infrastructure.Persistence.Mapping;
using ServiceBooking.Infrastructure.Persistence.Repositories;
using ServiceBooking.Infrastructure.Services;

namespace ServiceBooking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        MapsterConfig.RegisterMappings();

        // 1. Register Telemetry first
        services.AddInfrastructureTelemetry(configuration);

        // 2. Azure Service Bus & Background Worker
        var connectionString = configuration.GetConnectionString("AzureServiceBus");
        services.AddSingleton(new ServiceBusClient(connectionString));
        services.AddScoped<IMessageBus, AzureServiceBusMessageBus>();
        services.AddHostedService<BookingCreatedEmailConsumer>();

        // 3. Azure Redis Cache Configuration (NEW)
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "ServiceBooking_";
        });
        services.AddScoped<ICacheService, RedisCacheService>();

        // 4. Cosmos DB Setup
        var cosmosAccountEndpoint = configuration["CosmosDb:AccountEndpoint"];
        var cosmosAccountKey = configuration["CosmosDb:AccountKey"];
        var databaseName = configuration["CosmosDb:DatabaseName"];

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseCosmos(
                cosmosAccountEndpoint!,
                cosmosAccountKey!,
                databaseName!));

        // 5. Repositories and Services
        services.AddTransient<IEmailService, SmtpEmailService>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        // REPLACED: Decorator Pattern for Caching Business Profile
        // We register the concrete repository, then bind the interface to the cached decorator.
        services.AddScoped<BusinessProfileRepository>();
        services.AddScoped<IBusinessProfileRepository, CachedBusinessProfileRepository>();

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }
}