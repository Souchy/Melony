using Il2CppCore.DataCenter;
using MelonLoader;

[assembly: MelonInfo(typeof(Melon.ClassExtractor.Core), "Melon.ClassExtractor", "1.0.0", "Blank", null)]
[assembly: MelonGame("Ankama", "Dofus")]

namespace Melon.ClassExtractor;

public class Core : MelonPlugin
{
    public static string MelonyClassesDirectory;

    public static MelonLogger.Instance Logger { get; private set; }

    public override void OnPreInitialization()
    {
        LoggerInstance.Msg("Pre-initialization.");
        Logger = LoggerInstance;

        MelonyClassesDirectory = Path.Combine(Environment.GetEnvironmentVariable("MELONY_DIR"), "Melony.Classes");
        LoggerInstance.Msg("MelonyClassesDirectory: " + MelonyClassesDirectory);
    }

    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("Initialized.");

        Logger.Warning("ASS NAME1:" + typeof(DataCenterModule).Assembly.FullName);
        Logger.Warning("ASS NAME2:" + typeof(DataCenterModule).AssemblyQualifiedName);

        cs_generation.ClassExtractor.GetAllModels();
        LoggerInstance.Msg("DONE CLASSES");
    }
}