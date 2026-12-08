using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Identity.Contracts.Authentication
{
    public sealed record RefreshTokenResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAtUtc)
    {

        

    }
}