using System;
using System.Collections.Generic;
using Project.Core.Extensions;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Project.Game.Controllers.Pickup
{
    public sealed class SwordBubblePlacement
    {
        private const int SpotAttempts = 12;
        private const float SpotGrowthPerAttempt = 0.15f;
        private const int CentreAttempts = 16;
        private const int StartCentreAttempts = 32;
        private const float PushStep = 1f;
        private const float MaxPush = 30f;
        // cos(60deg): runner and chaser must move within 60 degrees of their connecting line.
        private const float ChaseAlignment = 0.5f;
        private const float MinRunSpeed = 1f;

        private readonly List<UnitController> _runners = new();

        private readonly LevelDataConfig.SwordBubbleSettings _settings;
        private readonly Rect _area;
        private readonly Func<Vector2, float, bool> _isInView;

        public SwordBubblePlacement(LevelDataConfig.SwordBubbleSettings settings, Rect mapBounds,
            Func<Vector2, float, bool> isInView)
        {
            _settings = settings;
            _area = mapBounds.Inset(settings.FenceMargin);
            _isInView = isInView;
        }

        public bool IsInView(Vector2 point) => _isInView(point, _settings.OffscreenMargin);

        public bool FindSpot(Vector2 center, float radius, out Vector2 position) =>
            Search(center, radius, avoidUnits: true, out position);

        // A dead unit's swords come out of its body, so drops ignore whoever stands over it.
        public Vector2 FindDropSpot(Vector2 deathPoint, float radius) =>
            Search(deathPoint, radius, avoidUnits: false, out var position) ? position : _area.Clamp(deathPoint);

        private bool Search(Vector2 center, float radius, bool avoidUnits, out Vector2 position)
        {
            var reach = Mathf.Max(radius, _settings.MinSpacing);
            for (var attempt = 0; attempt < SpotAttempts; attempt++)
            {
                position = _area.Clamp(center + Random.insideUnitCircle * reach);
                if (IsFree(position, avoidUnits)) return true;
                reach += _settings.MinSpacing * SpotGrowthPerAttempt;
            }

            position = default;
            return false;
        }

        // A bubble inside a unit's sword ring looks like it spawned in the unit.
        private bool IsFree(Vector2 point, bool avoidUnits)
        {
            if (WeaponPickupItemController.DistanceToNearestFree(point) < _settings.MinSpacing) return false;
            if (!avoidUnits) return true;
            foreach (var unit in UnitController.Active)
                if (Vector2.Distance(point, unit.transform.position) < _settings.UnitClearance) return false;
            return true;
        }

        public bool FindNewClusterCentre(out Vector2 centre)
        {
            FindRunners();
            var aheadOfRunner = _runners.Count > 0 && Random.value < _settings.AheadOfRunnerChance;
            var target = aheadOfRunner ? _runners[Random.Range(0, _runners.Count)] : PickWeighted();
            centre = default;
            return target != null && FindOutOfViewCentre(target, aheadOfRunner, out centre);
        }

        public bool FindSingleSpot(out Vector2 position)
        {
            var sum = Vector2.zero;
            var count = 0;
            foreach (var unit in UnitController.Active)
            {
                sum += (Vector2)unit.transform.position;
                count++;
            }

            position = default;
            return count > 0 && FindSpot(sum / count + Random.insideUnitCircle * _settings.SingleRadius, 0f, out position);
        }

        public bool FindStartCentre(IReadOnlyList<Vector2> spawnPoints, IReadOnlyList<Vector2> taken, out Vector2 centre)
        {
            var area = _area.Inset(_settings.ClusterRadius);
            for (var attempt = 0; attempt < StartCentreAttempts; attempt++)
            {
                centre = area.RandomPoint();
                if (IsNear(centre, spawnPoints, _settings.StartClusterSpawnDistance)) continue;
                if (IsNear(centre, taken, _settings.StartClusterGap)) continue;
                return true;
            }

            centre = default;
            return false;
        }

        private bool FindOutOfViewCentre(UnitController target, bool aheadOfRunner, out Vector2 centre)
        {
            Vector2 origin = target.transform.position;
            var keepOut = _settings.OffscreenMargin + _settings.ClusterRadius;
            for (var attempt = 0; attempt < CentreAttempts; attempt++)
            {
                var direction = aheadOfRunner
                    ? target.Velocity.normalized.Rotate(Random.Range(-_settings.AheadSpread, _settings.AheadSpread))
                    : Random.insideUnitCircle.normalized;
                var distance = _settings.DistanceFromUnit.RandomInRange();
                centre = origin + direction * distance;
                while (_isInView(centre, keepOut) && distance < MaxPush)
                {
                    distance += PushStep;
                    centre = origin + direction * distance;
                }

                if (!_isInView(centre, keepOut) && _area.Contains(centre)) return true;
            }

            centre = default;
            return false;
        }

        private static UnitController PickWeighted()
        {
            var total = 0f;
            foreach (var unit in UnitController.Active) total += 1f / (1 + unit.Swords.SwordCount);
            var pick = Random.value * total;
            foreach (var unit in UnitController.Active)
            {
                pick -= 1f / (1 + unit.Swords.SwordCount);
                if (pick <= 0f) return unit;
            }

            return null;
        }

        private void FindRunners()
        {
            _runners.Clear();
            foreach (var runner in UnitController.Active)
            {
                var runVelocity = runner.Velocity;
                if (runVelocity.magnitude < MinRunSpeed) continue;
                foreach (var chaser in UnitController.Active)
                {
                    if (chaser == runner) continue;
                    if (!UnitStrengthRules.IsOutgunned(runner.Swords.SwordCount, chaser.Swords.SwordCount)) continue;
                    var line = (Vector2)(runner.transform.position - chaser.transform.position);
                    if (line.magnitude > _settings.ChaseDistance) continue;
                    var direction = line.normalized;
                    if (Vector2.Dot(runVelocity.normalized, direction) < ChaseAlignment) continue;
                    if (Vector2.Dot(chaser.Velocity.normalized, direction) < ChaseAlignment) continue;
                    _runners.Add(runner);
                    break;
                }
            }
        }

        private static bool IsNear(Vector2 point, IReadOnlyList<Vector2> others, float distance)
        {
            foreach (var other in others)
                if (Vector2.Distance(point, other) < distance) return true;
            return false;
        }
    }
}
