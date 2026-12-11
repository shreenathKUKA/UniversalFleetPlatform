using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UFP.Modules.Licensing.Application.Abstractions;

namespace UFP.Modules.Licensing.Infrastructure.Services
{
    public sealed class LicenseService : ILicenseService
    {

        private readonly ILicenseProvider _licenseProvider;



        public LicenseService(ILicenseProvider licenseProvider)
        {
            _licenseProvider = licenseProvider;
        }


        public bool hasfeature(string featur)
        {
            return _licenseProvider.Current.Features.Contains(featur);
        }
    }
}