using UnityEngine;

[DisallowMultipleComponent]
public class LobbyRoot : MonoBehaviour
{
    public string outputPath = "../My-Kruacent-Exiled/KruacentExiled/Misc/Features/LobbyRoom/LobbyRoomModel.cs";

    [Tooltip("Center of the lobby")]
    public Vector3 roomCenter = new Vector3(2f, 2.5f, 0f);

    public Vector3 roomHalfExtents = new Vector3(17.5f, 4.5f, 9.5f);

    [Tooltip("In-game light intensity = Unity light intensity x this value")]
    public float lightMultiplier = 100f;

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.3f, 0.9f, 1f, 0.6f);
        Gizmos.DrawWireCube(roomCenter, roomHalfExtents * 2f);
    }
}
