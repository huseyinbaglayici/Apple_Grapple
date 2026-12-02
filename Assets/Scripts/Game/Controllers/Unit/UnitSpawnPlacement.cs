using System.Collections.Generic;
using Project.Core.Extensions;
using Project.Game.Controllers.Pickup;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    public sealed class UnitSpawnPlacement
    {
        private const float PushStep = 0.5f;
        private const float MaxDistance = 20f;
        private const int AttemptsPerSide = 8;
        private const int PlayerSpotAttempts = 8;

        private readonly LevelDataConfig.EnemyPlacement _settings;
        private readonly Rect _area;

        public UnitSpawnPlacement(LevelDataConfig.EnemyPlacement settings, Rect mapBounds)
        {
            _settings = settings;
            _area = mapBounds.Inset(settings.FenceMargin);
        }

        public Vector2 FindPlayerSpot(IReadOnlyList<Vector2> fixedEnemyPoints)
        {
            var spot = _area.RandomPoint();
            for (var attempt = 1; attempt < PlayerSpotAttempts; attempt++)
            {
                if (DistanceToNearest(spot, fixedEnemyPoints) >= _settings.MinSpacing) break;
                spot = _area.RandomPoint();
            }

            return spot;
        }

        public Vector2 FindEnemySpot(Vector2 player, Vector2 facing, IReadOnlyList<Vector2> enemies)
        {
            var best = _area.Clamp(player - facing * _settings.Distance.x);
            var bestScore = -1f;
            if (!TrySide(player, facing, enemies, ref best, ref bestScore))
                TrySide(player, -facing, enemies, ref best, ref bestScore);
            return best;
        }

        private bool TrySide(Vector2 player, Vector2 forward, IReadOnlyList<Vector2> enemies, ref Vector2 best,
            ref float bestScore)
        {
            for (var attempt = 0; attempt < AttemptsPerSide; attempt++)
            {
                var direction = forward.Rotate(Random.Range(-_settings.Angle, _settings.Angle));
                for (var distance = _settings.Distance.RandomInRange(); distance <= MaxDistance; distance += PushStep)
                {
                    var candidate = player + direction * distance;
                    if (!_area.Contains(candidate)) break;
                    var enemyDistance = DistanceToNearest(candidate, enemies);
                    var bubbleDistance = WeaponPickupItemController.DistanceToNearestFree(candidate);
                    // Nearer the player than any enemy is fine too: the newcomer meets the player first.
                    var spaced = Vector2.Distance(candidate, player) <= enemyDistance ||
                                 enemyDistance >= _settings.MinSpacing;
                    var clear = bubbleDistance >= _settings.BubbleClearance;
                    if (spaced && clear)
                    {
                        best = candidate;
                        return true;
                    }

                    var score = Mathf.Min(spaced ? 1f : enemyDistance / _settings.MinSpacing,
                        clear ? 1f : bubbleDistance / _settings.BubbleClearance);
                    if (score > bestScore)
                    {
                        best = candidate;
                        bestScore = score;
                    }
                }
            }

            return false;
        }

        private static float DistanceToNearest(Vector2 point, IReadOnlyList<Vector2> others)
        {
            var nearest = float.MaxValue;
            foreach (var other in others) nearest = Mathf.Min(nearest, Vector2.Distance(point, other));
            return nearest;
        }
    }
}
