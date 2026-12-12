using UnityEngine;

[DisallowMultipleComponent]
public class LobbySpawn : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.2f, 1f, 0.3f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(0f, 0.9f, 0f), new Vector3(3.6f, 1.8f, 0.6f));
        Gizmos.DrawLine(new Vector3(0f, 1.6f, 0f), new Vector3(0f, 1.6f, 1.2f));
        Gizmos.DrawSphere(new Vector3(0f, 1.6f, 1.2f), 0.08f);
    }
}
