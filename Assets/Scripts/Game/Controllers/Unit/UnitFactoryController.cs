using System.Collections;
using System.Collections.Generic;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.AI;
using Project.Game.Controllers.Map;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    public sealed class UnitFactoryController : MonoBehaviour
    {
        private const int SwordsToPrewarm = 50;

        [SerializeField] private UnitController _playerPrefab;
        [SerializeField] private UnitAIController _enemyPrefab;

        private readonly List<UnitAIController> _enemies = new();
        private readonly List<Vector2> _enemyPositions = new();
        private LevelDataConfig _level;
        private MapController _map;
        private UnitSpawnPlacement _placement;
        private Coroutine _spawnRoutine;

        public UnitController Player { get; private set; }
        public UnitProfileConfig PlayerProfile => _level.Player.Profile;
        public bool AllEnemiesSpawned => _enemies.Count >= _level.Enemies.Count;
        public IReadOnlyList<UnitAIController> Enemies => _enemies;

        public void Init(LevelDataConfig level, MapController map)
        {
            _level = level;
            _map = map;
            _placement = new UnitSpawnPlacement(level.Placement, map.Bounds);
            var spawn = level.Player;
            var position = spawn.UseSpawnPoint
                ? spawn.SpawnPoint
                : _placement.FindPlayerSpot(level.FixedEnemySpawnPoints());
            Player = Instantiate(_playerPrefab, position, Quaternion.identity);
            ApplyProfile(Player, _playerPrefab.name, spawn.Profile);
            AppServices.Get<PoolService>().Prewarm(Player.Swords.SwordPrefab.gameObject, SwordsToPrewarm);
            Player.Swords.AddSwords(spawn.StartSwords);
        }

        public void SetSpawning(bool on)
        {
            if (on)
            {
                if (!AllEnemiesSpawned) _spawnRoutine ??= StartCoroutine(SpawnEnemiesRoutine());
                return;
            }

            if (_spawnRoutine != null) StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }

        private IEnumerator SpawnEnemiesRoutine()
        {
            while (!AllEnemiesSpawned)
            {
                var spawn = _level.Enemies[_enemies.Count];
                if (spawn.Delay > 0f) yield return new WaitForSeconds(spawn.Delay);
                var position = spawn.UseSpawnPoint ? spawn.SpawnPoint : NextEnemyPosition();
                var enemy = Instantiate(_enemyPrefab, position, Quaternion.identity);
                ApplyProfile(enemy.Unit, _enemyPrefab.name, spawn.Profile);
                if (spawn.Stats != null) enemy.Unit.SetStats(spawn.Stats);
                enemy.Unit.Swords.AddSwords(spawn.StartSwords);
                enemy.Init(_map, spawn.AI);
                _enemies.Add(enemy);
            }

            _spawnRoutine = null;
        }

        private static void ApplyProfile(UnitController unit, string prefabName, UnitProfileConfig profile)
        {
            unit.name = $"{prefabName} ({profile.Nickname})";
            unit.Identity.Apply(profile);
        }

        private Vector2 NextEnemyPosition()
        {
            _enemyPositions.Clear();
            foreach (var enemy in _enemies)
                if (!enemy.Unit.Health.IsDead) _enemyPositions.Add(enemy.transform.position);
            return _placement.FindEnemySpot(Player.transform.position, Player.FacingDirection, _enemyPositions);
        }
    }
}
