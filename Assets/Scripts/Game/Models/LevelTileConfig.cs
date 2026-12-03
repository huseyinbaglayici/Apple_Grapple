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
        [SerializeField] private DecorationTile[] _decorationTiles;

        public TileBase GroundTile => _gameplayAreaGroundTile;

        public DecorationTile? PickDecoration()
        {
            if (_decorationTiles.Length == 0 || Random.value >= _decorationTileChance) return null;

            var totalWeight = 0f;
            foreach (var entry in _decorationTiles) totalWeight += entry.Weight;
            var pick = Random.value * totalWeight;
            foreach (var entry in _decorationTiles)
            {
                pick -= entry.Weight;
                if (pick < 0f) return entry;
            }
            return _decorationTiles[^1];
        }

        [Serializable]
        public struct DecorationTile
        {
            public TileBase Tile;
            [Min(0f)] public float Weight;
            [Tooltip("Drawn on the swaying layer, e.g. grass.")]
            public bool Sways;
        }
    }
}
