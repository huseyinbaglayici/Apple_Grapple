using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Level Data Config", fileName = "Level_01")]
    public sealed class LevelDataConfig : ScriptableObject
    {
        [SerializeField] private MapSettings _map = new();
        [SerializeField] private PlayerSpawn _player = new();
        [Tooltip("In the order they join.")]
        [SerializeField] private EnemySpawn[] _enemies = Array.Empty<EnemySpawn>();
        [SerializeField] private EnemyPlacement _enemyPlacement = new();
        [SerializeField] private SwordBubbleSettings _swordBubbles = new();

        public MapSettings Map => _map;
        public PlayerSpawn Player => _player;
        public IReadOnlyList<EnemySpawn> Enemies => _enemies;
        public EnemyPlacement Placement => _enemyPlacement;
        public SwordBubbleSettings SwordBubbles => _swordBubbles;

        public List<Vector2> FixedEnemySpawnPoints()
        {
            var points = new List<Vector2>();
            foreach (var enemy in _enemies)
                if (enemy.UseSpawnPoint) points.Add(enemy.SpawnPoint);
            return points;
        }

        [Serializable]
        public sealed class MapSettings
        {
            [Min(1)] public int WidthInCells = 42;
            [Min(1)] public int HeightInCells = 56;
            public LevelTileConfig Tiles;
        }

        [Serializable]
        public sealed class PlayerSpawn
        {
            public UnitProfileConfig Profile;
            [Tooltip("On: Spawn Point. Off: random.")]
            public bool UseSpawnPoint;
            public Vector2 SpawnPoint;
            [Min(0)] public int StartSwords = 2;
        }

        [Serializable]
        public sealed class EnemySpawn
        {
            public UnitProfileConfig Profile;
            [Min(0)] public int StartSwords = 1;
            [Tooltip("Optional stats override.")]
            public UnitStatsConfig Stats;
            [Tooltip("Optional AI override.")]
            public UnitAIConfig AI;
            [Tooltip("Seconds after the previous enemy.")]
            [Min(0f)] public float Delay = 3f;
            [Tooltip("On: Spawn Point. Off: random.")]
            public bool UseSpawnPoint;
            public Vector2 SpawnPoint;
        }

        [Serializable]
        public sealed class EnemyPlacement
        {
            [Tooltip("Min-max distance from the player.")]
            public Vector2 Distance = new(12f, 14f);
            [Tooltip("Degrees around the player's facing.")]
            [Range(0f, 180f)] public float Angle = 30f;
            [Tooltip("Min distance to other enemies.")]
            [Min(0f)] public float MinSpacing = 8f;
            [Tooltip("Min distance inside the fence.")]
            [Min(0f)] public float FenceMargin = 2f;
            [Tooltip("Min distance to bubbles.")]
            [Min(0f)] public float BubbleClearance = 5f;
        }

        [Serializable]
        public sealed class SwordBubbleSettings
        {
            [Tooltip("Min distance between bubbles.")]
            [Min(0f)] public float MinSpacing = 1.4f;
            [Tooltip("Random spawns stop at this count.")]
            [Min(1)] public int MaxOnMap = 45;
            [Tooltip("Min distance inside the fence.")]
            [Min(0f)] public float FenceMargin = 1.5f;
            [Tooltip("Min distance to living units.")]
            [Min(0f)] public float UnitClearance = 4f;
            [Tooltip("Start radius; grows if full.")]
            [Min(0f)] public float ClusterRadius = 1.5f;

            [Header("Where a unit dies")]
            [Min(0)] public int DeathDropCount = 3;
            [Min(0f)] public float DeathDropRadius = 0.6f;

            [Header("Placed by hand")]
            [Tooltip("Drag the points in Scene view.")]
            public PlacedCluster[] PlacedClusters = Array.Empty<PlacedCluster>();

            [Header("Clusters on the map from the start")]
            [Tooltip("Extra random clusters at start.")]
            [Min(0)] public int StartClusters = 4;
            [Tooltip("Min-max bubbles per cluster.")]
            public Vector2Int StartClusterSize = new(5, 11);
            [Tooltip("Min distance between start clusters.")]
            [Min(0f)] public float StartClusterGap = 9f;
            [Tooltip("Min distance from spawn points.")]
            [Min(0f)] public float StartClusterSpawnDistance = 8f;

            [Header("During play")]
            [Tooltip("Off: only death drops.")]
            public bool SpawnDuringPlay = true;

            [Header("New clusters, always out of the player's view")]
            [Tooltip("Min-max seconds between clusters.")]
            public Vector2 ClusterInterval = new(4f, 7f);
            [Tooltip("Min-max bubbles per cluster.")]
            public Vector2Int ClusterSize = new(3, 6);
            [Tooltip("Min-max distance from a unit.")]
            public Vector2 DistanceFromUnit = new(5f, 10f);
            [Tooltip("World units past the screen edge.")]
            [Min(0f)] public float OffscreenMargin = 1.5f;

            [Header("Help for a runner")]
            [Tooltip("Chance to spawn ahead of a runner.")]
            [Range(0f, 1f)] public float AheadOfRunnerChance = 0.7f;
            [Tooltip("Max chase distance.")]
            [Min(0f)] public float ChaseDistance = 9f;
            [Tooltip("Degrees around the runner's path.")]
            [Range(0f, 90f)] public float AheadSpread = 30f;

            [Header("Single swords among the units")]
            [Tooltip("Min-max seconds between singles.")]
            public Vector2 SingleInterval = new(1.5f, 3f);
            [Tooltip("Radius around living units.")]
            [Min(0f)] public float SingleRadius = 5f;
        }

        [Serializable]
        public sealed class PlacedCluster
        {
            public Vector2 Point;
            [Min(1)] public int Count = 1;
        }
    }
}
