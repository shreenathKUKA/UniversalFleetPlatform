using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace UFP.Modules.Identity.Infrastructure.Security
{
    public sealed class GenerateRefreshToken : IGenerateRefreshToken
    {
        public string RefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }
    }
}