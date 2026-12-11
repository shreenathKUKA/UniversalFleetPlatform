using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Entities
{
    public class LicenseUsage
    {
        public Guid Id { get; set; }

        public Guid TenantLicenseId { get; set; }

        public string Resourcetype { get; set; } = null!;

        public int CurrentUsage { get; set; }

        public int MaxUsage { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}