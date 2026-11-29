using Project.Game.Models;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Project.Game.Controllers.Map
{
    [RequireComponent(typeof(Grid))]
    public sealed class MapTilesController : MonoBehaviour
    {
        [SerializeField] private Tilemap _gameplayAreaTilemap;

        public void Build(BoundsInt cells, LevelTileConfig config)
        {
            GetComponent<Grid>().cellSize = new Vector3(MapController.CellSize, MapController.CellSize, 0f);
            var tiles = new TileBase[cells.size.x * cells.size.y];
            for (var i = 0; i < tiles.Length; i++) tiles[i] = config.PickGameplayAreaTile();
            _gameplayAreaTilemap.SetTilesBlock(cells, tiles);
        }
    }
}
