using NUnit.Framework;
using Project.Core.Extensions;
using UnityEngine;

namespace Project.Tests
{
    public sealed class ExtensionsTests
    {
        private static readonly Rect Area = new(-10f, -5f, 20f, 10f);

        private Random.State _random;

        [SetUp]
        public void SetUp()
        {
            _random = Random.state;
            Random.InitState(1);
        }

        [TearDown]
        public void TearDown() => Random.state = _random;

        [Test]
        public void InsetShrinksEverySide() =>
            Assert.AreEqual(Rect.MinMaxRect(-8f, -3f, 8f, 3f), Area.Inset(2f));

        [Test]
        public void ClampKeepsInsidePointsAndMovesOutsideOnesToTheEdge()
        {
            Assert.AreEqual(new Vector2(1f, 2f), Area.Clamp(new Vector2(1f, 2f)));
            Assert.AreEqual(new Vector2(10f, -5f), Area.Clamp(new Vector2(30f, -9f)));
        }

        [Test]
        public void RandomPointIsInside()
        {
            for (var i = 0; i < 200; i++) Assert.IsTrue(Area.Contains(Area.RandomPoint()));
        }

        [Test]
        public void RotateTurnsCounterClockwise()
        {
            var turned = Vector2.right.Rotate(90f);
            Assert.AreEqual(0f, turned.x, 1e-5f);
            Assert.AreEqual(1f, turned.y, 1e-5f);
        }

        [Test]
        public void IntRangeIncludesBothEnds()
        {
            var range = new Vector2Int(3, 5);
            bool sawMin = false, sawMax = false;
            for (var i = 0; i < 200; i++)
            {
                var value = range.RandomInRange();
                Assert.That(value, Is.InRange(3, 5));
                sawMin |= value == 3;
                sawMax |= value == 5;
            }

            Assert.IsTrue(sawMin && sawMax);
        }
    }
}
