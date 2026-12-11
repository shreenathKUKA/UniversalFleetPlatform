using UFP.Modules.Licensing.Application.Abstractions;
using UFP.Modules.Licensing.Domain.Models;

namespace UFP.Modules.Licensing.Infrastructure.Services;

public sealed class LicenseProvider : ILicenseProvider
{
    private LicenseInfo _current = new LicenseInfo();

    public LicenseInfo Current => Volatile.Read(ref _current);

    public void SetLicense( LicenseInfo license)
    {
        ArgumentNullException.ThrowIfNull(license);

        Volatile.Write(ref _current, license);
    }
}