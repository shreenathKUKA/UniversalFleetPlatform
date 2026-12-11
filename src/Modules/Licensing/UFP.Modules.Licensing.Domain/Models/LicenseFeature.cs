using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Licensing.Domain.Models
{
    public sealed class LicenseFeature
    {
    public const string Fleet = "Fleet";

    public const string Robots = "Robots";
    public const string Missions = "Missions";
    public const string Maps = "Maps";
    public const string Nodes = "Nodes";
    public const string Containers = "Containers";
    public const string Chargers = "Chargers";
    public const string Jobs = "Jobs";
    public const string Telemetry = "Telemetry";

    public const string Identity = "Identity";
    public const string Licensing = "Licensing";
    public const string ApiConfigurator = "ApiConfigurator";

    public const string UserManagement = "UserManagement";
    public const string RoleManagement = "RoleManagement";
    public const string Dashboard = "Dashboard"; 
    }
}