using Il2CppCore.DataCenter.Metadata.Item;
using MelonLoader;
using MelonLoaderPlugin1.cs_generation;

namespace Melon.ClassExtractor.cs_generation;

internal class ClassExtractor
{
    private const string NamespacePrefix = "Il2Cpp";

    public static void GetAllModels()
    {
        Core.Logger.Msg("====== ASSEMBLIES ======");

        var il2Assembly = typeof(ItemData).Assembly;
        Core.Logger.Msg(il2Assembly);

        var types = il2Assembly.GetTypes();
        Core.Logger.Msg($"{il2Assembly.GetTypes().Length}, {il2Assembly.GetExportedTypes().Length}, {il2Assembly.GetForwardedTypes().Length}, {il2Assembly.GetValidTypes().Count()}");
        Core.Logger.Msg(string.Join(", ", types.Where(t => t.GetSanitizedFullName().ToLower().StartsWith("Core.DataCenter.Metadata".ToLower())).Select(t => t.FullName)));

        List<Type> dofusTypes = types.Where(t =>
        {
            if (t.IsGenericType)
                return false;
            string fullname = t.GetSanitizedFullName(); //.FullName.Substring(NamespacePrefix.Length);
            //Core.Logger.Msg(fullname);

            if (!(
                //t.FullName.ToLower().StartsWith("Core.DataCenter".ToLower()) ||
                //t.FullName.ToLower().StartsWith("Metadata.".ToLower())
                fullname.ToLower().StartsWith("Core.DataCenter.Metadata".ToLower()) ||
                fullname.ToLower().StartsWith("Core.DataCenter.Types".ToLower()) ||
                fullname.ToLower().StartsWith("Core.DataCenter.Interfaces".ToLower()) ||
                fullname.ToLower().StartsWith("Metadata.Enums.".ToLower()) ||
                fullname.ToLower().StartsWith("Metadata.Appearance.".ToLower())
                ))
                return false; //continue;
            if (fullname.EndsWith("Root") || t.Name.StartsWith("__")) // || t.Namespace.EndsWith(".Sound"))
                return false; //continue;
            //Core.Logger.Msg(t.FullName);

            return true;
        }).ToList();

        var normal = new WriteCSharp(false);
        var poly = new WriteCSharp(true);

        var tasks = dofusTypes.Select(t =>
        {
            return Task.WhenAll(
                normal.WriteCS(t),
                poly.WriteCS(t)
            );
        }).ToArray();

        Task.WaitAll(tasks);

        Core.Logger.Msg("====== DONE WRITE CSHARP ======");
    }

}
