using System.Text;
using WindowsGSH.Core.Modules;

namespace WindowsGSH.Modules.RisingWorld;

public sealed class RisingWorldModule : ManifestBackedGameServerModule, IModuleExistingServerImportCapability
{
    private const string PropertiesFile = "server.properties";

    public bool CanImport(string path) => ExistingInstallImport.CanImport(this, path);

    public Task<ModuleExistingServerImportProbe> PreviewImportAsync(string path, CancellationToken cancellationToken) =>
        ExistingInstallImport.PreviewAsync(this, path, cancellationToken);

    public override Task<IReadOnlyDictionary<string, object?>> ReadConfigFileSettingsAsync(
        ServerInstance instance,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyDictionary<string, object?>>(ReadSettings(instance.InstallPath));
    }

    public override Task WriteConfigFileSettingsAsync(ServerInstance instance, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = Path.Combine(instance.InstallPath, PropertiesFile);
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : [];

        Set(lines, "Server_Name", GetSetting(instance, "server.name", "Rising World Dedicated Server"));
        Set(lines, "Server_Password", GetSetting(instance, "server.password", ""));
        Set(lines, "Server_Admins", GetSetting(instance, "server.admins", ""));
        Set(lines, "Server_IP", GetSetting(instance, "network.ip", ""));
        Set(lines, "Server_Port", GetSetting(instance, "network.port", "4255"));
        Set(lines, "World_Name", GetSetting(instance, "server.world", "New World"));
        Set(lines, "Settings_GameMode", GetSetting(instance, "server.gameMode", "0"));
        Set(lines, "Settings_MaxPlayers", GetSetting(instance, "server.maxPlayers", "16"));
        Set(lines, "RCON_Enabled", GetBoolean(instance, "rcon.enabled", false) ? "True" : "False");
        Set(lines, "RCON_Port", GetSetting(instance, "rcon.port", "4253"));
        Set(lines, "RCON_Password", GetSetting(instance, "rcon.password", ""));

        Directory.CreateDirectory(instance.InstallPath);
        var temporaryPath = path + ".windowsgsh.tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines, new UTF8Encoding(false));
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }

        return Task.CompletedTask;
    }

    internal static Dictionary<string, object?> ReadSettings(string installPath)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var path = Path.Combine(installPath, PropertiesFile);
        if (!File.Exists(path)) return result;

        foreach (var line in File.ReadLines(path))
        {
            if (!TryParse(line, out var key, out var value)) continue;
            switch (key.ToLowerInvariant())
            {
                case "server_name": result["server.name"] = value; break;
                case "server_password": result["server.password"] = value; break;
                case "server_admins": result["server.admins"] = value; break;
                case "server_ip": result["network.ip"] = value; break;
                case "server_port": result["network.port"] = value; break;
                case "world_name": result["server.world"] = value; break;
                case "settings_gamemode": result["server.gameMode"] = value; break;
                case "settings_maxplayers": result["server.maxPlayers"] = value; break;
                case "rcon_enabled": result["rcon.enabled"] = bool.TryParse(value, out var enabled) && enabled; break;
                case "rcon_port": result["rcon.port"] = value; break;
                case "rcon_password": result["rcon.password"] = value; break;
            }
        }

        return result;
    }

    private static bool TryParse(string line, out string key, out string value)
    {
        key = value = "";
        var text = line.Trim();
        if (text.Length == 0 || text.StartsWith('#')) return false;
        var separator = text.IndexOf('=');
        if (separator < 1) return false;
        key = text[..separator].Trim();
        value = text[(separator + 1)..].Trim();
        return true;
    }

    private static void Set(List<string> lines, string key, string value)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            if (!TryParse(lines[index], out var current, out _) ||
                !current.Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
            lines[index] = $"{key}={Sanitize(value)}";
            return;
        }
        lines.Add($"{key}={Sanitize(value)}");
    }

    private static string Sanitize(string value) => value.Replace("\r", "", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);

    private static bool GetBoolean(ServerInstance instance, string key, bool fallback) =>
        instance.Settings.TryGetValue(key, out var value) && bool.TryParse(value?.ToString(), out var parsed) ? parsed : fallback;
}
