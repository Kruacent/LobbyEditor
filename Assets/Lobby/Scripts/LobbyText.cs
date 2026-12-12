using System.Text.RegularExpressions;
using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(TextMesh))]
public class LobbyText : MonoBehaviour
{
    private static readonly Regex SizeTags = new Regex("</?size[^>]*>");

    [TextArea(2, 6)]
    public string text = "Texte";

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
        TextMesh mesh = GetComponent<TextMesh>();
        if (mesh == null) return;

        if (mesh.font == null)
        {
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (mesh.font != null && meshRenderer != null && meshRenderer.sharedMaterial != mesh.font.material)
        {
            meshRenderer.sharedMaterial = mesh.font.material;
        }

        mesh.richText = true;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.fontSize = 100;
        mesh.characterSize = 0.02f;
        mesh.text = SizeTags.Replace(text ?? string.Empty, string.Empty);
    }
}
