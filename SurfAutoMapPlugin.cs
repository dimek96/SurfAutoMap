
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
    public override string ModuleVersion => "1.1.0";
    public override string ModuleAuthor => "Surf server";
    public override string ModuleDescription =>
        "Loads the configured Surf Workshop map once after server startup.";

    public override void Load(bool hotReload)
    {
        if (hotReload)
        {
            Logger.LogInformation(
                "[SurfAutoMap] Hot reload detected; automatic map switch skipped.");
            return;
        }

        RegisterListener<Listeners.OnMapStart>(OnMapStart);

        Logger.LogInformation(
            "[SurfAutoMap] Loaded. Waiting for map start.");
    }

    private void OnMapStart(string mapName)
    {
        if (_switchIssued)
            return;

        Logger.LogInformation(
            "[SurfAutoMap] Map {MapName} started. Workshop map will be requested in 20 seconds.",
            mapName);

        AddTimer(20.0f, () =>
        {
            if (_switchIssued)
                return;

            _switchIssued = true;

            Logger.LogInformation(
                "[SurfAutoMap] Requesting Workshop map {MapId}.",
                WorkshopMapId);

            Server.ExecuteCommand($"host_workshop_map {WorkshopMapId}");
        });
    }
}
