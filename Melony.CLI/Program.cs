using CommandLine;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;

namespace Melony.CLI;

internal class Program(Options opts)
{

    private DirectoryInfo outputFolder;
    private DirectoryInfo dofusFolder;
    private DirectoryInfo melonyFolder;
    //private DirectoryInfo melonFolder;

    private DirectoryInfo assetFolder;
    //private DirectoryInfo assetRipperFolder;

    string configPath;
    string AssetRipperExePath;

    static async Task Main(string[] args) => await Parser.Default.ParseArguments<Options>(args).WithParsedAsync(opts => new Program(opts).RunOptions());

    async Task RunOptions()
    {
        // Override options with environment variables if set
        opts.Branch = Environment.GetEnvironmentVariable("BRANCH") ?? opts.Branch;
        opts.DofusFolderPath = Environment.GetEnvironmentVariable("DOFUS_DIR") ?? opts.DofusFolderPath;
        opts.MelonyFolderPath = Environment.GetEnvironmentVariable("MELONY_DIR") ?? opts.MelonyFolderPath;
        opts.OutputPath = Environment.GetEnvironmentVariable("OUTPUT_DIR") ?? opts.OutputPath;
        opts.AssetRippeFolderPath = Environment.GetEnvironmentVariable("ASSET_RIPPER_DIR") ?? opts.AssetRippeFolderPath;
        opts.InstallMelon = Environment.GetEnvironmentVariable("INSTALL_MELON")?.Equals("true", StringComparison.InvariantCultureIgnoreCase) ?? opts.InstallMelon;
        opts.UnityVersion = Environment.GetEnvironmentVariable("UNITY_VERSION") ?? opts.UnityVersion;

        Environment.SetEnvironmentVariable("DOFUS_DIR", opts.DofusFolderPath, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("MELONY_DIR", opts.MelonyFolderPath, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("OUTPUT_DIR", opts.OutputPath, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("UNITY_VERSION", opts.UnityVersion, EnvironmentVariableTarget.Process);

        melonyFolder = new DirectoryInfo(opts.MelonyFolderPath);
        dofusFolder = new DirectoryInfo(opts.DofusFolderPath);
        outputFolder = new DirectoryInfo(opts.OutputPath);
        string configLocalPath = "UserData/MelonPreferences.cfg";
        configPath = Path.Combine(dofusFolder.FullName, configLocalPath);

        // Save version
        var version = await GetLatestVersion("dofus", "windows", opts.Branch);
        await File.WriteAllTextAsync(Path.Combine(outputFolder.FullName, "VERSION"), version);


        //if (!opts.DebugLocalData)
        //{
        //    //Install Melon
        //    await InstallMelon();
        //    CleanPlugins();
        //    // Run Melon at least once to get dlls
        //    await RunGame("Support Module Loaded");
        //    CheckMelonInstalled();
        //    //Extract types
            //await BuildClassExtractor();
        //}

        CheckMelonInstalled();

        var tasks = Enumerable.Empty<Task>();
        // Extract assets asynchronously
        if (opts.AssetRippeFolderPath != null)
        {
            //tasks = tasks.Append(ExtractAssets());
        }
        // Extract data
        tasks = tasks.Append(BuildDataExtractor());
        await Task.WhenAll(tasks);
        CleanPlugins();
    }

    private bool CheckMelonInstalled()
    {
        if (!Directory.Exists(dofusFolder.FullName + "/MelonLoader"))
            throw new Exception("MelonLoader folder not found, did you install melon?");
        if (!File.Exists(dofusFolder.FullName + "/version.dll"))
            throw new Exception("version.dll file not found, did you install melon?");
        if (!Directory.Exists(dofusFolder.FullName + "/Plugins"))
            throw new Exception("Plugins folder not found, did you install melon?");
        if (!Directory.Exists(dofusFolder.FullName + "/UserData"))
            throw new Exception("UserData folder not found, did you install melon?");
        if (!File.Exists(dofusFolder.FullName + "/MelonLoader/Il2CppAssemblies/Il2CppAnkama.Dofus.Core.DataCenter.dll"))
            throw new Exception("Il2CppAnkama.Dofus.Core.DataCenter.dll file not found, did you run melon?");

        var melonDir = new DirectoryInfo(Path.Combine(dofusFolder.FullName, "MelonLoader", "Il2CppAssemblies"));
        return melonDir.Exists && melonDir.GetFiles().Length > 0;
    }

    public async Task InstallMelon()
    {
        if (!opts.InstallMelon)
            return;

        await Download("https://github.com/LavaGang/MelonLoader/releases/download/v0.7.0/MelonLoader.x64.zip", "./melon.zip");
        ZipFile.ExtractToDirectory("./melon.zip", dofusFolder.FullName, true);
    }

    public async Task BuildClassExtractor()
    {
        await BuildProject("Melony.ClassExtractor");
        await RunGame("DONE CLASSES");
    }

    public async Task BuildDataExtractor()
    {
        await BuildProject("Melony.DataExtractor");
        await RunGame("DONE DATA");
    }

    public async Task ExtractAssets()
    {
        if (opts.AssetRippeFolderPath == null)
            throw new Exception("AssetRippeFolderPath is required to extract assets");

        string fileName = "AssetRipper.CLI";
        if (OperatingSystem.IsWindows())
            fileName += ".exe";
        AssetRipperExePath = Path.Combine(opts.AssetRippeFolderPath, fileName);

        if (!File.Exists(AssetRipperExePath))
        {
            string dlUrl = "https://github.com/Souchy/AssetRipper/releases/download/2386364/" + fileName;
            await Download(dlUrl, AssetRipperExePath);
        }

        assetFolder = new DirectoryInfo(Path.Join(dofusFolder.FullName, "Dofus_Data/StreamingAssets/Content/Picto"));
        var bundles = assetFolder.GetFiles("*.bundle", SearchOption.AllDirectories);
        var tasks = bundles.Select(b => ExtractAssetBundle(b.Directory!.Name, b.Name));
        await Task.WhenAll(tasks);
    }

    async Task ExtractAssetBundle(string bundleFolder, string bundleName)
    {
        var input = Path.Combine(assetFolder.FullName, bundleFolder, bundleName);
        bundleName = bundleName.Replace("_.bundle", "").Replace(".bundle", "");
        var output = Path.Combine(outputFolder.FullName, "assets", bundleFolder, bundleName);
        Directory.CreateDirectory(output);
        //var input  = dofusFolder.FullName + "/Dofus_Data/StreamingAssets/Content/Picto/Spells/spellstate_.bundle";
        //var output = dofusFolder.FullName + "/Dofus_Data/StreamingAssets/Content/Picto/Spells/spellstate/";
        //var assetStudioPath = "./AssetStudio.CLI.exe";

        Debug.WriteLine($"Extracting: {bundleFolder}/{bundleName} to: {output}");
        //var cmd = $"{assetStudioPath} \"{input}\" \"{output}\" --silent --types Sprite --game Normal --unity_version 2022.3.42f1 --logger_flags Error";

        // AssetRipper
        var cmd =
            $"{AssetRipperExePath} " +
            $"-i \"{input}\" " + // "-i AssetRipper\\Source\\AssetRipper.CLI\\temp\\input\\alignment_assets_1x.bundle " +
            $"-o \"{output}\" " + // "-o AssetRipper\\Source\\AssetRipper.CLI\\temp\\output " +
            "-t Texture2D " +
            $"-v {opts.UnityVersion}";

        await Run(cmd);
        //var sprites = new DirectoryInfo(Path.Combine(output, "Sprite"));
        var spritesout = new DirectoryInfo(output);
        var spritesFiles = spritesout.GetFiles("*.png", SearchOption.AllDirectories);
        foreach (var file in spritesFiles) //sprites.GetFiles())
        {
            file.MoveTo(Path.Combine(output, file.Name), true);
        }
        try
        {
            //sprites.Delete();
        }
        catch (Exception)
        {
        }
    }


    #region Util
    async Task RunGame(string untilLog)
    {
        // \"dofus-beta-2.73.45.43/Dofus.exe\"
        var dofusExePath = Path.Combine(dofusFolder.FullName, "Dofus.exe");
        //var scriptPath = Path.Combine(melonyFolder.FullName, "scripts/bepinex-run-until");
        //var cmd = $"node \"{scriptPath}\" \"{dofusPath}\" \"{untilLog}\"";
        var cmd = $"{dofusExePath}";
        //await Run(cmd);
        await RunUntilLog(untilLog, cmd);
    }

    public async Task<bool> ReadLogUntil(string until)
    {
        var logPath = Path.Combine(dofusFolder.FullName, "MelonLoader", "Latest.log");
        // Wait for file to exist
        for (int i = 0; i < 10; i++)
        {
            if (File.Exists(logPath))
                break;
            await Task.Delay(1000);
        }

        int maxAttempts = 60 * 5; // 10 minutes
        using var stream = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);

        string? line;
        for (int count = 0; count < maxAttempts; count++)
        {
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (line.Contains(until))
                    return true;
            }
            await Task.Delay(2000);
        }

        return false;
    }

    private async Task<bool> CheckLog(string log)
    {
        var logPath = Path.Combine(dofusFolder.FullName, "MelonLoader", "Latest.log");
        if (!File.Exists(logPath))
            return false;
        var lines = await File.ReadAllLinesAsync(logPath);
        foreach (var line in lines)
        {
            if (line.Contains(log))
                return true;
        }
        return false;
    }

    static async Task<string> GetLatestVersion(string game, string platform, string branch)
    {
        HttpClient client = new();
        var json = await client.GetStringAsync("https://cytrus.cdn.ankama.com/cytrus.json");
        var doc = JsonDocument.Parse(json);
        var version = doc.RootElement.GetProperty("games").GetProperty(game).GetProperty("platforms").GetProperty(platform).GetProperty(branch).GetString();
        if (version == null)
            throw new Exception("Version not found");
        return version.Split("_").Last(); // remove the '6.0_'
    }
    void CopyDirectory(string destDir, DirectoryInfo sourceDir, bool overwrite = true)
    {
        Directory.CreateDirectory(destDir);
        foreach (var dir in sourceDir.GetDirectories())
        {
            var path = Path.Combine(destDir, dir.Name);
            CopyDirectory(path, dir);
        }
        foreach (var file in sourceDir.GetFiles())
        {
            var path = Path.Combine(destDir, file.Name);
            if (File.Exists(path) && !overwrite)
                return;
            file.CopyTo(path, true);
        }
    }
    async Task Run(string cmd, params string[] args)
    {
        Debug.WriteLine($"Execute: {cmd}");
        Process process = new();
        ProcessStartInfo startInfo = new()
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            FileName = "powershell.exe",
            Arguments = cmd,
            UseShellExecute = false,
            EnvironmentVariables =
            {
                ["DOFUS_DIR"] = dofusFolder.FullName,
                ["MELONY_DIR"] = melonyFolder.FullName,
                ["OUTPUT_DIR"] = outputFolder.FullName,
                ["UNITY_VERSION"] = opts.UnityVersion,
            }
        };
        process.StartInfo = startInfo;
        process.Start();
        await process.WaitForExitAsync();
    }
    async Task RunUntilLog(string log, string cmd, params string[] args)
    {
        Debug.WriteLine($"Execute: {cmd}");
        Process process = new();
        ProcessStartInfo startInfo = new()
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            FileName = "powershell.exe", // cmd, //
            Arguments = cmd, // string.Join(" ", args), //
            UseShellExecute = false,
            EnvironmentVariables =
            {
                ["DOFUS_DIR"] = dofusFolder.FullName,
                ["MELONY_DIR"] = melonyFolder.FullName,
                ["OUTPUT_DIR"] = outputFolder.FullName,
                ["UNITY_VERSION"] = opts.UnityVersion,
            }
        };
        process.StartInfo = startInfo;
        process.Start();
        await ReadLogUntil(log);
        process.Kill(true);
        //await process.WaitForExitAsync();
    }
    async Task BuildProject(string projectName)
    {
        var csproj = Path.Combine(melonyFolder.FullName, projectName, projectName + ".csproj");
        var cmd = $"dotnet build {csproj} --configuration Release --no-restore --property WarningLevel=0";
        await Run(cmd);
        await CopyPlugins(projectName);
    }
    async Task CopyPlugins(string projectName)
    {
        CleanPlugins();
        var pluginsFolder = Path.Combine(dofusFolder.FullName, "Plugins");
        var bin = Path.Combine(melonyFolder.FullName, projectName, "bin/Release/net6.0/Melony.*.dll");
        Directory.CreateDirectory(pluginsFolder);
        await Run($"copy {bin} {pluginsFolder}");
    }
    void CleanPlugins()
    {
        var logPath = Path.Combine(dofusFolder.FullName, "MelonLoader", "Latest.log");
        if (File.Exists(logPath))
            new FileInfo(logPath).DeleteSafe();

        var pluginsFolder = Path.Combine(dofusFolder.FullName, "Plugins");
        var dir = new DirectoryInfo(pluginsFolder);
        if (!dir.Exists) return;
        foreach (var plugin in dir.EnumerateFiles())
        {
            plugin.DeleteSafe();
        }
    }
    public async Task Download(string url, string to)
    {
        Debug.WriteLine($"Downloading from {url} to {to}");
        HttpClient client = new();
        var data = await client.GetByteArrayAsync(url);
        await File.WriteAllBytesAsync(to, data);
    }
    #endregion

}

public static class Extensions
{
    public static void DeleteSafe(this FileInfo file)
    {
        while (true)
        {
            try
            {
                file.Delete();
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Thread.Sleep(100);
            }
        }
    }

}