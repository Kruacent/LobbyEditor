using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class LobbyExporter
{
    private const string OutputPath = "../My-Kruacent-Exiled/KruacentExiled/Map/Others/LobbyRoom/LobbyRoomModel.cs";
    private const string Namespace = "KruacentExiled.Map.Others.LobbyRoom";

    private sealed class Group
    {
        public string Name;
        public readonly List<string> Lines = new List<string>();
    }

    private sealed class Context
    {
        public Transform Root;
        public readonly List<string> Warnings = new List<string>();
        public LobbySpawn Spawn;
        public float LightMultiplier;
        public Vector3 RoomCenter;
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
        Context context = new Context { Root = root.transform, LightMultiplier = root.lightMultiplier, RoomCenter = root.roomCenter };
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

        if (context.Spawn == null)
        {
            context.Warnings.Add("Pas de LobbySpawn : spawn au centre du lobby.");
        }

        string code = Write(root, context, groups);
        string projectFolder = Path.GetDirectoryName(Application.dataPath);
        string path = Path.GetFullPath(Path.Combine(projectFolder, OutputPath));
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
        Quaternion localRotation = Quaternion.Inverse(context.Root.rotation) * transform.rotation;
        Vector3 rotation = Euler(localRotation);
        Vector3 scale = Divide(transform.lossyScale, context.Root.lossyScale);
        string isStatic = B(transform.gameObject.isStatic);

        if (transform.TryGetComponent(out LobbyTarget _))
        {
            lines.Add($"b.Target({V3(position)}, {F(rotation.y)});");
        }
        else if (transform.TryGetComponent(out LobbyWorkstation _))
        {
            lines.Add($"b.Workstation({V3(position)}, {F(rotation.y)});");
        }
        else if (transform.TryGetComponent(out LobbyCapybara _))
        {
            lines.Add($"b.Capybara({V3(position)}, {F(rotation.y)});");
        }
        else if (transform.TryGetComponent(out LobbyText text))
        {
            lines.Add($"b.Text({V3(position)}, {V3(rotation)}, {V3(scale)}, \"{Escape(text.text)}\", {isStatic});");
        }
        else if (transform.TryGetComponent(out LobbySpawn spawn))
        {
            context.Spawn = spawn;
        }
        else if (TryGetPrimitive(transform, out PrimitiveType type, out Color color, out bool collidable))
        {
            if (type == PrimitiveType.Cube && !KeepCube(transform, color) && LobbyQuads.IsFlat(scale, collidable))
            {
                LobbyQuads.Flatten(context.RoomCenter, ref position, ref localRotation, ref scale);
                rotation = Euler(localRotation);
                type = PrimitiveType.Quad;
            }

            lines.Add($"b.Primitive(PrimitiveType.{type}, {V3(position)}, {V3(rotation)}, {V3(scale)}, {C(color)}, {B(collidable)}, {isStatic});");
        }
        else if (transform.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null && transform.GetComponent<TextMesh>() == null)
        {
            context.Warnings.Add($"{transform.name} : maillage « {filter.sharedMesh.name} » ignoré (seuls Cube, Sphere, Cylinder, Capsule, Plane, Quad passent en jeu).");
        }

        if (transform.TryGetComponent(out LobbySpeaker speaker))
        {
            Vector3 soundPosition = context.Root.InverseTransformPoint(speaker.GetCenter());
            lines.Add($"b.Speaker({V3(soundPosition)});");
        }

        if (transform.TryGetComponent(out LobbyInteractable interactable))
        {
            Vector3 center = context.Root.InverseTransformPoint(transform.TransformPoint(interactable.center));
            Vector3 angles = Euler(Quaternion.Inverse(context.Root.rotation) * transform.rotation);
            Vector3 size = Vector3.Scale(Divide(transform.lossyScale, context.Root.lossyScale), interactable.size);

            if (string.IsNullOrWhiteSpace(interactable.action))
            {
                context.Warnings.Add($"{transform.name} : Interactable sans action.");
            }

            lines.Add($"b.Interactable({V3(center)}, {V3(angles)}, {V3(size)}, \"{Escape(interactable.action)}\", {F(interactable.duration)});");
        }

        if (transform.TryGetComponent(out Light light) && light.enabled)
        {
            if (light.type == LightType.Point)
            {
                Color lightColor = light.color;
                lightColor.a = 1f;
                lines.Add($"b.Light({V3(position)}, {C(lightColor)}, {F(light.intensity * context.LightMultiplier)}, {F(light.range)}, {isStatic});");
            }
            else
            {
                context.Warnings.Add($"{transform.name} : seules les lumières Point sont exportées.");
            }
        }

        foreach (Transform child in transform)
        {
            Collect(child, context, lines);
        }
    }

    private static bool KeepCube(Transform transform, Color color)
    {
        if (color.a < 0.99f) return true;

        return transform.TryGetComponent(out LobbyPrimitive primitive) && primitive.keepCube;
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
        if (context.Spawn != null)
        {
            spawnPoint = context.Root.InverseTransformPoint(context.Spawn.transform.position);
        }

        StringBuilder sb = new StringBuilder();
        void W(string line) => sb.Append(line).Append('\n');

        W("// -----------------------------------------------------------------------\n// This code is auto-generated by LobbyEditor project\n// -----------------------------------------------------------------------");
        W("using UnityEngine;");
        W("");
        W($"namespace {Namespace}");
        W("{");
        W("    internal static class LobbyRoomModel");
        W("    {");
        W($"        public static readonly Vector3 SpawnPoint = {V3(spawnPoint)};");
        W($"        public static readonly Vector3 RoomCenter = {V3(root.roomCenter)};");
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

    private static string B(bool value)
    {
        if (value) return "true";
        return "false";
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
}
