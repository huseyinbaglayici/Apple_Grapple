using System.Collections;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Core.Extensions;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Pickup
{
    public sealed class PickupItemFactoryController : MonoBehaviour
    {
        [SerializeField] private WeaponPickupItemController _weaponPickupPrefab;

        private LevelDataConfig.SwordBubbleSettings _settings;
        private SwordBubblePlacement _placement;
        private Coroutine _clusterRoutine;
        private Coroutine _singleRoutine;

        public void Init(LevelDataConfig.SwordBubbleSettings settings, MapController map,
            IReadOnlyList<Vector2> spawnPoints, CameraController camera)
        {
            _settings = settings;
            _placement = new SwordBubblePlacement(settings, map.Bounds, camera.IsInView);
            AppServices.Get<PoolService>().Prewarm(_weaponPickupPrefab.gameObject, settings.MaxOnMap);
            SpawnStartClusters(spawnPoints);
        }

        public void SetSpawning(bool on)
        {
            if (on)
            {
                _clusterRoutine ??= StartCoroutine(ClusterRoutine());
                _singleRoutine ??= StartCoroutine(SingleRoutine());
                return;
            }

            if (_clusterRoutine != null) StopCoroutine(_clusterRoutine);
            if (_singleRoutine != null) StopCoroutine(_singleRoutine);
            _clusterRoutine = _singleRoutine = null;
        }

        private void OnEnable() => EventBus<UnitDied>.Subscribe(OnUnitDied);

        private void OnDisable()
        {
            EventBus<UnitDied>.Unsubscribe(OnUnitDied);
            SetSpawning(false);
        }

        private bool MapIsFull => WeaponPickupItemController.Active.Count >= _settings.MaxOnMap;

        private void OnUnitDied(UnitDied evt)
        {
            for (var i = 0; i < _settings.DeathDropCount; i++)
            {
                _placement.FindSpot(evt.Position, _settings.DeathDropRadius, out var position);
                SpawnWeapon(position);
            }
        }

        private IEnumerator ClusterRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_settings.ClusterInterval.RandomInRange());
                if (!MapIsFull && _placement.FindNewClusterCentre(out var centre))
                    SpawnCluster(centre, _settings.ClusterSize.RandomInRange(), allowInView: false);
            }
        }

        private IEnumerator SingleRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_settings.SingleInterval.RandomInRange());
                if (!MapIsFull && _placement.FindSingleSpot(out var position)) SpawnWeapon(position);
            }
        }

        private void SpawnStartClusters(IReadOnlyList<Vector2> spawnPoints)
        {
            var taken = new List<Vector2>();
            for (var i = 0; i < _settings.StartClusters; i++)
            {
                if (!_placement.FindStartCentre(spawnPoints, taken, out var centre)) continue;
                taken.Add(centre);
                SpawnCluster(centre, _settings.StartClusterSize.RandomInRange(), allowInView: true);
            }
        }

        private void SpawnCluster(Vector2 centre, int count, bool allowInView)
        {
            for (var i = 0; i < count; i++)
                if (_placement.FindSpot(centre, _settings.ClusterRadius, out var position) &&
                    (allowInView || !_placement.IsInView(position)))
                    SpawnWeapon(position);
        }

        private void SpawnWeapon(Vector2 position) =>
            AppServices.Get<PoolService>().Spawn(_weaponPickupPrefab, position, transform);
    }
}