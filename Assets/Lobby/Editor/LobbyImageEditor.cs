using System.IO;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LobbyImage))]
public class LobbyImageEditor : Editor
{
    private const string ImagesFolder = "Assets/Lobby/Images";
    private const float BackgroundGap = 0.01f;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        LobbyImage target = (LobbyImage)this.target;

        GUILayout.Space(8f);
        GUILayout.Label("Quads : " + target.transform.childCount);

        if (GUILayout.Button("Choisir une image..."))
        {
            ChooseImage(target);
            GUIUtility.ExitGUI();
        }

        GUI.enabled = target.image != null;
        if (GUILayout.Button("Générer"))
        {
            Generate(target);
        }

        GUI.enabled = true;
        if (GUILayout.Button("Effacer"))
        {
            Clear(target);
        }
    }

    public static void ChooseImage(LobbyImage target)
    {
        string file = EditorUtility.OpenFilePanel("Choisir une image", ImagesFolder, "png,jpg,jpeg");
        if (string.IsNullOrEmpty(file)) return;

        string path = FileUtil.GetProjectRelativePath(file);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
        {
            Directory.CreateDirectory(ImagesFolder);
            path = AssetDatabase.GenerateUniqueAssetPath(ImagesFolder + "/" + Path.GetFileName(file));
            File.Copy(file, path);
            AssetDatabase.ImportAsset(path);
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        if (texture == null)
        {
            EditorUtility.DisplayDialog("Image du lobby", "Unity n'arrive pas à lire cette image.", "OK");
            return;
        }

        Undo.RecordObject(target, "Choisir une image");
        target.image = texture;
        EditorUtility.SetDirty(target);
        Generate(target);
    }

    private static void Clear(LobbyImage target)
    {
        for (int i = target.transform.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(target.transform.GetChild(i).gameObject);
        }
    }

    private static void Generate(LobbyImage target)
    {
        string path = AssetDatabase.GetAssetPath(target.image);
        Texture2D texture = new Texture2D(2, 2);
        if (!File.Exists(path) || !texture.LoadImage(File.ReadAllBytes(path)))
        {
            DestroyImmediate(texture);
            EditorUtility.DisplayDialog("Image du lobby", "Utilise une image PNG ou JPG du projet.", "OK");
            return;
        }

        LobbyImageGrid grid = new LobbyImageGrid(texture.GetPixels(), texture.width, texture.height, target.detail, target.colors);
        DestroyImmediate(texture);

        Clear(target);

        float size = target.width / grid.Width;
        foreach (LobbyImageGrid.Block block in grid.Blocks)
        {
            float x = (block.X + block.Width / 2f - grid.Width / 2f) * size;
            float y = (block.Y + block.Height / 2f - grid.Height / 2f) * size;
            float z = 0f;
            if (!block.IsBackground)
            {
                z = -BackgroundGap;
            }

            Vector3 position = new Vector3(x, y, z);
            Vector3 scale = new Vector3(block.Width * size, block.Height * size, 1f);
            GameObject quad = LobbyTools.Primitive(target.transform, PrimitiveType.Quad, position, scale, block.Color, false);
            quad.isStatic = target.gameObject.isStatic;
            Undo.RegisterCreatedObjectUndo(quad, "Générer l'image");
        }
    }
}
