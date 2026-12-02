using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.AI;
using Project.Game.Controllers.AI.States;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Pickup;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Project.Tests
{
    // Runs on the real Gameplay scene before the first input: no enemies spawn and bubbles stop,
    // so each test places only the units and bubbles it needs.
    public sealed class UnitAIBehaviourTests
    {
        private const string EnemyPrefabPath = "Assets/Prefabs/Characters/Enemy.prefab";
        private const string BubblePrefabPath = "Assets/Prefabs/Items/WeaponPickupItem.prefab";
        private const string EnemyAIConfigPath = "Assets/Configs/Characters/EnemyAI.asset";

        private readonly List<UnitAIController> _spawned = new();
        private MapController _map;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return GameplayTestScene.Enter();
            _map = Object.FindFirstObjectByType<MapController>();
            var units = new List<UnitController>();
            foreach (var unit in UnitController.Active) units.Add(unit);
            foreach (var unit in units) unit.gameObject.SetActive(false);
            RemoveAllBubbles();
            Random.InitState(1);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var ai in _spawned)
            {
                ai.Unit.Swords.Clear();
                Object.Destroy(ai.gameObject);
            }
            _spawned.Clear();
            RemoveAllBubbles();
            yield return null;
        }

        [UnityTest]
        public IEnumerator UnarmedEnemyFarFromBubbles_WidensSearchAndCollects()
        {
            var notice = AssetDatabase.LoadAssetAtPath<UnitAIConfig>(EnemyAIConfigPath).Decisions.BubbleNoticeDistance;
            var corner = new Vector2(_map.Bounds.xMax - 3f, _map.Bounds.yMin + 3f);
            var enemy = SpawnEnemy(corner, swords: 0);
            var bubble = SpawnBubble(corner + new Vector2(-14f, 19.5f));

            yield return WaitFor(() => enemy.Brain.State != null, 1f);
            Assert.AreEqual(UnitAIStateType.Wander, enemy.Brain.State, "Bubble starts beyond the notice distance.");

            yield return WaitFor(() => enemy.Brain.State == UnitAIStateType.CollectSword, 15f);
            Assert.AreEqual(UnitAIStateType.CollectSword, enemy.Brain.State);
            Assert.Greater(Vector2.Distance(enemy.transform.position, bubble.transform.position), notice,
                "Went for the bubble only after the search widened past the notice distance.");

            yield return WaitFor(() => enemy.Unit.Swords.SwordCount > 0, 15f);
            Assert.Greater(enemy.Unit.Swords.SwordCount, 0);
        }

        [UnityTest]
        public IEnumerator OutgunnedEnemyWithFarThreat_LeavesTheFence()
        {
            var bottom = new Vector2(_map.Bounds.center.x, _map.Bounds.yMin + 3f);
            SpawnDummy(new Vector2(_map.Bounds.center.x, _map.Bounds.yMax - 4f), swords: 20);
            var enemy = SpawnEnemy(bottom, swords: 6);

            yield return WaitFor(() => enemy.transform.position.y > bottom.y + 3f, 10f);
            Assert.Greater(enemy.transform.position.y, bottom.y + 3f);
        }

        [UnityTest]
        public IEnumerator OutgunnedEnemy_FleesFromCloseStrongerOpponent()
        {
            var centre = _map.Bounds.center;
            var threat = SpawnDummy(centre + Vector2.right * 5f, swords: 10);
            var enemy = SpawnEnemy(centre, swords: 1);

            yield return WaitFor(() => enemy.Brain.State == UnitAIStateType.Flee, 1f);
            Assert.AreEqual(UnitAIStateType.Flee, enemy.Brain.State);

            yield return new WaitForSeconds(2f);
            Assert.Greater(Vector2.Distance(enemy.transform.position, threat.transform.position), 7f);
        }

        [UnityTest]
        public IEnumerator FleeingEnemyNearTheFence_ReachesSafeDistance()
        {
            // Spot where an enemy was seen shaking in place: a step from the fence, threat below.
            var stopDistance = AssetDatabase.LoadAssetAtPath<UnitAIConfig>(EnemyAIConfigPath).Decisions.FleeStopDistance;
            var start = new Vector2(_map.Bounds.xMin + 4.4f, _map.Bounds.yMax - 2.6f);
            var threat = SpawnDummy(start + new Vector2(1.6f, -7.6f), swords: 30);
            var enemy = SpawnEnemy(start, swords: 14);

            yield return WaitFor(() => enemy.Brain.State == UnitAIStateType.Flee, 1f);
            Assert.AreEqual(UnitAIStateType.Flee, enemy.Brain.State);

            yield return WaitFor(() => Vector2.Distance(enemy.transform.position, threat.transform.position) > stopDistance, 4f);
            Assert.Greater(Vector2.Distance(enemy.transform.position, threat.transform.position), stopDistance);
        }

        [UnityTest]
        public IEnumerator ArmedEnemy_AttacksCloseWeakerOpponent()
        {
            var centre = _map.Bounds.center;
            var target = SpawnDummy(centre + Vector2.right * 6f, swords: 0);
            var enemy = SpawnEnemy(centre, swords: 3);

            yield return WaitFor(() => enemy.Brain.State == UnitAIStateType.Attack, 1f);
            Assert.AreEqual(UnitAIStateType.Attack, enemy.Brain.State);

            yield return new WaitForSeconds(1f);
            Assert.Less(Vector2.Distance(enemy.transform.position, target.transform.position), 5f);
        }

        private UnitAIController SpawnEnemy(Vector2 position, int swords)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<UnitAIController>(EnemyPrefabPath);
            var enemy = Object.Instantiate(prefab, position, Quaternion.identity);
            enemy.Init(_map, null);
            enemy.Unit.Swords.AddSwords(swords);
            _spawned.Add(enemy);
            return enemy;
        }

        private UnitAIController SpawnDummy(Vector2 position, int swords)
        {
            var dummy = SpawnEnemy(position, swords);
            dummy.SetThinking(false);
            return dummy;
        }

        private static WeaponPickupItemController SpawnBubble(Vector2 position)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<WeaponPickupItemController>(BubblePrefabPath);
            return AppServices.Get<PoolService>().Spawn(prefab, position);
        }

        private static void RemoveAllBubbles()
        {
            var bubbles = new List<WeaponPickupItemController>();
            foreach (var bubble in WeaponPickupItemController.Active) bubbles.Add(bubble);
            var pool = AppServices.Get<PoolService>();
            foreach (var bubble in bubbles) pool.Despawn(bubble);
        }

        private static IEnumerator WaitFor(Func<bool> condition, float timeout)
        {
            var end = Time.time + timeout;
            while (!condition() && Time.time < end) yield return null;
        }
    }
}
