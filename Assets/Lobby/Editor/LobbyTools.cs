using UnityEditor;
using UnityEngine;

public static class LobbyTools
{
    private static readonly Color DefaultColor = new Color(0.8f, 0.8f, 0.8f);

    public static GameObject Primitive(Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Color color, bool collidable)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;

        LobbyPrimitive primitive = go.AddComponent<LobbyPrimitive>();
        primitive.color = color;
        primitive.collidable = collidable;
        primitive.Apply();
        return go;
    }

    [MenuItem("Kruacent/Ajouter/Cube", priority = 10)]
    private static void AddCube()
    {
        Place(Primitive(null, PrimitiveType.Cube, Vector3.zero, Vector3.one, DefaultColor, true), "Cube");
    }

    [MenuItem("Kruacent/Ajouter/Cylindre", priority = 11)]
    private static void AddCylinder()
    {
        Place(Primitive(null, PrimitiveType.Cylinder, Vector3.zero, Vector3.one, DefaultColor, true), "Cylindre");
    }

    [MenuItem("Kruacent/Ajouter/Sphère", priority = 12)]
    private static void AddSphere()
    {
        Place(Primitive(null, PrimitiveType.Sphere, Vector3.zero, Vector3.one, DefaultColor, true), "Sphère");
    }

    [MenuItem("Kruacent/Ajouter/Quad", priority = 12)]
    private static void AddQuad()
    {
        Place(Primitive(null, PrimitiveType.Quad, Vector3.zero, Vector3.one, DefaultColor, false), "Quad");
    }

    [MenuItem("Kruacent/Ajouter/Lumière", priority = 13)]
    private static void AddLight()
    {
        GameObject go = new GameObject();
        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.55f);
        light.intensity = 2f;
        light.range = 10f;
        light.shadows = LightShadows.None;
        Place(go, "Lumière");
    }

    [MenuItem("Kruacent/Ajouter/Texte", priority = 14)]
    private static void AddText()
    {
        GameObject go = new GameObject();
        go.AddComponent<LobbyText>();
        Place(go, "Texte");
    }

    [MenuItem("Kruacent/Ajouter/Image", priority = 15)]
    private static void AddImage()
    {
        GameObject go = new GameObject();
        LobbyImage image = go.AddComponent<LobbyImage>();
        Place(go, "Image");
        LobbyImageEditor.ChooseImage(image);
    }

    [MenuItem("Kruacent/Ajouter/Cible Class-D", priority = 16)]
    private static void AddTarget()
    {
        GameObject go = new GameObject();
        go.AddComponent<LobbyTarget>();
        Place(go, "Cible Class-D");
    }

    [MenuItem("Kruacent/Ajouter/Établi d'armes", priority = 17)]
    private static void AddWorkstation()
    {
        GameObject go = new GameObject();
        go.AddComponent<LobbyWorkstation>();
        Place(go, "Établi d'armes");
    }

    [MenuItem("Kruacent/Ajouter/Interactable", priority = 18)]
    private static void AddInteractable()
    {
        GameObject go = new GameObject();
        go.AddComponent<LobbyInteractable>();
        Place(go, "Interactable");
    }

    [MenuItem("Kruacent/Musique sur la sélection", priority = 30)]
    private static void AddMusic()
    {
        foreach (GameObject go in Selection.gameObjects)
        {
            if (go.GetComponent<LobbySpeaker>() == null)
            {
                Undo.AddComponent<LobbySpeaker>(go);
            }
        }
    }

    private static void Place(GameObject go, string name)
    {
        go.name = name;
        go.transform.SetParent(FindParent(), false);

        SceneView view = SceneView.lastActiveSceneView;
        if (view != null)
        {
            go.transform.position = view.pivot;
        }

        Undo.RegisterCreatedObjectUndo(go, "Ajouter " + name);
        Selection.activeGameObject = go;
    }

    private static Transform FindParent()
    {
        Transform selected = Selection.activeTransform;
        if (selected == null)
        {
            LobbyRoot root = Object.FindFirstObjectByType<LobbyRoot>();
            if (root == null) return null;
            return root.transform;
        }

        bool isObject = selected.GetComponent<MeshRenderer>() != null || selected.GetComponent<Light>() != null;
        if (isObject && selected.parent != null) return selected.parent;

        return selected;
    }
}
