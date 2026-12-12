using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class LobbyTools
{
    public const string ScenePath = "Assets/Lobby/Lobby.unity";
    private const string MaterialFolder = "Assets/Lobby/Materials";
    private const string FirstOpenKey = "Kruacent.Lobby.SceneCreated";

    static LobbyTools()
    {
        EditorApplication.delayCall += OnFirstLoad;
    }

    private static void OnFirstLoad()
    {
        EnsureMaterials();
        AddWorkstationOnce();
        if (File.Exists(ScenePath) || EditorPrefs.GetBool(FirstOpenKey + Application.dataPath, false)) return;

        EditorPrefs.SetBool(FirstOpenKey + Application.dataPath, true);
    }

    public static void EnsureMaterials()
    {
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
        {
            AssetDatabase.CreateFolder("Assets/Lobby", "Materials");
        }

        CreateMaterial(LobbyPrimitive.OpaqueMaterialPath, false);
        CreateMaterial(LobbyPrimitive.TransparentMaterialPath, true);
    }

    private static void CreateMaterial(string path, bool transparent)
    {
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("[Lobby] shader Standard introuvable, l'aperçu des couleurs sera faux (l'export marche quand même).");
            return;
        }

        Material material = new Material(shader);
        material.EnableKeyword("_EMISSION");
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        material.SetColor("_EmissionColor", Color.black);
        material.SetFloat("_Glossiness", 0.15f);
        if (transparent)
        {
            material.SetFloat("_Mode", 2f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = (int)RenderQueue.Transparent;
        }

        AssetDatabase.CreateAsset(material, path);
    }

    public static Transform Group(Transform root, string name)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(root, false);
        return group.transform;
    }

    public static GameObject Primitive(Transform parent, PrimitiveType type, Vector3 position, Vector3 rotation, Vector3 scale, Color color, bool collidable)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = type.ToString();
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localEulerAngles = rotation;
        go.transform.localScale = scale;
        LobbyPrimitive primitive = go.AddComponent<LobbyPrimitive>();
        primitive.color = color;
        primitive.collidable = collidable;
        primitive.Apply();
        return go;
    }

    public static GameObject Light(Transform parent, Vector3 position, Color color, float intensity, float range)
    {
        GameObject go = new GameObject("Lumière");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
        return go;
    }

    public static GameObject Text(Transform parent, Vector3 position, Vector3 rotation, Vector3 scale, string text)
    {
        GameObject go = new GameObject("Texte");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localEulerAngles = rotation;
        go.transform.localScale = scale;
        LobbyText lobbyText = go.AddComponent<LobbyText>();
        lobbyText.text = text;
        lobbyText.Apply();
        return go;
    }

    public static GameObject Target(Transform parent, LobbyTarget.Kind kind, Vector3 position, float yaw)
    {
        GameObject go = new GameObject("Cible " + kind);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
        go.AddComponent<LobbyTarget>().kind = kind;
        return go;
    }

    public static GameObject Item(Transform parent, bool custom, string item, Vector3 position)
    {
        GameObject go = new GameObject("Objet " + item);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        LobbyItemSpot spot = go.AddComponent<LobbyItemSpot>();
        spot.custom = custom;
        spot.item = item;
        return go;
    }

    private static void AddWorkstationOnce()
    {
        string key = "Kruacent.Lobby.WorkstationAdded" + Application.dataPath;
        if (EditorPrefs.GetBool(key, false)) return;

        LobbyRoot root = Object.FindFirstObjectByType<LobbyRoot>();
        if (root == null) return;

        EditorPrefs.SetBool(key, true);
        if (Object.FindFirstObjectByType<LobbyWorkstation>() != null) return;

        Workstation(Group(root.transform, "Etabli"), new Vector3(3.6f, 0f, -8.3f), 0f);
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        Debug.Log("[Lobby] Établi d'armes ajouté dans le groupe Etabli. Sauvegarde la scène.");
    }

    public static GameObject Workstation(Transform parent, Vector3 position, float yaw)
    {
        GameObject go = new GameObject("Établi d'armes");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
        go.AddComponent<LobbyWorkstation>();
        return go;
    }

    public static GameObject Spawn(Transform parent, Vector3 position, Vector3 facing)
    {
        GameObject go = new GameObject("Spawn");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.LookRotation(facing);
        go.AddComponent<LobbySpawn>();
        return go;
    }

    [MenuItem("Kruacent/Ajouter/Cube", priority = 10)]
    private static void AddCube() => Place(Primitive(null, PrimitiveType.Cube, Vector3.zero, Vector3.zero, Vector3.one, new Color(0.8f, 0.8f, 0.8f), true), "Cube");

    [MenuItem("Kruacent/Ajouter/Cylindre", priority = 11)]
    private static void AddCylinder() => Place(Primitive(null, PrimitiveType.Cylinder, Vector3.zero, Vector3.zero, Vector3.one, new Color(0.8f, 0.8f, 0.8f), true), "Cylindre");

    [MenuItem("Kruacent/Ajouter/Sphère", priority = 12)]
    private static void AddSphere() => Place(Primitive(null, PrimitiveType.Sphere, Vector3.zero, Vector3.zero, Vector3.one, new Color(0.8f, 0.8f, 0.8f), true), "Sphère");

    [MenuItem("Kruacent/Ajouter/Lumière", priority = 13)]
    private static void AddLight() => Place(Light(null, Vector3.zero, new Color(1f, 0.78f, 0.55f), 2f, 10f), "Lumière");

    [MenuItem("Kruacent/Ajouter/Texte", priority = 14)]
    private static void AddText() => Place(Text(null, Vector3.zero, Vector3.zero, Vector3.one, "Texte"), "Texte");

    [MenuItem("Kruacent/Ajouter/Cible Class-D", priority = 15)]
    private static void AddTarget() => Place(Target(null, LobbyTarget.Kind.ClassD, Vector3.zero, 0f), "Cible");

    [MenuItem("Kruacent/Ajouter/Objet à ramasser", priority = 16)]
    private static void AddItem() => Place(Item(null, false, "GunE11SR", Vector3.zero), "Objet");

    [MenuItem("Kruacent/Ajouter/Établi d'armes", priority = 17)]
    private static void AddWorkstation() => Place(Workstation(null, Vector3.zero, 0f), "Établi");

    private static void Place(GameObject go, string label)
    {
        Transform parent = Selection.activeTransform;
        LobbyRoot root = Object.FindFirstObjectByType<LobbyRoot>();
        if (parent == null && root != null) parent = root.transform;
        if (parent != null && parent.GetComponent<LobbyRoot>() == null && parent.parent != null && (parent.GetComponent<MeshRenderer>() != null || parent.GetComponent<Light>() != null))
        {
            parent = parent.parent;
        }

        if (parent != null) go.transform.SetParent(parent, false);

        SceneView view = SceneView.lastActiveSceneView;
        if (view != null)
        {
            go.transform.position = view.pivot;
        }

        Undo.RegisterCreatedObjectUndo(go, "Ajouter " + label);
        Selection.activeGameObject = go;
    }
}
