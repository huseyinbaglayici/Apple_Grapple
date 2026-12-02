using System.Collections;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Core.Extensions;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.Map;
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
            SpawnStartClusters(spawnPoints, SpawnPlacedClusters());
        }

        public void SetSpawning(bool on)
        {
            if (on && _settings.SpawnDuringPlay)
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
            var collector = evt.Killer != null ? evt.Killer.GetComponentInChildren<WeaponPickupCollectorController>() : null;
            for (var i = 0; i < _settings.DeathDropCount; i++)
            {
                var item = SpawnWeapon(_placement.FindDropSpot(evt.Position, _settings.DeathDropRadius));
                if (collector != null) collector.Collect(item);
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

        private List<Vector2> SpawnPlacedClusters()
        {
            var centres = new List<Vector2>();
            foreach (var cluster in _settings.PlacedClusters)
            {
                SpawnWeapon(cluster.Point);
                SpawnCluster(cluster.Point, cluster.Count - 1, allowInView: true);
                centres.Add(cluster.Point);
            }
            return centres;
        }

        private void SpawnStartClusters(IReadOnlyList<Vector2> spawnPoints, List<Vector2> taken)
        {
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

        private WeaponPickupItemController SpawnWeapon(Vector2 position) =>
            AppServices.Get<PoolService>().Spawn(_weaponPickupPrefab, position, transform);
    }
}