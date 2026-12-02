using System.Collections;
using NUnit.Framework;
using Project.Core.Events;
using Project.Game.Controllers;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project.Tests
{
    public sealed class CameraShakeTests
    {
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return GameplayTestScene.Enter();
        }

        [UnityTest]
        public IEnumerator OnlyClashesOfTheFollowedUnit_ShakeTheCamera()
        {
            var camera = Object.FindFirstObjectByType<CameraController>().transform;
            var player = Object.FindFirstObjectByType<UnitFactoryController>().Player.transform;
            var first = new GameObject("Other A").transform;
            var second = new GameObject("Other B").transform;
            try
            {
                EventBus<SwordsClashed>.Raise(new SwordsClashed(first, second));
                yield return null;
                yield return null;
                Assert.AreEqual(0f, Vector2.Distance(camera.position, player.position), 0.0001f, "Shook for someone else's clash.");

                EventBus<SwordsClashed>.Raise(new SwordsClashed(player, first));
                yield return null;
                yield return null;
                Assert.Greater(Vector2.Distance(camera.position, player.position), 0.0001f, "Didn't shake for the player's clash.");
            }
            finally
            {
                Object.Destroy(first.gameObject);
                Object.Destroy(second.gameObject);
            }
        }
    }
}
