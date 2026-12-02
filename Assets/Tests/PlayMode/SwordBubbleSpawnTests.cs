using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Project.Core.Events;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Pickup;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Project.Tests
{
    // Runs on the real Gameplay scene before the first input, with only the player on the map.
    public sealed class SwordBubbleSpawnTests
    {
        private MapController _map;
        private UnitController _player;
        private PickupItemFactoryController _pickups;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return GameplayTestScene.Enter();
            _map = Object.FindFirstObjectByType<MapController>();
            _player = Object.FindFirstObjectByType<UnitFactoryController>().Player;
            _pickups = Object.FindFirstObjectByType<PickupItemFactoryController>();
            RemoveAllBubbles();
            Random.InitState(1);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _pickups.SetSpawning(false);
            RemoveAllBubbles();
            yield return null;
        }

        [Test]
        public void SpawnNextToAUnit_LandsOutsideItsReach()
        {
            var settings = new LevelDataConfig.SwordBubbleSettings();
            var placement = new SwordBubblePlacement(settings, _map.Bounds, (point, margin) => false);
            var centre = (Vector2)_player.transform.position + Vector2.right * 3f;
            var found = 0;
            for (var i = 0; i < 50; i++)
            {
                if (!placement.FindSpot(centre, settings.ClusterRadius, out var spot)) continue;
                found++;
                Assert.GreaterOrEqual(Vector2.Distance(spot, _player.transform.position), settings.UnitClearance);
            }

            Assert.Greater(found, 0);
        }

        [Test]
        public void DeathDrops_ComeOutOfTheBody_EvenWithTheKillerOnTop()
        {
            var settings = new LevelDataConfig.SwordBubbleSettings();
            // The killer is the player, standing right where the other unit died.
            var deathPoint = (Vector2)_player.transform.position + Vector2.right * 0.5f;
            EventBus<UnitDied>.Raise(new UnitDied(deathPoint));

            Assert.AreEqual(settings.DeathDropCount, WeaponPickupItemController.Active.Count);
            foreach (var bubble in WeaponPickupItemController.Active)
                Assert.Less(Vector2.Distance(bubble.transform.position, deathPoint), 2f * settings.MinSpacing);
        }

        [UnityTest]
        public IEnumerator PlacedClusters_LandOnTheirPoints_AndNothingSpawnsWhenOff()
        {
            var area = _map.Bounds;
            var single = new Vector2(area.xMin + 4f, area.yMin + 4f);
            var cluster = new Vector2(area.xMax - 4f, area.yMin + 4f);
            var settings = new LevelDataConfig.SwordBubbleSettings
            {
                StartClusters = 0,
                SpawnDuringPlay = false,
                PlacedClusters = new[]
                {
                    new LevelDataConfig.PlacedCluster { Point = single, Count = 1 },
                    new LevelDataConfig.PlacedCluster { Point = cluster, Count = 4 }
                }
            };

            _pickups.Init(settings, _map, new List<Vector2>(), Object.FindFirstObjectByType<CameraController>());
            Assert.AreEqual(5, WeaponPickupItemController.Active.Count);
            Assert.IsTrue(HasBubbleAt(single));
            Assert.IsTrue(HasBubbleAt(cluster));

            // Singles come every 1.5-3 s and clusters every 4-7 s when spawning is on.
            _pickups.SetSpawning(true);
            yield return new WaitForSeconds(5f);
            Assert.AreEqual(5, WeaponPickupItemController.Active.Count);
        }

        private static bool HasBubbleAt(Vector2 point)
        {
            foreach (var bubble in WeaponPickupItemController.Active)
                if (Vector2.Distance(bubble.transform.position, point) < 0.01f) return true;
            return false;
        }

        private static void RemoveAllBubbles()
        {
            var bubbles = new List<WeaponPickupItemController>();
            foreach (var bubble in WeaponPickupItemController.Active) bubbles.Add(bubble);
            var pool = AppServices.Get<PoolService>();
            foreach (var bubble in bubbles) pool.Despawn(bubble);
        }
    }
}
