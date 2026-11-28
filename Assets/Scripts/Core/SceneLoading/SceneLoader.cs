using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core.SceneLoading
{
    public sealed class SceneLoader
    {
        public string CurrentScene { get; private set; }

        public async Awaitable SwitchToAsync(string sceneName)
        {
            if (!string.IsNullOrEmpty(CurrentScene))
            {
                await WaitFor(SceneManager.UnloadSceneAsync(CurrentScene));
                CurrentScene = null;
            }

            var load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive)
                ?? throw new InvalidOperationException($"Scene '{sceneName}' is not in Build Profiles scene list.");
            await WaitFor(load);

            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
            CurrentScene = sceneName;
        }

        private static async Awaitable WaitFor(AsyncOperation operation)
        {
            while (!operation.isDone) await Awaitable.NextFrameAsync();
        }
    }
}
