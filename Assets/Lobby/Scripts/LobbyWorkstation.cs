using UnityEngine;

[DisallowMultipleComponent]
public class LobbyWorkstation : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(0.35f, 0.38f, 0.42f);
        Gizmos.DrawCube(new Vector3(0f, 0.45f, 0f), new Vector3(2f, 0.9f, 0.9f));

        Gizmos.color = new Color(0.2f, 0.8f, 1f);
        Gizmos.DrawCube(new Vector3(0f, 1.2f, -0.3f), new Vector3(1.2f, 0.6f, 0.06f));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(new Vector3(0f, 0.9f, 0f), new Vector3(0f, 0.9f, 1.2f));
        Gizmos.DrawSphere(new Vector3(0f, 0.9f, 1.2f), 0.06f);
    }
}
