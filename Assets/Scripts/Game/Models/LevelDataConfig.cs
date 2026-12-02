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
            [Tooltip("Off: random spot away from fixed enemy spawns. On: Spawn Point (editable in Scene view).")]
            public bool UseSpawnPoint;
            public Vector2 SpawnPoint;
            [Min(0)] public int StartSwords = 2;
        }

        [Serializable]
        public sealed class EnemySpawn
        {
            public UnitProfileConfig Profile;
            [Min(0)] public int StartSwords = 1;
            [Tooltip("Overrides the prefab's stats, e.g. for a boss.")]
            public UnitStatsConfig Stats;
            [Tooltip("Overrides the prefab's AI.")]
            public UnitAIConfig AI;
            [Tooltip("Seconds after the previous enemy (or game start).")]
            [Min(0f)] public float Delay = 3f;
            [Tooltip("Off: placed ahead of the player. On: Spawn Point (editable in Scene view).")]
            public bool UseSpawnPoint;
            public Vector2 SpawnPoint;
        }

        [Serializable]
        public sealed class EnemyPlacement
        {
            [Tooltip("World units from the player.")]
            public Vector2 Distance = new(12f, 14f);
            [Tooltip("Degrees either side of where the player is facing.")]
            [Range(0f, 180f)] public float Angle = 30f;
            [Tooltip("Min distance to other enemies; keep above 2x sword reach (~3.3).")]
            [Min(0f)] public float MinSpacing = 8f;
            [Tooltip("At least this far inside the fence.")]
            [Min(0f)] public float FenceMargin = 2f;
            [Tooltip("Min distance to sword bubbles; keep above sword reach (~3.3).")]
            [Min(0f)] public float BubbleClearance = 5f;
        }

        [Serializable]
        public sealed class SwordBubbleSettings
        {
            [Tooltip("Min centre distance between bubbles (a bubble is ~1.65 across).")]
            [Min(0f)] public float MinSpacing = 1.4f;
            [Tooltip("Pauses clusters and singles; death drops ignore it.")]
            [Min(1)] public int MaxOnMap = 45;
            [Min(0f)] public float FenceMargin = 1.5f;
            [Tooltip("Never closer to a living unit, so it lands outside the swords (~3.3); death drops ignore it.")]
            [Min(0f)] public float UnitClearance = 4f;
            [Tooltip("Initial radius; later bubbles spread out as needed.")]
            [Min(0f)] public float ClusterRadius = 1.5f;

            [Header("Where a unit dies")]
            [Min(0)] public int DeathDropCount = 3;
            [Min(0f)] public float DeathDropRadius = 0.6f;

            [Header("Placed by hand")]
            [Tooltip("Spawned at the start; the first bubble lands exactly on the point. Add and drag them in Scene view.")]
            public PlacedCluster[] PlacedClusters = Array.Empty<PlacedCluster>();

            [Header("Clusters on the map from the start")]
            [Tooltip("Placed at random; 0 leaves only the placed ones.")]
            [Min(0)] public int StartClusters = 4;
            [Tooltip("Bubbles per start cluster.")]
            public Vector2Int StartClusterSize = new(5, 11);
            [Tooltip("Min distance between start clusters.")]
            [Min(0f)] public float StartClusterGap = 9f;
            [Tooltip("Min distance from unit spawn points (sword reach ~3.3, cluster spread ~4).")]
            [Min(0f)] public float StartClusterSpawnDistance = 8f;

            [Header("During play")]
            [Tooltip("Off: no new clusters or single swords; death drops still fall.")]
            public bool SpawnDuringPlay = true;

            [Header("New clusters, always out of the player's view")]
            [Tooltip("Seconds between two clusters.")]
            public Vector2 ClusterInterval = new(4f, 7f);
            [Tooltip("Bubbles per cluster.")]
            public Vector2Int ClusterSize = new(3, 6);
            [Tooltip("Distance from a unit picked with weight 1/(1+swords); pushed out of view.")]
            public Vector2 DistanceFromUnit = new(5f, 10f);
            [Tooltip("World units past the screen edge.")]
            [Min(0f)] public float OffscreenMargin = 1.5f;

            [Header("Help for a runner")]
            [Tooltip("Chance a cluster lands ahead of a unit fleeing a stronger one.")]
            [Range(0f, 1f)] public float AheadOfRunnerChance = 0.7f;
            [Tooltip("Max distance that counts as a chase.")]
            [Min(0f)] public float ChaseDistance = 9f;
            [Range(0f, 90f)] public float AheadSpread = 30f;

            [Header("Single swords among the units")]
            [Tooltip("Seconds between two single swords.")]
            public Vector2 SingleInterval = new(1.5f, 3f);
            [Tooltip("Radius around the centre of living units.")]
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
