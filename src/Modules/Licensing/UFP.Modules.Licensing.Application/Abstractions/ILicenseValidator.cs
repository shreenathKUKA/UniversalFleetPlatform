using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UFP.Modules.Licensing.Domain.Models;

namespace UFP.Modules.Licensing.Application.Abstractions
{
    public interface ILicenseValidator
    {
        LicenseValidationResult Validate();
    }
}