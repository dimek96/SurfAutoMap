using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using Microsoft.Extensions.Logging;

namespace SurfAutoMap;

[MinimumApiVersion(80)]
public class SurfAutoMapPlugin : BasePlugin
{
    private const string WorkshopMapId = "3076153623";
    private bool _switchIssued;

    public override string ModuleName => "SurfAutoMap";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "Surf server";
    public override string ModuleDescription =>
        "Switches to the configured Workshop surf map once after server startup.";

    public override void Load(bool hotReload)
    {
        // A hot reload is not a server-process startup; do not trigger a map switch.
        if (hotReload)
        {
            Logger.LogInformation("[SurfAutoMap] Hot reload: automatic map switch skipped.");
            return;
        }

        Logger.LogInformation(
            "[SurfAutoMap] Startup detected. Workshop map {MapId} will be requested in 20 seconds.",
            WorkshopMapId);

        AddTimer(20.0f, () =>
        {
            if (_switchIssued)
                return;

            _switchIssued = true;
            Logger.LogInformation(
                "[SurfAutoMap] Requesting Workshop map {MapId} (one-time request).",
                WorkshopMapId);

            Server.ExecuteCommand($"host_workshop_map {WorkshopMapId}");
        });
    }
}
