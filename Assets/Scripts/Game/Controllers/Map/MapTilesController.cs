using Project.Game.Models;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Project.Game.Controllers.Map
{
    [RequireComponent(typeof(Grid))]
    public sealed class MapTilesController : MonoBehaviour
    {
        private static readonly int TileOriginId = Shader.PropertyToID("_TileOrigin");
        private static readonly int TileSizeId = Shader.PropertyToID("_TileSize");

        [SerializeField] private Tilemap _gameplayAreaTilemap;
        [Tooltip("Drawn with the Game/SwayingTile shader, above the gameplay area.")]
        [SerializeField] private Tilemap _swayingTilemap;

        public void Build(BoundsInt cells, LevelTileConfig config)
        {
            GetComponent<Grid>().cellSize = new Vector3(MapController.CellSize, MapController.CellSize, 0f);
            var groundTiles = new TileBase[cells.size.x * cells.size.y];
            var swayingTiles = new TileBase[groundTiles.Length];
            for (var i = 0; i < groundTiles.Length; i++)
            {
                var decoration = config.PickDecoration();
                if (decoration is { Sways: true }) swayingTiles[i] = decoration.Value.Tile;
                groundTiles[i] = decoration is { Sways: false } ? decoration.Value.Tile : config.GroundTile;
            }

            _gameplayAreaTilemap.SetTilesBlock(cells, groundTiles);
            _swayingTilemap.SetTilesBlock(cells, swayingTiles);
            AlignSwayToCells(cells.min);
        }

        private void AlignSwayToCells(Vector3Int firstCell)
        {
            var block = new MaterialPropertyBlock();
            block.SetVector(TileOriginId, _swayingTilemap.CellToWorld(firstCell));
            block.SetFloat(TileSizeId, MapController.CellSize);
            _swayingTilemap.GetComponent<TilemapRenderer>().SetPropertyBlock(block);
        }
    }
}
