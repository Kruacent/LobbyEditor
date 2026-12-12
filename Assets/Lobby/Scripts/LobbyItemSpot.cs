using UnityEngine;

[DisallowMultipleComponent]
public class LobbyItemSpot : MonoBehaviour
{
    [Tooltip("Checked : it's for Custom Item. Otherwise vanilla item ")]
    public bool custom;

    [Tooltip("Name of the item")]
    public string item = "GunE11SR";

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = custom ? new Color(0.8f, 0.3f, 1f, 0.9f) : new Color(1f, 0.85f, 0.2f, 0.9f);
        Gizmos.DrawCube(Vector3.zero, new Vector3(0.35f, 0.12f, 0.2f));
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.45f, 0.2f, 0.3f));
    }
}
