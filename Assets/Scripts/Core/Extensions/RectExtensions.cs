using UnityEngine;

namespace Project.Core.Extensions
{
    public static class RectExtensions
    {
        public static Rect Inset(this Rect rect, float margin) =>
            Rect.MinMaxRect(rect.xMin + margin, rect.yMin + margin, rect.xMax - margin, rect.yMax - margin);

        public static Vector2 Clamp(this Rect rect, Vector2 point) =>
            new(Mathf.Clamp(point.x, rect.xMin, rect.xMax), Mathf.Clamp(point.y, rect.yMin, rect.yMax));

        public static Vector2 RandomPoint(this Rect rect) =>
            new(Random.Range(rect.xMin, rect.xMax), Random.Range(rect.yMin, rect.yMax));
    }
}
