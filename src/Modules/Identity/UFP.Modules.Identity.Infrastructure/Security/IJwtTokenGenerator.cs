using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UFP.Modules.Identity.Infrastructure.Identity;

namespace UFP.Modules.Identity.Infrastructure.Security
{
    public interface IJwtTokenGenerator
    {
        (string AccessToken, DateTimeOffset ExpiresAtUtc) GenerateToken(
            ApplicationUser user,
            IEnumerable<string> roles);
    }
}