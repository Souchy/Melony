using Il2CppInterop.Runtime.InteropTypes;

namespace Melony.DataExtractor.data_extraction;

internal static class SubtypeCasting
{

    public static Type[] GetSubTypes(Type parentType)
    {
        var assemblyTypes = parentType.Assembly.GetTypes();
        var types = assemblyTypes.Where(t =>
        {
            if (t.IsGenericType)
                return false;
            if (t == parentType)
                return false;
            if (!parentType.IsAssignableFrom(t))
                return false;
            return true;
        });
        return types.ToArray();
    }

    public static object Converts(object original, Il2CppObjectBase b)
    {
        List<object> converts = [b];

        var bt = b.GetType();
        var subtypes = GetSubTypes(bt);

        for (int i = 0; i < subtypes.Length; i++)
        {
            var st = subtypes[i];
            try
            {
                var mod = typeof(Il2CppObjectBase);
                var casted = mod.GetMethod(nameof(Il2CppObjectBase.TryCast)).MakeGenericMethod(st).Invoke(b, []);

                if (casted != null)
                {
                    converts.Add(casted);
                }
            }
            catch (Exception ex)
            {
                Core.Logger.Msg($"Exception while trying to convert {bt} to {st}: {ex.Message}\n{ex.StackTrace}");
            }
        }

        object lowestSubTypedObject = converts[0];
        for(int i = 0; i < converts.Count; i++)
        {
            if (lowestSubTypedObject.GetType().IsAssignableFrom(converts[i].GetType()))
            {
                lowestSubTypedObject = converts[i];
            }
        }
        //if (b is EffectInstanceData)
        //{
        //    Core.Logger.Msg("type of b: " + b.GetType() + ", vs original: " + original.GetType());
        //    Core.Logger.Msg("subtypes: " + string.Join(", ", subtypes.Select(t => t.FullName)));
        //    Core.Logger.Msg("Converted types: " + string.Join(", ", converts.Select(o => o.GetType().FullName)));
        //    Core.Logger.Msg("Chosen type: " + lowestSubTypedObject.GetType().FullName);
        //}
        return lowestSubTypedObject;
    }

}
