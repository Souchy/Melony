using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Melony.CLI;

internal class Options
{
    [Option('b', "branch", Required = false, HelpText = "Dofus branch is [beta, dofus3, main], where beta and dofus3 are current versions and main is 2.73")]
    public string Branch { get; set; }

    [Option('o', "output", Required = false, HelpText = "Path to extracted output folder, AnkaDB")]
    public string OutputPath { get; set; }

    [Option('i', "input", Required = false, HelpText = "Path to Dofus folder")]
    public string DofusFolderPath { get; set; }

    [Option('w', "workspace", Required = false, HelpText = "Path to Melony workspace folder")]
    public string MelonyFolderPath { get; set; }


    [Option('d', "debuglocaldata", Required = false, HelpText = "Debug local data (removes bepin setup, assets and model extractiong)")]
    public bool DebugLocalData { get; set; }

    [Option("install_melon", Required = false)]
    public bool InstallMelon { get; set; }

    [Option("melon_version", Required = false)]
    public string MelonVersion { get; set; } = "0.7.3";

    [Option('a', "assetripper", Required = false, HelpText = "Path to AssetRipper executable")]
    public string? AssetRippeFolderPath { get; set; }

    [Option('u', "unityversion", Required = false, HelpText = "Unity version", Default = "6000.1.2f1")]
    public string UnityVersion { get; set; }
}
