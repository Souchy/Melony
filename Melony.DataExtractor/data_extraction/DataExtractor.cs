using Il2CppCore.DataCenter;
using Il2CppCore.DataCenter.Metadata.Appearance;
//using Il2CppCore.DataCenter.Metadata.Idol;
using Il2CppCore.DataCenter.Metadata.Quest;
using Il2CppCore.DataCenter.Metadata.Social;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Melony.DataExtractor.data_extraction;

public static class TypeExtensions
{
    public static bool IsAnkama(this Type type) => type.Assembly.FullName.StartsWith("Il2CppAnkama");
    public static bool IsExtractTarget(this Type type)
    {
        var name = type.GetSanitizedFullName();
        return name.StartsWith("Core.DataCenter") || name.StartsWith("Metadata");
    }

    public static string GetSanitizedNamespace(this Type type)
    {
        if (type.IsAnkama())
            return type.Namespace.Replace(DataExtractor.NamespacePrefix, "");
        return type.Namespace;
    }
    public static string GetSanitizedFullName(this Type type)
    {
        if (type.IsAnkama())
            return type.FullName.Replace(DataExtractor.NamespacePrefix, "");
        return type.FullName;
    }
}

public class DataExtractor
{
    public static List<string> OldJsons { get; set; }

    public static List<Type> dangerousTypes = [
        //typeof(IdolData), typeof(IdolsPresetIcons), typeof(SocialTagsTypes), typeof(SkinPositions),
        //typeof(Houses), typeof(HintCategory), typeof(Hints)
    ];
    public static List<Type> rootTypes = [
        //typeof(Idols), typeof(IdolsPresetIcons), typeof(SocialTagsTypes), typeof(SkinPositions),
    ];
    public const int FAST_TAKES = 5;
    public static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        IncludeFields = false,
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        IgnoreReadOnlyProperties = false,
    };
    public static bool debug = false;
    public const string NamespacePrefix = "Il2Cpp";

    public static void ExtractAll()
    {
        var roots = getRoots();
        Core.Logger.Msg($"Extracting ROOTs (" + roots.Count() + ") =================");
        Core.Logger.Msg(string.Join(", ", roots.Select(p => p.GetType().Name)));

        var tasks = roots.Select(ExtractRootStep1);

        Task.WaitAll([.. tasks]);
        Task.WaitAll(
            ExtractLocale("i18n/de.i18n.json", "Dofus_Data/StreamingAssets/Content/I18n/de.bin"),
            ExtractLocale("i18n/en.i18n.json", "Dofus_Data/StreamingAssets/Content/I18n/en.bin"),
            ExtractLocale("i18n/es.i18n.json", "Dofus_Data/StreamingAssets/Content/I18n/es.bin"),
            ExtractLocale("i18n/fr.i18n.json", "Dofus_Data/StreamingAssets/Content/I18n/fr.bin"),
            ExtractLocale("i18n/pt.i18n.json", "Dofus_Data/StreamingAssets/Content/I18n/pt.bin")
        );

        Core.Logger.Msg($"Extracting ROOTs DONE =================");
    }

    private static IEnumerable<object> getRoots()
    {
        DataCenterModule.LoadData();

        Core.Logger.Msg($"Get Roots");
        //DataCenterModule.IssueLoadRequest<AchievementCategories>();

        //Core.Logger.Msg($"Get Roots 2");
        //var asd = DataCenterModule.RequestRootModule<AchievementCategoriesRoot>();
        //asd.WaitForCompletion();
        //Core.Logger.Msg($"Achievs task: {asd}");
        //Core.Logger.Msg($"Achievs null?: {DataCenterModule.achievementCategoriesRoot == null}");

        //Core.Logger.Msg($"Get Roots 3");
        //DataCenterModule.IssueLoadRequest<AchievementCategoriesRoot>();
        //Core.Logger.Msg($"Get Roots 4");
        //DataCenterModule.LoadData();

        //Thread.Sleep(10_000);

        //DataCenterModule.GetDataRoot<AchievementCategories>();
        //Items baguette = DataCenterModule.itemsRoot.GetObjectById(25219);
        //Core.Logger.Msg("baguette: " + baguette.GetType() + ", " + baguette.GetType().BaseType);
        var type = typeof(DataCenterModule);
        Core.Logger.Msg($"Datacenter type: " + type?.FullName);
        var props = type.GetProperties();
        Core.Logger.Msg($"Datacenter props count: " + props.Length);
        Core.Logger.Msg($"Datacenter props: " + string.Join(", ", props.Select(p => p?.Name)));

        //Core.Logger.Msg($"Achievs null?: {DataCenterModule.achievementCategoriesRoot == null}");
        //Core.Logger.Msg($"Achievs cached null?: {DataCenterModule.s_achievementCategoriesRootCached == null}");
        //var achievs = DataCenterModule.achievementCategoriesRoot.GetObjects();
        ////var achievs = DataCenterModule.s_achievementCategoriesRootCached.GetObjects();
        //Core.Logger.Msg($"Achievs count: {achievs.Count}");
        //Core.Logger.Msg($"Achievs[0]: {achievs[0]}");

        // Roots are properties of DataCenterModule
        var roots = typeof(DataCenterModule).GetProperties().Where(p => p.Name.EndsWith("Root")) // && !p.Name.StartsWith("s_"));
        .Select(prop =>
        {
            try
            {
                //Core.Logger.Msg($"Datacenter prop: " + prop.Name);
                if (dangerousTypes.Select(t => t.Name.ToLower() + "root").Contains(prop.Name.ToLower()))
                {
                    Core.Logger.Warning($"Ignoring root: " + prop.Name);
                    return null;
                }
                var val = prop.GetValue(typeof(DataCenterModule));
                if (val == null)
                {
                    //var asd = DataCenterModule.RequestRootModule<AchievementCategoriesRoot>();
                    //asd.WaitForCompletion();
                    if (val == null)
                        Core.Logger.Error($"Root is null: " + prop.Name);

                    var mod = typeof(DataCenterModule);
                    var loadTask = mod.GetMethod(nameof(DataCenterModule.RequestRootModule)).MakeGenericMethod(prop.PropertyType).Invoke(null, []);
                    var taskWait = loadTask.GetType().GetMethod(nameof(AsyncOperationHandle.WaitForCompletion));
                    taskWait.Invoke(loadTask, []);

                    if (val != null)
                        Core.Logger.MsgPastel($"Root loaded after request: " + prop.Name);
                }
                return val;
            }
            catch (Exception ex)
            {
                Core.Logger.Error("Exception ExtractAll (" + prop.Name + "): " + ex.Message);
                return null;
            }
        })
        .Where(r => r != null).ToList();
        return roots;
    }

    private static async Task ExtractLocale(string filename, string binFile)
    {
        binFile = Path.Combine(Core.DofusDirectory, binFile);
        Core.Logger.Msg($"Extracting locale from {binFile}...");
        Il2CppCore.Localization.LocalizationTable table = Il2CppCore.Localization.LocalizationTable.ReadFrom(binFile);

        Dictionary<int, string> entries = new();
        foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, uint> entry in table.m_header.m_integerKeyedOffsets)
        {
            if (!table.TryLookup(entry.Key, out string output))
            {
                continue;
            }

            entries[entry.Key] = output;
        }

        Melony.Classes.Models.I18N.LocalizationTable localizationTable = new() { LanguageCode = table.m_header.languageCode, Entries = entries };

        string path = Path.Join(Core.OutputDirectory, filename);
        var folder = path[0..path.LastIndexOf("/")];
        Directory.CreateDirectory(folder);

        await using FileStream stream = File.OpenWrite(path);
        await JsonSerializer.SerializeAsync(stream, localizationTable, JsonSerializerOptions);
        stream.Flush();

        Core.Logger.Msg($"Extracted locale {table.m_header.languageCode} to {path}.");
    }

    private static async Task ExtractRootStep1(object v)
    {
        try
        {
            //Core.Logger.Msg($"Datacenter prop: " + v.GetType().Name);
            var rootType = v.GetType();
            var rootTypeBase = rootType.BaseType;
            var meth0 = rootTypeBase.GetMethod("GetObjects");
            var objects = meth0.Invoke(v, []);
            //Core.Logger.Msg($"Transforming root objects: " + objects + ": " + objects?.GetType().FullName);
            var objectsvalues = objects.GetType().GetProperty("_items").GetValue(objects);
            var items = objectsvalues as IEnumerable;
            var size = objects.GetType().GetProperty("_size").GetValue(objects);
            //Core.Logger.Msg($"Transforming root items (" + size + "): " + items + ": " + items?.GetType().FullName);
            var itemType = items.GetType().GenericTypeArguments[0];
            if (dangerousTypes.Contains(itemType))
                return;
            //ExtractRoots.debug = itemType.Name == "Items";
            //Core.Logger.Msg($"Transforming root list type:  {itemType.Name}"); // + items.Count);
            var genericType = Converter.GetCorrespondingType(items.GetType());
            //Core.Logger.Msg($"Transforming root new list type: " + genericType.FullName);
            var items2 = Activator.CreateInstance(genericType) as ICollection;
            var methAdd = genericType.GetMethod("Add");
            rootTypes.Add(itemType);

            //return (items, items2, itemType, methAdd);
            await ExtractRootStep2(v.GetType().Name, items, items2, itemType, methAdd);
        }
        catch (Exception ex)
        {
            Core.Logger.Error("Exception ExtractRootStep1 prop (" + v.GetType().Name + "): " + ex.Message);
            //continue;
        }
    }

    private static readonly Regex SplitOnCapitalsRegex = new Regex(@"(?<!^)(?=[A-Z])", RegexOptions.Compiled);

    public static Dictionary<string, string> JsonNameMapping = [];

    private static async Task ExtractRootStep2(string rootTypeName, IEnumerable items, ICollection items2, Type itemType, MethodInfo methAdd)
    {
        if (dangerousTypes.Contains(itemType))
            return;
        try
        {
            var folder = itemType.Namespace.Replace(NamespacePrefix, "").Replace(".", "/") + "/";
            string path = Path.Join(Core.OutputDirectory, folder);
            Directory.CreateDirectory(path);


            #region Fix name change beta 3.3
            string rootName = rootTypeName.Replace("DataRoot", "");
            string typeName = itemType.Name.Replace("Data", "");
            // take rootName unless there's already files with typeName or a plural match
            string jsonName = rootName;

            string? preventedChange = null;
            if (OldJsons.Any(f => f == rootName))
            {
                //JsonNameMapping[rootName] = rootName;
                OldJsons.Remove(rootName);
            }
            else
            if (OldJsons.Any(f => f == typeName))
            {
                if(Core.PreventTypeNameChange) jsonName = typeName;
                JsonNameMapping[typeName] = rootName;
                OldJsons.Remove(typeName);
                preventedChange = Core.PreventTypeNameChange ? "Prevent by " : "Changed ";
                preventedChange += $"'type': {typeName} becomes {rootName}";
            }
            else
            {
                for (int i = 0; i < OldJsons.Count; i++)
                {
                    var a = OldJsons[i];

                    var dataA = SplitOnCapitalsRegex.Split(a).ToList();
                    var dataB = SplitOnCapitalsRegex.Split(typeName).ToList();
                    dataA.Remove("Jnt");
                    dataB.Remove("Jnt");
                    if (dataA.Count != dataB.Count)
                        continue;

                    string pluralA = string.Join("", dataA.Select(Plural));
                    string pluralB = string.Join("", dataB.Select(Plural));

                    bool valid = pluralA == pluralB;
                    if (valid)
                    {
                        if (Core.PreventTypeNameChange) jsonName = a;
                        JsonNameMapping[a] = rootName;
                        OldJsons.Remove(a);

                        preventedChange = Core.PreventTypeNameChange ? "Prevent by " : "Changed ";
                        preventedChange += $"'s': {a} becomes {rootName}";
                        break;
                    }
                }
            }
            #endregion

            var jsonPath = Path.Combine(path, jsonName);
            Core.Logger.Msg($"Extracting ROOT of type {typeName} to {jsonPath}-#.json.");

            if (preventedChange != null)
                Core.Logger.Msg(preventedChange);

            int count = 0;
            foreach (var item in items)
            {
                if (item is null) continue;
                //if (count == FAST_TAKES) break;
                count++;
                var item2 = Converter.ConvertType(item, count.ToString());
                if (item2 != null)
                    methAdd.Invoke(items2, [item2]);
                //if (count == 1)
                //{
                //    Core.Logger.Msg($"ConvertType {item.GetType().FullName} to {item2.GetType().FullName}");
                //}
            }

            //await using FileStream stream = File.OpenWrite($"{path}/{typeName}.json");
            //await JsonSerializer.SerializeAsync<object>(stream, items2, ExtractorBehaviour.JsonSerializerOptions);
            //stream.Flush();

            var json = JsonSerializer.Serialize(items2, JsonSerializerOptions);
            byte[] info = new UTF8Encoding(true).GetBytes(json);

            const int max_size = 20 * 1000 * 1000;
            int file_id = 0;
            int offset = 0;
            int remaining = info.Length; // typeName;
            do
            {
                int length = Math.Min(remaining, max_size);
                await using FileStream stream = File.OpenWrite($"{jsonPath}-{file_id}.json");
                await stream.WriteAsync(info.AsMemory(offset, length));
                await stream.FlushAsync();
                offset += length;
                remaining = info.Length - offset;
                file_id++;
            } while (remaining > 0);

            Core.Logger.Msg($"Extracted ROOT of type {typeName}. ({count}), bytes: {info.Length}");
        }
        catch (Exception ex)
        {
            Core.Logger.Error($"Exception ExtractRootStep2 ROOT (" + itemType.FullName + "): " + ex.Message + " -> " + ex.StackTrace);
        }
    }


    // Simple Levenshtein implementation
    static int LevenshteinDistance(string s, string t)
    {
        int[,] d = new int[s.Length + 1, t.Length + 1];
        for (int i = 0; i <= s.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= t.Length; j++) d[0, j] = j;
        for (int i = 1; i <= s.Length; i++)
        {
            for (int j = 1; j <= t.Length; j++)
            {
                int cost = (s[i - 1] == t[j - 1]) ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(
                    d[i - 1, j] + 1,
                    d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }
        return d[s.Length, t.Length];
    }

    public static string Plural(string s)
    {
        if (s.EndsWith("s"))
            return s;
        if(s.EndsWith("us"))
            return s + "es";
        if (s.EndsWith("y"))
            return s + "ies";
        if (s.EndsWith("f"))
            return s + "ves";
        return s + "s";
    }

}
