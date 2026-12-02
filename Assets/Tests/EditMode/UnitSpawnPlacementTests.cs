using NUnit.Framework;
using Project.Core.Extensions;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;

namespace Project.Tests
{
    public sealed class UnitSpawnPlacementTests
    {
        private static readonly Rect Map = new(-20f, -25f, 40f, 50f);

        private readonly LevelDataConfig.EnemyPlacement _settings = new();
        private UnitSpawnPlacement _placement;
        private Random.State _random;

        [SetUp]
        public void SetUp()
        {
            _random = Random.state;
            Random.InitState(7);
            _placement = new UnitSpawnPlacement(_settings, Map);
        }

        [TearDown]
        public void TearDown() => Random.state = _random;

        private Rect Area => Map.Inset(_settings.FenceMargin);

        [Test]
        public void EnemyAppearsAheadOfThePlayerAtTheSetDistance()
        {
            for (var i = 0; i < 50; i++)
            {
                var spot = _placement.FindEnemySpot(Vector2.zero, Vector2.up, new Vector2[0]);
                Assert.IsTrue(Area.Contains(spot));
                Assert.That(spot.magnitude, Is.InRange(_settings.Distance.x, _settings.Distance.y));
                Assert.That(Vector2.Angle(Vector2.up, spot), Is.LessThanOrEqualTo(_settings.Angle + 0.01f));
            }
        }

        [Test]
        public void EnemyAppearsBehindWhenTheFenceLeavesNoRoomAhead()
        {
            var player = new Vector2(0f, Map.yMax - 4f);
            var spot = _placement.FindEnemySpot(player, Vector2.up, new Vector2[0]);
            Assert.Less(spot.y, player.y);
            Assert.IsTrue(Area.Contains(spot));
        }

        [Test]
        public void EnemyKeepsAwayFromTheEnemiesAlreadyIn()
        {
            var others = new[] { new Vector2(0f, 13f) };
            for (var i = 0; i < 50; i++)
            {
                var spot = _placement.FindEnemySpot(Vector2.zero, Vector2.up, others);
                Assert.GreaterOrEqual(Vector2.Distance(spot, others[0]), _settings.MinSpacing);
            }
        }

        [Test]
        public void PlayerAppearsInsideAndAwayFromFixedEnemySpawns()
        {
            var fixedEnemies = new[] { new Vector2(-10f, 10f), new Vector2(10f, -10f) };
            for (var i = 0; i < 50; i++)
            {
                var spot = _placement.FindPlayerSpot(fixedEnemies);
                Assert.IsTrue(Area.Contains(spot));
                foreach (var enemy in fixedEnemies)
                    Assert.GreaterOrEqual(Vector2.Distance(spot, enemy), _settings.MinSpacing);
            }
        }
    }
}
