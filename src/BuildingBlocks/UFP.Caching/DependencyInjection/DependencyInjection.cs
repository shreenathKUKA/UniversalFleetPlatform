using Microsoft.Extensions.DependencyInjection;
using src.BuildingBlocks.UFP.Caching.Abstractions;
using src.BuildingBlocks.UFP.Caching.Redis;
using StackExchange.Redis;
using Microsoft.Extensions.Configuration;

namespace UFP.Caching.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnection = configuration.GetConnectionString("Redis")
        ?? throw new InvalidOperationException(
        "Redis connection string is not configured.");

        services.AddSingleton<IConnectionMultiplexer>( _ => ConnectionMultiplexer.Connect(redisConnection));

        services.AddSingleton<ITokenRevocationService, RedisTokenRevocationService>();

        return services;
    }
}