using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Identity.Infrastructure.Security
{
    public interface IGenerateRefreshToken
    {
        string RefreshToken();
    }
}