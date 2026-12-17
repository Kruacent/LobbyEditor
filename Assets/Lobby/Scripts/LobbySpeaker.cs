using UnityEngine;

[DisallowMultipleComponent]
public class LobbySpeaker : MonoBehaviour
{
    public Vector3 GetCenter()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return transform.position;

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer part in renderers)
        {
            bounds.Encapsulate(part.bounds);
        }

        return bounds.center;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.7f, 0.2f);
        Gizmos.DrawSphere(GetCenter(), 0.15f);
    }
}
