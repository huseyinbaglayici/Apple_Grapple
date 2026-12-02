using System.Collections.Generic;
using NUnit.Framework;
using Project.Core.Extensions;
using Project.Game.Controllers.Pickup;
using Project.Game.Models;
using UnityEngine;

namespace Project.Tests
{
    public sealed class SwordBubblePlacementTests
    {
        private static readonly Rect Map = new(-20f, -25f, 40f, 50f);

        private readonly LevelDataConfig.SwordBubbleSettings _settings = new();
        private SwordBubblePlacement _placement;
        private Random.State _random;

        [SetUp]
        public void SetUp()
        {
            _random = Random.state;
            Random.InitState(3);
            _placement = new SwordBubblePlacement(_settings, Map, (point, margin) => false);
        }

        [TearDown]
        public void TearDown() => Random.state = _random;

        private Rect Area => Map.Inset(_settings.FenceMargin);

        [Test]
        public void SpotIsNearTheCentreAndInsideTheFence()
        {
            var centre = new Vector2(3f, 4f);
            Assert.IsTrue(_placement.FindSpot(centre, _settings.ClusterRadius, out var spot));
            Assert.IsTrue(Area.Contains(spot));
            Assert.LessOrEqual(Vector2.Distance(spot, centre), Mathf.Max(_settings.ClusterRadius, _settings.MinSpacing));
        }

        [Test]
        public void SpotPastTheFenceIsPulledInside()
        {
            _placement.FindSpot(new Vector2(100f, 100f), _settings.ClusterRadius, out var spot);
            // Pulled onto the edge at worst, which Rect.Contains counts as outside.
            Assert.That(spot.x, Is.InRange(Area.xMin, Area.xMax));
            Assert.That(spot.y, Is.InRange(Area.yMin, Area.yMax));
        }

        [Test]
        public void StartClustersKeepOffSpawnPointsAndApartFromEachOther()
        {
            var spawnPoints = new[] { Vector2.zero, new Vector2(10f, 15f) };
            var taken = new List<Vector2>();
            for (var i = 0; i < _settings.StartClusters; i++)
            {
                if (!_placement.FindStartCentre(spawnPoints, taken, out var centre)) continue;
                foreach (var spawn in spawnPoints)
                    Assert.GreaterOrEqual(Vector2.Distance(centre, spawn), _settings.StartClusterSpawnDistance);
                foreach (var other in taken)
                    Assert.GreaterOrEqual(Vector2.Distance(centre, other), _settings.StartClusterGap);
                taken.Add(centre);
            }

            Assert.IsNotEmpty(taken);
        }
    }
}
