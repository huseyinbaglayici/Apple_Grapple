using UnityEngine;

namespace Project.Core.Extensions
{
    public static class Vector2Extensions
    {
        public static Vector2 Rotate(this Vector2 vector, float degrees) => Quaternion.Euler(0f, 0f, degrees) * vector;

        public static float RandomInRange(this Vector2 range) => Random.Range(range.x, range.y);

        public static int RandomInRange(this Vector2Int range) => Random.Range(range.x, range.y + 1);
    }
}