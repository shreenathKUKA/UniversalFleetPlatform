using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Identity.Application.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }

        string? Email { get; }

        string? jti { get; }

        DateTime? AccessTokenExpiresAtUtc { get; }
    }
}