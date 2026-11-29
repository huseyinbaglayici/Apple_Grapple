using Project.Core.Extensions;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Map
{
    public sealed class MapController : MonoBehaviour
    {
        public const float CellSize = 0.96f;

        [Tooltip("Scratchable cells past the fence; keep above sword reach (~3.3 units).")]
        [SerializeField, Min(0)] private int _scratchMarginInCells = 4;

        [SerializeField] private MapTilesController _tiles;
        [SerializeField] private MapFencesController _fences;
        [SerializeField] private MapSandController _sand;

        public Rect Bounds { get; private set; }

        public void Build(LevelDataConfig.MapSettings settings)
        {
            var size = new Vector2(settings.WidthInCells, settings.HeightInCells) * CellSize;
            Bounds = new Rect((Vector2)transform.position - size * 0.5f, size);
            _tiles.transform.position = Bounds.min;
            var margin = new Vector3Int(_scratchMarginInCells, _scratchMarginInCells, 0);
            _tiles.Build(new BoundsInt(-margin, new Vector3Int(settings.WidthInCells, settings.HeightInCells, 1) + margin * 2),
                settings.Tiles);
            _fences.Build(Bounds);
            var marginSize = Vector2.one * (_scratchMarginInCells * CellSize);
            _sand.Build(Bounds, new Rect(Bounds.min - marginSize, Bounds.size + marginSize * 2f));
        }

        public bool Contains(Vector2 point, float margin) => Bounds.Inset(margin).Contains(point);

        public Vector2 Clamp(Vector2 point, float margin) => Bounds.Inset(margin).Clamp(point);
    }
}