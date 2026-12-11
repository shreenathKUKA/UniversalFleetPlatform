using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Models
{
    public sealed class LicenseLimits
    {
        public int MaxUsers { get; init; }

        public int MaxDevices { get; init; }

        public int MaxTenants { get; init ; }

        public int MaxApiConfigurations { get; init; }
    }
}