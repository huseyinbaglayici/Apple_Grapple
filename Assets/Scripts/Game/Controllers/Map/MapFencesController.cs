using UnityEngine;

namespace Project.Game.Controllers.Map
{
    [RequireComponent(typeof(EdgeCollider2D))]
    public sealed class MapFencesController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _postPrefab;
        [SerializeField] private SpriteRenderer _horizontalRailPrefab;
        [SerializeField] private SpriteRenderer _verticalRailPrefab;
        [Tooltip("Height of the rails above the edge line.")]
        [SerializeField] private float _railHeightOffset = 0.266f;
        [Tooltip("Rounded to space posts evenly corner to corner.")]
        [SerializeField, Min(0.5f)] private float _postSpacing = 2.7f;

        public void Build(Rect bounds)
        {
            var railOffset = Vector2.up * _railHeightOffset;
            CreateRail(_horizontalRailPrefab, new Vector2(bounds.center.x, bounds.yMax) + railOffset, bounds.width, true);
            CreateRail(_horizontalRailPrefab, new Vector2(bounds.center.x, bounds.yMin) + railOffset, bounds.width, true);
            CreateRail(_verticalRailPrefab, new Vector2(bounds.xMin, bounds.center.y) + railOffset, bounds.height, false);
            CreateRail(_verticalRailPrefab, new Vector2(bounds.xMax, bounds.center.y) + railOffset, bounds.height, false);

            var bottomLeft = bounds.min;
            var bottomRight = new Vector2(bounds.xMax, bounds.yMin);
            var topLeft = new Vector2(bounds.xMin, bounds.yMax);
            var topRight = bounds.max;
            CreatePosts(topLeft, topRight, includeEnds: true);
            CreatePosts(bottomLeft, bottomRight, includeEnds: true);
            CreatePosts(bottomLeft, topLeft, includeEnds: false);
            CreatePosts(bottomRight, topRight, includeEnds: false);

            var origin = (Vector2)transform.position;
            GetComponent<EdgeCollider2D>().points = new[]
            {
                bottomLeft - origin, topLeft - origin, topRight - origin, bottomRight - origin, bottomLeft - origin
            };
        }

        private void CreateRail(SpriteRenderer prefab, Vector2 center, float length, bool horizontal)
        {
            var rail = Instantiate(prefab, center, Quaternion.identity, transform);
            // Size is in local space, so divide out the prefab scale.
            var size = rail.size;
            var scale = rail.transform.lossyScale;
            if (horizontal) size.x = length / scale.x;
            else size.y = length / scale.y;
            rail.size = size;
        }

        private void CreatePosts(Vector2 from, Vector2 to, bool includeEnds)
        {
            var count = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(from, to) / _postSpacing));
            var first = includeEnds ? 0 : 1;
            var last = includeEnds ? count : count - 1;
            for (var i = first; i <= last; i++)
                Instantiate(_postPrefab, Vector2.Lerp(from, to, (float)i / count), Quaternion.identity, transform);
        }
    }
}
