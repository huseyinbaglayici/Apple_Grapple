using Project.Common.UI;
using Project.Common.UI.Popups;
using Project.Core.Audio;
using Project.Core.Debugging;
using Project.Core.Pooling;
using Project.Core.SceneLoading;
using Project.Game.Helpers;
using UnityEngine;

namespace Project.Game.Services
{
    public sealed class SceneTransitionService
    {
        private readonly SceneLoader _scenes;
        private readonly LoadingPage _loadingPage;
        private readonly PopupService _popups;
        private readonly PoolService _pools;
        private readonly AudioService _audio;
        private bool _isSwitching;

        public SceneTransitionService(SceneLoader scenes, LoadingPage loadingPage, PopupService popups, PoolService pools,
            AudioService audio)
        {
            _scenes = scenes;
            _loadingPage = loadingPage;
            _popups = popups;
            _pools = pools;
            _audio = audio;

            DebugPanel.AddAction("Go to Menu", async () => await GoToMenuAsync());
        }

        public Awaitable GoToMenuAsync() => SwitchAsync(SceneNames.Menu, AudioIds.MenuMusic);

        public Awaitable GoToGameplayAsync() => SwitchAsync(SceneNames.Gameplay, AudioIds.GameplayMusic);

        private async Awaitable SwitchAsync(string sceneName, string musicId)
        {
            if (_isSwitching || _scenes.CurrentScene == sceneName) return;

            _isSwitching = true;
            try
            {
                await _loadingPage.ShowAsync();
                // Before the unload, or pooled objects parented in the old scene die with it.
                _pools.DespawnAll();
                await _scenes.SwitchToAsync(sceneName);
                // Closing the pause popup is also what restores the time scale.
                _popups.CloseCurrent();
                _audio.PlayMusic(musicId);
                await _loadingPage.HideAsync();
            }
            finally
            {
                _isSwitching = false;
            }
        }
    }
}
