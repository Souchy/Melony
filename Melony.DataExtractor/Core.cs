using MelonLoader;
using Melony.DataExtractor;
using System.Text.Json;

[assembly: MelonInfo(typeof(Core), "Melon.DataExtractor", "1.0.0", "Blank", null)]
[assembly: MelonGame("Ankama", "Dofus")]

namespace Melony.DataExtractor;

public class Core : MelonPlugin
{
    public const string GenFolder = "GenMelonPoly"; // GenPolymorphic
    public const string ClassProject = "Melony.Classes";
    public static bool PreventTypeNameChange = true;

    public static string OutputDirectory;
    public static string DofusDirectory;

    public static MelonLogger.Instance Logger { get; private set; }

    public override void OnPreInitialization()
    {
        LoggerInstance.Msg("Pre-initialization.");
        Logger = LoggerInstance;

        OutputDirectory = Path.Combine(Environment.GetEnvironmentVariable("OUTPUT_DIR"), "data");
        DofusDirectory = Environment.GetEnvironmentVariable("DOFUS_DIR");
        PreventTypeNameChange = Environment.GetEnvironmentVariable("PREVENT_TYPE_NAME_CHANGE")?.Equals("true", StringComparison.InvariantCultureIgnoreCase) ?? PreventTypeNameChange;

        LoggerInstance.Msg("OutputDirectory: " + OutputDirectory);
        LoggerInstance.Msg("DofusDirectory: " + DofusDirectory);
    }

    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("Initialized.");
        data_extraction.DataExtractor.OldJsons = Directory.GetFiles(OutputDirectory,  "*.json", SearchOption.AllDirectories).ToList();
        data_extraction.DataExtractor.OldJsons = data_extraction.DataExtractor.OldJsons.Select(json => 
            json.Replace("/", "\\")
            .Split("\\").Last()
            .Split("-").First()
        ).ToList();

        Directory.Delete(OutputDirectory, true);
        Directory.CreateDirectory(OutputDirectory);
        data_extraction.DataExtractor.ExtractAll();
        File.WriteAllText(
            Path.Combine(OutputDirectory, "map_classes.json"), 
            JsonSerializer.Serialize(data_extraction.DataExtractor.JsonNameMapping, data_extraction.DataExtractor.JsonSerializerOptions)
        );
        LoggerInstance.Msg("DONE DATA");
    }
}