using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using src.BuildingBlocks.UFP.Caching.Abstractions;
using StackExchange.Redis;
using StackExchange.Redis.Availability;

namespace src.BuildingBlocks.UFP.Caching.Redis
{
    public sealed class RedisTokenRevocationService : ITokenRevocationService
    {

        private readonly IDatabase _database;


        public RedisTokenRevocationService(IConnectionMultiplexer connectionMultiplexer)
        {
            _database = connectionMultiplexer.GetDatabase();
        }

        public Task<bool> IsTokenRevokedAsync(string jtiId)
        {
            return _database.KeyExistsAsync($"revoked:{jtiId}");
        }

        public async Task RevokeTokenAsync(string jtiId, DateTime expiration)
        {
            var ttl = expiration.ToUniversalTime() - DateTime.UtcNow;
            if (ttl <= TimeSpan.Zero)
            {
                return;
            }

            await _database.StringSetAsync($"revoked:{jtiId}", "1", ttl);
        }



    }
}