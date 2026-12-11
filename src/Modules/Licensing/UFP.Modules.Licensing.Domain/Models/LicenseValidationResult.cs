using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Models
{
    public class LicenseValidationResult
    {
        public bool IsValid { get; init; }

        public string? ErrorMessage { get; init; }
    }
}