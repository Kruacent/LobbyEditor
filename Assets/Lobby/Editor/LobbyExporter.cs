using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class LobbyExporter
{
    private sealed class Group
    {
        public string Name;
        public readonly List<string> Lines = new List<string>();
    }

    private sealed class Context
    {
        public Transform Root;
        public readonly List<string> Spots = new List<string>();
        public readonly List<string> Warnings = new List<string>();
        public LobbySpawn Spawn;
    }

    [MenuItem("Kruacent/Exporter le lobby en C# %#e", priority = 1)]
    public static void ExportMenu()
    {
        LobbyRoot root = UnityEngine.Object.FindFirstObjectByType<LobbyRoot>();
        if (root == null)
        {
            EditorUtility.DisplayDialog("Export du lobby", "Aucun objet avec le composant LobbyRoot dans la scène.", "OK");
            return;
        }

        try
        {
            string path = Export(root, out int count, out List<string> warnings);
            string message = $"{count} éléments exportés vers :\n{path}";
            if (warnings.Count > 0)
            {
                message += "\n\nAvertissements :\n" + string.Join("\n", warnings.GetRange(0, Math.Min(10, warnings.Count)));
            }

            Debug.Log("[Lobby] " + message);
            EditorUtility.DisplayDialog("Export du lobby", message + "\n\nRecompile le plugin pour l'avoir en jeu.", "OK");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Export du lobby", "Échec de l'export : " + e.Message, "OK");
        }
    }

    public static string Export(LobbyRoot root, out int count, out List<string> warnings)
    {
        Context context = new Context { Root = root.transform };
        List<Group> groups = new List<Group>();
        HashSet<string> names = new HashSet<string>();
        count = 0;

        foreach (Transform child in root.transform)
        {
            Group group = new Group { Name = UniqueName(Sanitize(child.name), names) };
            Collect(child, context, group.Lines);
            if (group.Lines.Count > 0)
            {
                groups.Add(group);
                count += group.Lines.Count;
            }
        }

        count += context.Spots.Count;
        if (context.Spawn == null)
        {
            context.Warnings.Add("Pas de LobbySpawn : spawn au centre du lobby.");
        }

        string code = Write(root, context, groups);
        string projectFolder = Path.GetDirectoryName(Application.dataPath);
        string path = Path.GetFullPath(Path.Combine(projectFolder, root.outputPath));
        string directory = Path.GetDirectoryName(path);
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException("Dossier introuvable : " + directory);
        }

        File.WriteAllText(path, code, new UTF8Encoding(false));
        warnings = context.Warnings;
        return path;
    }

    private static void Collect(Transform transform, Context context, List<string> lines)
    {
        if (!transform.gameObject.activeInHierarchy) return;

        Vector3 position = context.Root.InverseTransformPoint(transform.position);
        Vector3 rotation = Euler(Quaternion.Inverse(context.Root.rotation) * transform.rotation);
        Vector3 scale = Divide(transform.lossyScale, context.Root.lossyScale);

        if (transform.TryGetComponent(out LobbyTarget target))
        {
            lines.Add($"b.Target(ShootingTargetType.{target.kind}, {V3(position)}, {F(rotation.y)});");
        }
        else if (transform.TryGetComponent(out LobbyWorkstation workstation))
        {
            lines.Add($"b.Workstation({V3(position)}, {F(rotation.y)});");
        }
        else if (transform.TryGetComponent(out LobbyText text))
        {
            lines.Add($"b.Text({V3(position)}, {V3(rotation)}, {V3(scale)}, \"{Escape(text.text)}\");");
        }
        else if (transform.TryGetComponent(out LobbySpawn spawn))
        {
            context.Spawn = spawn;
        }
        else if (transform.TryGetComponent(out LobbyItemSpot spot))
        {
            AddSpot(spot, position, context);
        }
        else if (TryGetPrimitive(transform, out PrimitiveType type, out Color color, out bool collidable))
        {
            lines.Add($"b.Primitive(PrimitiveType.{type}, {V3(position)}, {V3(rotation)}, {V3(scale)}, {C(color)}, {(collidable ? "true" : "false")});");
        }
        else if (transform.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null && transform.GetComponent<TextMesh>() == null)
        {
            context.Warnings.Add($"{transform.name} : maillage « {filter.sharedMesh.name} » ignoré (seuls Cube, Sphere, Cylinder, Capsule, Plane, Quad passent en jeu).");
        }

        if (transform.TryGetComponent(out Light light) && light.enabled)
        {
            Color lightColor = light.color;
            if (light.type == LightType.Spot)
            {
                lines.Add($"b.SpotLight({V3(position)}, {V3(rotation)}, {C(new Color(lightColor.r, lightColor.g, lightColor.b))}, {F(light.intensity)}, {F(light.range)}, {F(light.spotAngle)});");
            }
            else if (light.type == LightType.Point)
            {
                lines.Add($"b.Light({V3(position)}, {C(new Color(lightColor.r, lightColor.g, lightColor.b))}, {F(light.intensity)}, {F(light.range)});");
            }
            else
            {
                context.Warnings.Add($"{transform.name} : seules les lumières Point et Spot sont exportées.");
            }
        }

        foreach (Transform child in transform)
        {
            Collect(child, context, lines);
        }
    }

    private static void AddSpot(LobbyItemSpot spot, Vector3 position, Context context)
    {
        string item = (spot.item ?? string.Empty).Trim();
        if (item.Length == 0 || !IsIdentifier(item))
        {
            context.Warnings.Add($"{spot.name} : nom d'objet invalide « {item} ».");
            return;
        }

        context.Spots.Add(spot.custom
            ? $"LobbyRack.Spot.Custom(typeof({item}), {V3(position)}),"
            : $"LobbyRack.Spot.Item(ItemType.{item}, {V3(position)}),");
    }

    private static bool TryGetPrimitive(Transform transform, out PrimitiveType type, out Color color, out bool collidable)
    {
        type = PrimitiveType.Cube;
        color = Color.white;
        collidable = false;

        if (!transform.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null) return false;
        if (!transform.TryGetComponent(out MeshRenderer meshRenderer) || !meshRenderer.enabled) return false;
        if (!Enum.TryParse(filter.sharedMesh.name, out type) || !Enum.IsDefined(typeof(PrimitiveType), type)) return false;

        if (transform.TryGetComponent(out LobbyPrimitive primitive))
        {
            color = primitive.color;
            collidable = primitive.collidable;
        }
        else
        {
            color = meshRenderer.sharedMaterial != null && meshRenderer.sharedMaterial.HasProperty("_Color") ? meshRenderer.sharedMaterial.color : Color.white;
            collidable = transform.TryGetComponent(out Collider collider) && collider.enabled;
        }

        return true;
    }

    private static string Write(LobbyRoot root, Context context, List<Group> groups)
    {
        Vector3 spawnPoint = root.roomCenter;
        spawnPoint.y = 0f;
        Vector3 spawnFacing = Vector3.forward;
        if (context.Spawn != null)
        {
            spawnPoint = context.Root.InverseTransformPoint(context.Spawn.transform.position);
            spawnFacing = context.Root.InverseTransformDirection(context.Spawn.transform.forward);
            spawnFacing.y = 0f;
            spawnFacing = spawnFacing.sqrMagnitude > 0.0001f ? spawnFacing.normalized : Vector3.forward;
        }

        StringBuilder sb = new StringBuilder();
        void W(string line) => sb.Append(line).Append('\n');

        W("using Exiled.API.Enums;");
        W("using KruacentExiled.CustomItems.Items;");
        W("using UnityEngine;");
        W("");
        W("namespace KruacentExiled.Misc.Features.LobbyRoom");
        W("{");
        W("    internal static class LobbyRoomModel");
        W("    {");
        W($"        public static readonly Vector3 SpawnPoint = {V3(spawnPoint)};");
        W($"        public static readonly Vector3 SpawnFacing = {V3(spawnFacing)};");
        W($"        public static readonly Vector3 RoomCenter = {V3(root.roomCenter)};");
        W($"        public static readonly Vector3 RoomHalfExtents = {V3(root.roomHalfExtents)};");
        W("");
        W("        public static readonly LobbyRack.Spot[] RackSpots =");
        W("        {");
        foreach (string spot in context.Spots)
        {
            W("            " + spot);
        }
        W("        };");
        W("");
        W("        public static void Build(LobbyBuilder b)");
        W("        {");
        foreach (Group group in groups)
        {
            W($"            Build{group.Name}(b);");
        }
        W("        }");
        foreach (Group group in groups)
        {
            W("");
            W($"        private static void Build{group.Name}(LobbyBuilder b)");
            W("        {");
            foreach (string line in group.Lines)
            {
                W("            " + line);
            }
            W("        }");
        }
        W("    }");
        W("}");
        return sb.ToString();
    }

    private static Vector3 Euler(Quaternion rotation)
    {
        Vector3 e = rotation.eulerAngles;
        return new Vector3(Wrap(e.x), Wrap(e.y), Wrap(e.z));
    }

    private static float Wrap(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle <= -180f) angle += 360f;
        return angle;
    }

    private static Vector3 Divide(Vector3 a, Vector3 b)
    {
        return new Vector3(Safe(a.x, b.x), Safe(a.y, b.y), Safe(a.z, b.z));
    }

    private static float Safe(float a, float b)
    {
        return Mathf.Approximately(b, 0f) ? a : a / b;
    }

    private static string F(float value)
    {
        string s = Math.Round(value, 3).ToString("0.###", CultureInfo.InvariantCulture);
        if (s == "-0") s = "0";
        return s + "f";
    }

    private static string V3(Vector3 v)
    {
        return $"new Vector3({F(v.x)}, {F(v.y)}, {F(v.z)})";
    }

    private static string C(Color c)
    {
        return c.a < 0.999f
            ? $"new Color({F(c.r)}, {F(c.g)}, {F(c.b)}, {F(c.a)})"
            : $"new Color({F(c.r)}, {F(c.g)}, {F(c.b)})";
    }

    private static string Escape(string text)
    {
        return (text ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", string.Empty).Replace("\n", "\\n");
    }

    private static string Sanitize(string name)
    {
        StringBuilder sb = new StringBuilder();
        bool upper = true;
        foreach (char c in name.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c < 128 && char.IsLetterOrDigit(c))
            {
                sb.Append(upper ? char.ToUpperInvariant(c) : c);
                upper = false;
            }
            else
            {
                upper = true;
            }
        }

        if (sb.Length == 0 || char.IsDigit(sb[0])) sb.Insert(0, "Group");
        return sb.ToString();
    }

    private static string UniqueName(string name, HashSet<string> used)
    {
        string candidate = name;
        int i = 2;
        while (!used.Add(candidate))
        {
            candidate = name + i++;
        }

        return candidate;
    }

    private static bool IsIdentifier(string value)
    {
        if (!char.IsLetter(value[0]) && value[0] != '_') return false;
        foreach (char c in value)
        {
            if (!char.IsLetterOrDigit(c) && c != '_') return false;
        }

        return true;
    }
}
