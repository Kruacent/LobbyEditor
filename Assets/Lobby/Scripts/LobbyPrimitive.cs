using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer))]
public class LobbyPrimitive : MonoBehaviour
{
    public const string OpaqueMaterialPath = "Assets/Lobby/Materials/LobbyOpaque.mat";
    public const string TransparentMaterialPath = "Assets/Lobby/Materials/LobbyTransparent.mat";

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    [ColorUsage(true, true)]
    public Color color = new Color(0.8f, 0.8f, 0.8f, 1f);

    public bool collidable = true;

    private MaterialPropertyBlock _block;

    private void OnEnable()
    {
        Apply();
    }

    private void OnValidate()
    {
        Apply();
    }

    public void Apply()
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

#if UNITY_EDITOR
        string path = color.a < 0.99f ? TransparentMaterialPath : OpaqueMaterialPath;
        Material material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null && meshRenderer.sharedMaterial != material)
        {
            meshRenderer.sharedMaterial = material;
        }
#endif

        float peak = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
        Color albedo = peak > 1f ? new Color(color.r / peak, color.g / peak, color.b / peak, color.a) : color;
        Color emission = peak > 1f ? new Color(color.r, color.g, color.b, 1f) : Color.black;

        if (_block == null) _block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(_block);
        _block.SetColor(ColorId, albedo);
        _block.SetColor(EmissionId, emission);
        meshRenderer.SetPropertyBlock(_block);
    }
}
