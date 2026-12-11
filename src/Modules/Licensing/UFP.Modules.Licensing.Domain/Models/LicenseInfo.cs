using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Models
{
    public sealed class LicenseInfo
    {

        public string LicenseID { get; init; } = string.Empty;

        public string CustomerID { get; init; } = string.Empty;

        public string CustomerName { get; init; } = string.Empty;

        public DateTime IssuedAtUtc { get; init; }

        public DateTime ExpirationDateUtc { get; init; }

        public LicenseLimits Limits { get; init; } = new LicenseLimits();


        public IReadOnlyCollection<string> Features { get; init; } = Array.Empty<string>();



    }
}