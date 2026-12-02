using System;
using System.Collections;
using Project.Core.SceneLoading;
using Project.Core.Services;
using Project.Game.Controllers;
using Project.Game.Helpers;
using Project.Game.Services;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project.Tests
{
    // Boots the game the way a player does (Starter first) and moves between scenes through the real transition flow.
    public static class GameplayTestScene
    {
        private const string StarterScene = "Starter";

        public static IEnumerator Enter()
        {
            if (Object.FindFirstObjectByType<BootSceneController>() == null)
            {
                SceneManager.LoadScene(StarterScene);
                yield return null;
            }
            yield return SwitchTo(SceneNames.Gameplay, flow => flow.GoToGameplayAsync());
        }

        public static IEnumerator Reload()
        {
            yield return SwitchTo(SceneNames.Menu, flow => flow.GoToMenuAsync());
            yield return SwitchTo(SceneNames.Gameplay, flow => flow.GoToGameplayAsync());
        }

        private static IEnumerator SwitchTo(string scene, Func<SceneTransitionService, Awaitable> go)
        {
            var scenes = AppServices.Get<SceneLoader>();
            var flow = AppServices.Get<SceneTransitionService>();
            // Retries while another transition is still running, which makes the call a no-op.
            while (scenes.CurrentScene != scene)
            {
                var switching = go(flow).GetAwaiter();
                yield return new WaitUntil(() => switching.IsCompleted);
                yield return null;
            }
        }
    }
}
