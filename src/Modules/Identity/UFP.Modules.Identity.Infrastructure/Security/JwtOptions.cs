using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using UFP.Modules.Identity.Infrastructure.Security;

namespace UFP.Modules.Identity.Infrastructure.Security
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; } = 15;
        public int RefreshTokenExpirationDays { get; set; } = 1;

    }
}
