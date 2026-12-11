using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Entities
{
    public class LicenseFeature
    {
        public Guid Id { get; set; }

        public Guid LicensePlanId { get; set; }

        public Guid FeatureCatlogId { get; set; }

        public bool IsEnabled { get; set; }
    }
}