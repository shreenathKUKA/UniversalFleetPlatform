using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace src.BuildingBlocks.UFP.Caching.Abstractions
{
    public interface ITokenRevocationService
    {
        Task RevokeTokenAsync(string jtiId, DateTime expiration);

        Task<bool> IsTokenRevokedAsync(string jtiId);
    }
}