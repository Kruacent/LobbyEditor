using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer))]
public class LobbyPrimitive : MonoBehaviour
{
    private const string OpaqueMaterialPath = "Assets/Lobby/Materials/LobbyOpaque.mat";
    private const string TransparentMaterialPath = "Assets/Lobby/Materials/LobbyTransparent.mat";

    private const float PreviewGlowLimit = 3f;

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    [ColorUsage(true, true)]
    public Color color = new Color(0.8f, 0.8f, 0.8f, 1f);

    public bool collidable = true;

    [Tooltip("Flat cubes are exported as quads, visible from the room side only. Check this if both sides must be visible")]
    public bool keepCube;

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
        Color emission = peak > 1f ? albedo * Mathf.Min(peak, PreviewGlowLimit) : Color.black;
        emission.a = 1f;

        if (_block == null) _block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(_block);
        _block.SetColor(ColorId, albedo);
        _block.SetColor(EmissionId, emission);
        meshRenderer.SetPropertyBlock(_block);
    }
}
