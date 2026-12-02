using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Level Tile Config", fileName = "LevelTileConfig")]
    public sealed class LevelTileConfig : ScriptableObject
    {
        [SerializeField] private TileBase _gameplayAreaGroundTile;
        [Tooltip("Chance per cell.")]
        [SerializeField, Range(0f, 1f)] private float _decorationTileChance = 0.1f;
        [SerializeField] private WeightedTile[] _decorationTiles;

        public TileBase PickGameplayAreaTile()
        {
            if (_decorationTiles.Length == 0 || Random.value >= _decorationTileChance) return _gameplayAreaGroundTile;

            var totalWeight = 0f;
            foreach (var entry in _decorationTiles) totalWeight += entry.Weight;
            var pick = Random.value * totalWeight;
            foreach (var entry in _decorationTiles)
            {
                pick -= entry.Weight;
                if (pick < 0f) return entry.Tile;
            }
            return _decorationTiles[^1].Tile;
        }

        [Serializable]
        private struct WeightedTile
        {
            public TileBase Tile;
            [Min(0f)] public float Weight;
        }
    }
}
