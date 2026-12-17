using UnityEngine;

[DisallowMultipleComponent]
public class LobbyInteractable : MonoBehaviour
{
    public string action = "PauseSong";

    [Min(0.1f)]
    [Tooltip("Seconds the player must hold the key")]
    public float duration = 0.5f;

    public Vector3 center = Vector3.zero;
    public Vector3 size = new Vector3(1.1f, 1.1f, 1.1f);

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.12f);
        Gizmos.DrawCube(center, size);

        Gizmos.color = new Color(0.2f, 1f, 0.4f);
        Gizmos.DrawWireCube(center, size);
    }
}
