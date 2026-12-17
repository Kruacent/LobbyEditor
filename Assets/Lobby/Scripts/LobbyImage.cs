using UnityEngine;

[SelectionBase]
[DisallowMultipleComponent]
public class LobbyImage : MonoBehaviour
{
    [Tooltip("PNG or JPG image to rebuild with quads")]
    public Texture2D image;

    [Tooltip("Width of the image in meters")]
    [Min(0.1f)]
    public float width = 2f;

    [Tooltip("Number of quads on the width: higher = sharper image but more quads")]
    [Range(8, 200)]
    public int detail = 60;

    [Tooltip("Number of colors kept: 2 for a black and white logo, 12 or more for a photo")]
    [Range(2, 32)]
    public int colors = 12;
}
