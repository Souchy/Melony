using Il2CppNewtonsoft.Json.Linq.JsonPath;
using Melon.ClassExtractor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MelonLoaderPlugin1.cs_generation;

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
            return type.Namespace.Replace(WriteCSharp.NamespacePrefix, "");
        return type.Namespace;
    }
    public static string GetSanitizedFullName(this Type type)
    {
        if (type.IsAnkama())
            return type.FullName.Replace(WriteCSharp.NamespacePrefix, "");
        return type.FullName;
    }
}

public class WriteCSharp(bool polymorphic)
{
    public const string NamespacePrefix = "Il2Cpp";

    public const BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;

    //public bool polymorphic = false;
    public string RootFolder
    {
        get
        {
            return polymorphic ? "GenMelonPoly" : "GenMelon";
        }
    }

    public async Task WriteCS(Type type)
    {
        try
        {
            var root = Path.Combine(Core.MelonyClassesDirectory, RootFolder); //polymorphic ? ModelExtractor.OutputDirectory.Replace("Generated", RootFolder) : ModelExtractor.OutputDirectory;

            var folderName = type.GetSanitizedNamespace().Replace(".", "/");
            var folderPath = Path.Combine(root, folderName);
            Directory.CreateDirectory(folderPath);
            string filePath = $"{folderPath}/{type.Name}.cs";
            Core.Logger.Msg(filePath);

            var str = "";
            if (type.IsEnum)
            {
                str = typeToEnumString(type);
            }
            else
            if (type.IsValueType)
            {
                str = typeToStructString(type);
            }
            else
            if (type.IsClass)
            {
                str = typeToClassString(type);
            }
            else
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(str))
            {
                var usings = GetUsingsAndNamespace(type, RootFolder);
                await File.WriteAllTextAsync(filePath, usings + str);
            }
        }
        catch (Exception ex)
        {
            Core.Logger.Error("Exception WriteCSharp: " + ex.Message + " -> " + ex.StackTrace);
        }
    }

    public string typeToEnumString(Type type)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"public enum {type.Name} " + "{");
            var names = type.GetEnumNames();
            var values = type.GetEnumValues();
            for (int i = 0; i < names.Length; i++)
            {
                sb.Append('\t');
                sb.Append(names[i]);
                sb.Append(" = ");
                sb.Append(Convert.ToInt32(values.GetValue(i)));
                sb.AppendLine(",");
            }
            sb.AppendLine("}");
            return sb.ToString();
        }
        catch (Exception ex)
        {
            Core.Logger.Error("Exception typeToEnumString (" + type.FullName + "): " + ex.Message + " -> " + ex.StackTrace);
            return null;
        }
    }
    public string typeToStructString(Type type)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"public struct {type.Name} ");
            sb.Append('{');
            sb.AppendLine();
            int i = 1;
            foreach (var field in type.GetFields(bindingFlags))
            {

                if (field.FieldType.Name.EndsWith("Ptr") || field.Name == "WasCollected")
                    continue;
                if (field.DeclaringType != type)
                    continue;
                if (field.Name.Contains(".")) //"_002")) // should be fixed by isVirtual
                    continue;
                var fieldType = ConvertTypeName(field.FieldType);
                sb.Append('\t');
                sb.Append("public ");
                sb.Append(fieldType);
                sb.Append(' ');
                sb.Append(field.Name);
                sb.Append(';');
                sb.Append('\n');
                i++;
            }
            sb.AppendLine("}");
            return sb.ToString();
        }
        catch (Exception ex)
        {
            Core.Logger.Error("Exception typeToStructString (" + type.FullName + "): " + ex.Message + " -> " + ex.StackTrace);
            return null;
        }
    }

    public string GetUsingsAndNamespace(Type type, string folder)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("using UnityEngine;");
        //if (type.GetSanitizedFullName() == "Core.DataCenter.Metadata.Appearance.SkinSlotsRules")
        //    sb.AppendLine("using Metadata.Appearance;");
        //if (type.GetSanitizedFullName() == "Core.DataCenter.Metadata.Sound.SoundBones")
        //    sb.AppendLine($"using static Core.DataCenter.Metadata.Sound.SoundBones;");
        //if (type.Name == "SoundBonesDictionary")
        //{
        //    return null;
        //}
        sb.AppendLine();
        sb.AppendLine($"namespace {folder}." + type.GetSanitizedNamespace() + ";");
        sb.AppendLine();
        return sb.ToString();
    }

    public string typeToClassString(Type type)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            //sb.AppendLine(typeToJsonDerivedString(type));
            sb.Append($"public class {type.Name} ");
            if (type.BaseType != null && type.BaseType.IsExtractTarget()) // (type.BaseType.GetSanitizedFullName().StartsWith("Core.DataCenter") || type.BaseType.GetSanitizedFullName().StartsWith("Metadata")))
            {
                sb.Append(": ");
                sb.AppendLine(ConvertTypeName(type.BaseType, true));
            }
            sb.Append('{');
            sb.AppendLine();
            int i = 1;
            foreach (var prop in type.GetProperties(bindingFlags)) //BindingFlags.Instance))
            {
                if (!PropHasBackingField(type, prop))
                    continue;
                if (prop.Name.EndsWith("k__BackingField"))
                    continue;
                if (prop.PropertyType.Name.EndsWith("Ptr") || prop.Name == "WasCollected") // || prop.Name.StartsWith("m_"))
                    continue;
                if (prop.DeclaringType != type)
                    continue;
                if (prop.Name.Contains('.')) //"_002")) // should be fixed by isVirtual
                    continue;
                var propType = ConvertTypeName(prop.PropertyType);
                sb.Append('\t');
                sb.Append("public ");
                sb.Append(propType);
                sb.Append(' ');
                sb.Append(prop.Name);
                sb.Append(" { get; init; }");
                sb.Append('\n');
                i++;
            }
            sb.AppendLine("}");
            return sb.ToString();
        }
        catch (Exception ex)
        {
            Core.Logger.Error("Exception typeToClassString: " + ex.Message + " -> " + ex.StackTrace);
            return null;
        }
    }

    public bool PropHasBackingField(Type original, PropertyInfo prop)
    {
        // Skip properties that dont have a corresponding field
        Type baseType = original;
        while (baseType != null)
        {
            if (baseType.GetField("NativeFieldInfoPtr_" + prop.Name, BindingFlags.Static | BindingFlags.NonPublic) != null)
                return true;
            if (baseType.GetField("NativeFieldInfoPtr__" + prop.Name + "_k__BackingField", BindingFlags.Static | BindingFlags.NonPublic) != null)
                return true;
            baseType = baseType.BaseType;
        }
        return false;
    }

    public string ConvertTypeName(Type type, bool baseType = false)
    {
        if (polymorphic && !baseType && !type.IsPrimitive && !type.IsEnum && !type.IsGenericType && type != typeof(string)) return "object";

        var propType = type.GetSanitizedFullName();
        if (propType.StartsWith("Core.DataCenter.Metadata")) propType = RootFolder + "." + propType;
        else if (propType.StartsWith("Core.DataCenter.Types")) propType = RootFolder + "." + propType;
        else if (propType.StartsWith("Core.DataCenter.Interfaces")) propType = RootFolder + "." + propType;
        else if (propType.StartsWith("Core.")) propType = type.Name;

        if (propType.StartsWith("Metadata.Enums")) propType = RootFolder + "." + propType;
        if (propType.StartsWith("Metadata.Appearance")) propType = RootFolder + "." + propType;
        else if (propType.StartsWith("Metadata.")) propType = type.Name;

        if (propType.EndsWith("Regex"))
            return typeof(string).FullName;
        propType = propType.Replace("Il2CppSystem.Object", "object");
        propType = propType.Replace("Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray", typeof(string).FullName + "[]");

        if (propType.Contains("+"))
        {
            propType = type.Name;
        }
        if (type.IsGenericType && propType.Contains("`"))
        {
            propType = type.Name;
            propType = propType.Substring(0, propType.IndexOf("`"));
            propType = propType.Replace("Il2CppStructArray", "List");
            propType += "<";
            propType += string.Join(", ", type.GenericTypeArguments.Select(a => ConvertTypeName(a)));
            propType += ">";
        }
        return propType;
    }
}
