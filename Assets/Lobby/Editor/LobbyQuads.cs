using UnityEngine;

public static class LobbyQuads
{
    public static bool IsFlat(Vector3 size, bool collidable)
    {
        float thickness = Mathf.Min(size.x, Mathf.Min(size.y, size.z));
        float length = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
        float width = size.x + size.y + size.z - thickness - length;

        bool isWall = thickness <= 0.45f && width >= 1f;
        bool isDecoration = !collidable && thickness <= 0.05f && width >= thickness * 1.5f && length >= 0.25f;

        return isWall || isDecoration;
    }

    public static void Flatten(Vector3 roomCenter, ref Vector3 position, ref Quaternion rotation, ref Vector3 size)
    {
        Vector3 toCenter = Quaternion.Inverse(rotation) * (roomCenter - position);
        Vector3 face = Vector3.zero;
        Vector3 angles = Vector3.zero;
        Vector3 quadSize;

        if (size.x <= size.y && size.x <= size.z)
        {
            float side = Mathf.Sign(toCenter.x);
            face.x = side * size.x / 2f;
            angles.y = side * -90f;
            quadSize = new Vector3(size.z, size.y, 1f);
        }
        else if (size.y <= size.z)
        {
            float side = Mathf.Sign(toCenter.y);
            face.y = side * size.y / 2f;
            angles.x = side * 90f;
            quadSize = new Vector3(size.x, size.z, 1f);
        }
        else
        {
            float side = Mathf.Sign(toCenter.z);
            face.z = side * size.z / 2f;
            if (side > 0f) angles.y = 180f;
            quadSize = new Vector3(size.x, size.y, 1f);
        }

        position += rotation * face;
        rotation *= Quaternion.Euler(angles);
        size = quadSize;
    }
}
