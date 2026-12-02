using System;
using System.Collections;
using System.Collections.Generic;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers;
using Project.Game.Controllers.Pickup;
using Project.Game.Helpers;
using Project.Game.Services;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project.Tests
{
    public static class GameplayTestScene
    {
        private const string StarterScene = "Starter";

        public static IEnumerator Enter()
        {
            if (Object.FindFirstObjectByType<BootSceneController>() == null)
            {
                SceneManager.LoadScene(SceneNames.Starter);
                yield return null;
            }
            yield return SwitchTo(SceneNames.Gameplay, flow => flow.GoToGameplayAsync());
        }

        public static IEnumerator Reload()
        {
            yield return SwitchTo(SceneNames.Menu, flow => flow.GoToMenuAsync());
            yield return SwitchTo(SceneNames.Gameplay, flow => flow.GoToGameplayAsync());
        }

        public static void RemoveAllBubbles()
        {
            var bubbles = new List<WeaponPickupItemController>(WeaponPickupItemController.Active.Count);
            foreach (var bubble in WeaponPickupItemController.Active) bubbles.Add(bubble);
            var pool = AppServices.Get<PoolService>();
            foreach (var bubble in bubbles) pool.Despawn(bubble);
        }

        private static IEnumerator SwitchTo(string scene, Func<SceneTransitionService, Awaitable> go)
        {
            var flow = AppServices.Get<SceneTransitionService>();
            while (flow.CurrentScene != scene)
            {
                var switching = go(flow).GetAwaiter();
                yield return new WaitUntil(() => switching.IsCompleted);
                yield return null;
            }
        }
    }
}
