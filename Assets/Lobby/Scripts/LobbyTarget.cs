using UnityEngine;

[DisallowMultipleComponent]
public class LobbyTarget : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(0.25f, 0.25f, 0.25f);
        Gizmos.DrawCube(new Vector3(0.05f, 0.12f, 0f), new Vector3(0.4f, 0.24f, 0.6f));

        Gizmos.color = new Color(0.93f, 0.92f, 0.88f);
        Gizmos.DrawCube(new Vector3(0f, 1.1f, 0f), new Vector3(0.03f, 1.7f, 0.8f));

        Gizmos.color = new Color(0.95f, 0.55f, 0.15f);
        Gizmos.DrawSphere(new Vector3(-0.03f, 1.72f, 0f), 0.12f);
        Gizmos.DrawCube(new Vector3(-0.03f, 1.28f, 0f), new Vector3(0.02f, 0.6f, 0.46f));
        Gizmos.DrawCube(new Vector3(-0.03f, 0.72f, 0f), new Vector3(0.02f, 0.52f, 0.36f));

        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(0f, 1.1f, 0f), new Vector3(-0.8f, 1.1f, 0f));
    }
}
