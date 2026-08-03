using WindowsGSH.Core.Modules;

namespace WindowsGSH.Modules.RisingWorld;

internal static class ExistingInstallImport
{
    public static bool CanImport(IGameServerModule module, string path) =>
        !string.IsNullOrWhiteSpace(path) && Directory.Exists(path) &&
        File.Exists(Path.Combine(Resolve(module, path), module.Runtime.StartPath));

    public static Task<ModuleExistingServerImportProbe> PreviewAsync(
        IGameServerModule module,
        string path,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var source = Path.GetFullPath(path);
        var install = Resolve(module, source);
        var settings = RisingWorldModule.ReadSettings(install);
        var warnings = new List<string>();
        if (settings.Count == 0)
            warnings.Add("No supported settings were found in server.properties; review the defaults before importing.");
        if (!Directory.Exists(Path.Combine(install, "Worlds")))
            warnings.Add("No Worlds directory was found. The import may be a fresh install without generated world data.");
        return Task.FromResult(new ModuleExistingServerImportProbe(module.GetServerName(settings), install, settings, warnings));
    }

    private static string Resolve(IGameServerModule module, string path)
    {
        var source = Path.GetFullPath(path);
        if (File.Exists(Path.Combine(source, module.Runtime.StartPath))) return source;
        var serverFiles = Path.Combine(source, "serverfiles");
        return File.Exists(Path.Combine(serverFiles, module.Runtime.StartPath)) ? serverFiles : source;
    }
}
