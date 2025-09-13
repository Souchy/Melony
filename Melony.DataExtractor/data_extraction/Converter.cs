using Il2CppInterop.Runtime.InteropTypes;
using System.Collections;
using System.Reflection;

namespace Melony.DataExtractor.data_extraction;

internal static class Converter
{

    public static object ConvertType(object original, string count = "")
    {
        try
        {
            // Convert to implemented type
            if (original is Il2CppObjectBase b)
            {
                original = SubtypeCasting.Converts(original, b);
                //if(original is EffectInstanceDice d)
                //{
                //    Core.Logger.Warning("ei dicenum: " + original.GetType() + " : " + d.diceNum);
                //}
            }

            var type1 = original.GetType();
            if (type1.FullName.EndsWith("Regex"))
                return ((Il2CppSystem.Text.RegularExpressions.Regex) original).ToString();

            Type type2 = GetCorrespondingType(type1);

            if (DataExtractor.debug && !string.IsNullOrEmpty(count))
                Core.Logger.Msg($"ConvertingType: {type1.FullName} to {type2.FullName}. " + count);

            if (type1 == type2)
                return original;

            var inst = Activator.CreateInstance(type2);
            foreach (var prop in inst.GetType().GetProperties())
            {
                try
                {
                    if (ShouldSkipProperty(inst, original, prop))
                        continue;
                    var oProp = original.GetType().GetProperty(prop.Name, BindingFlags.Instance | BindingFlags.Public); //, BindingFlags.Instance);
                    if (oProp == null)
                    {
                        if (DataExtractor.debug)
                            Core.Logger.Warning($"Converting property original (" + original + "), oProp is null (" + prop.Name + ": " + prop.PropertyType.Name + ").");
                        continue;
                    }
                    var val = ConvertProperty(original, oProp);
                    prop.SetValue(inst, val);
                }
                catch (Exception ex)
                {
                    Core.Logger.Warning($"Exception ConvertingType loop: " + ex.Message + " -> " + ex.StackTrace);
                }
            }
            //Core.Logger.Msg($"Converted type.");
            return inst;
        }
        catch (Exception ex)
        {
            Core.Logger.Warning($"Exception ConvertingType: " + ex.Message + " -> " + ex.StackTrace);
            return null;
        }
    }

    public static object ConvertProperty(object inst, PropertyInfo prop)
    {
        try
        {
            if (DataExtractor.debug) // || inst.GetType() == typeof(SpellZoneDescr) || inst.GetType() == typeof(Spells))
                Core.Logger.Msg($"Converting property  " + inst + "." + prop.Name + ": " + prop.PropertyType.FullName);

            if (prop.PropertyType.IsEnum)
            {
                try
                {
                    return Convert.ToInt32(prop.GetValue(inst));
                }
                catch (Exception ex)
                {
                    Core.Logger.Error($"Exception Converting property enum (" + inst + "." + prop.Name + ": " + prop.PropertyType.FullName + "): " + ex.Message + " -> " + ex.StackTrace);
                    return null;
                }
            }
            else
            if (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string))
            {
                try
                {
                    return prop.GetValue(inst);
                }
                catch (Exception ex)
                {
                    Core.Logger.Error($"Exception Converting property primitive or string (" + inst + "." + prop.Name + ": " + prop.PropertyType.FullName + "): " + ex.Message + " -> " + ex.StackTrace);
                    return null;
                }
            }
            else
            if (prop.PropertyType.IsGenericType)
            {
                return ConvertListProperty(inst, prop);
            }
            else
            {
                var val = prop.GetValue(inst);
                if (val == null) return null;
                var val2 = ConvertType(val);
                if (val2 == null) return null;
                // If the type wasn't converted, it means it's an external type we don't want to include
                if (val2.GetType().IsAnkama()) // (val2.GetType().FullName.StartsWith(DataExtractor.NamespacePrefix + "Core.") || val2.GetType().FullName.StartsWith(DataExtractor.NamespacePrefix + "Metadata."))
                {
                    //Core.Logger.Warning("ConvertingProperty ignore external type: " + inst + "." + prop.Name + ":" + val2.GetType().FullName);
                    return null;
                }
                return val2;
            }
        }
        catch (Exception ex)
        {
            Core.Logger.Warning("Exception ConvertingProperty (" + inst + ", " + prop + "): " + ex.Message + " -> " + ex.StackTrace);
        }
        return null;
    }

    public static object ConvertListProperty(object inst, PropertyInfo prop)
    {
        var val = prop.GetValue(inst);
        if (val == null)
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Converting property list value is null in " + inst + "." + prop.Name + ": " + prop.PropertyType);
            return null;
        }
        var newGenericType = GetCorrespondingType(prop.PropertyType);
        if (newGenericType == prop.PropertyType)
        {
            Core.Logger.Msg($"Converting property list type didn't change");
            return val;
        }
        if (prop.PropertyType.GenericTypeArguments.Length == 1)
        {
            IEnumerable list1 = null;
            if (DataExtractor.debug)
                Core.Logger.Msg("ConvertingProperty list json1: " + val.GetType() + " vs " + newGenericType);
            if (val is IEnumerable)
            {
                list1 = val as IEnumerable;
            }
            else if (val.GetType().Name.Contains("HashSet"))
            {
                // TODO HashSets unsupported for now. Only SpellScripts uses it and it's recursive anyway so we don't care.
                Core.Logger.Error("HashSets not supported for now. " + prop.Name + ": " + val.GetType() + " vs " + newGenericType);
                return null;
            }
            else
            {
                list1 = val.GetType().GetProperty("_items")?.GetValue(val) as IEnumerable;
            }
            ICollection list2 = Activator.CreateInstance(newGenericType) as ICollection;
            //Core.Logger.Msg("ConvertingProperty list json2: " + val.ToString() + " to " + list2);
            if (list1 == null)
            {
                Core.Logger.Error($"Converting property list error - val: " + val + ", list1: " + list1 + ", list2: " + list2);
                return val;
            }
            var meth = newGenericType.GetMethod("Add");

            foreach (var i in list1)
            {
                var item = i;
                if (item is null) continue;
                var item2 = ConvertType(item);
                // faut pas que ce soit un root type, ceux là sont déjà sérializer on their own.
                // faut seulement les référencer par ID plutôt que par object reference, sinon on a une sérialization en boucle infinie
                if (item2 != null && !DataExtractor.rootTypes.Contains(item2.GetType()))
                    meth.Invoke(list2, [item2]);
            }

            return list2;
        }
        else
        if (prop.PropertyType.GenericTypeArguments.Length == 2)
        {
            Core.Logger.Error("Error: unimplemented dictionary: " + inst.GetType().FullName + " -> " + prop.Name + ": " + newGenericType);
            //var dic2 = Activator.CreateInstance(genericType) as IDictionary;
            ////Dictionary<int, int> asd;
            ////asd.Add(0, 0);
            //var meth = genericType.GetMethod("Add");

            //foreach (var item in val)
            //{
            //    var item2 = ConvertType(item.GetType(), item);
            //    meth.Invoke(dic2, [item2]);
            //}
            return null;
        }
        return null;
    }

    public static Type GetCorrespondingType(Type type1)
    {
        try
        {
            if (type1.IsPrimitive)
            {
                return type1;
            }
            if (type1.IsGenericType)
            {
                Type tbase = typeof(List<>);
                if (type1.GenericTypeArguments.Length == 2)
                {
                    tbase = typeof(Dictionary<,>);
                }
                var args = type1.GenericTypeArguments
                    .Select(GetCorrespondingType)
                    .Select(a =>
                    {
                        if (!a.IsPrimitive && !a.IsEnum && !a.IsGenericType && a != typeof(string))
                            return typeof(object);
                        return a;
                    })
                    .ToArray();
                var listType = tbase.MakeGenericType(args);
                return listType;
            }
            if (type1.FullName.EndsWith("Regex")) return typeof(string);
            //if (type1.FullName == "Il2CppSystem.Text.RegularExpressions.Regex") return typeof(string);

            //Type type2 = Type.GetType("Generated." + type1.FullName + ", DDC");
            //Type type2 = Type.GetType("GenPolymorphic." + type1.FullName + ", DDC");
            Type type2 = Type.GetType(Core.GenFolder + "." + type1.GetSanitizedFullName() + ", " + Core.ClassProject);

            //Core.Logger.Msg($"Convert type");

            if (type2 == null) return type1;
            return type2;
        }
        catch (Exception ex)
        {
            Core.Logger.Warning("Exception GetCorrespondingType: " + ex.Message);
            return type1;
        }
    }

    public static bool ShouldSkipProperty(object inst, object original, PropertyInfo prop)
    {
        if (inst == null)
        {
            Core.Logger.Error($"Converting property prop (" + original + "." + prop.Name + "), inst is null.");
            return true;
        }
        if (DataExtractor.rootTypes.Contains(prop.PropertyType))
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip property " + prop.Name + ": " + prop.GetType().FullName);
            return true;
        }
        if (prop.PropertyType.Name == "SpellScripts")
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip weird, SpellScripts should be in rootTypes: " + prop.PropertyType.FullName);
            return true;
        }
        if (prop.PropertyType == typeof(Il2CppSystem.Object))
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip property: IL2.Object");
            return true;
        }
        if (prop.PropertyType.Name.Contains("int*") || prop.PropertyType.Name.Contains("System.IntPtr"))
        {
            if (DataExtractor.debug)
                Core.Logger.Msg($"Skip property: System.IntPtr");
            return true;
        }
        if (prop.Name.EndsWith("Lock"))
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip property: {prop.Name} ends with Lock");
            return true;
        }
        // Skip properties that dont have a corresponding field
        Type baseType = original.GetType();
        bool foundField = false;
        while (baseType != null)
        {
            var staticField = baseType.GetField("NativeFieldInfoPtr_" + prop.Name, BindingFlags.Static | BindingFlags.NonPublic);
            if (staticField != null)
                foundField = true;
            baseType = baseType.BaseType;
        }
        if (!foundField)
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip property: no static field");
            return true;
        }
        if (prop.PropertyType.Name.Contains("MemoizedValues") || prop.Name.ToLower().Contains("memoized"))
        {
            if (DataExtractor.debug)
                Core.Logger.Warning($"Skip property: memoized value");
            return true;
        }
        return false;
    }


}
