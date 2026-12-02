using Project.Common.UI;
using Project.Common.UI.Popups;
using Project.Core.Audio;
using Project.Core.Pooling;
using Project.Core.SceneLoading;
using Project.Game.Helpers;
using UnityEngine;

namespace Project.Game.Services
{
    public sealed class SceneTransitionService
    {
        private readonly SceneLoader _scenes;
        private readonly ILoadingScreen _loadingScreen;
        private readonly ILoadingScreen _bootScreen;
        private readonly PopupService _popups;
        private readonly PoolService _pools;
        private readonly AudioService _audio;
        private bool _isSwitching;

        public SceneTransitionService(SceneLoader scenes, ILoadingScreen loadingScreen, ILoadingScreen bootScreen,
            PopupService popups, PoolService pools, AudioService audio)
        {
            _scenes = scenes;
            _loadingScreen = loadingScreen;
            _bootScreen = bootScreen;
            _popups = popups;
            _pools = pools;
            _audio = audio;
        }

        public string CurrentScene => _scenes.CurrentScene;

        public Awaitable BootIntoAsync(string sceneName) => SwitchAsync(sceneName, _bootScreen);

        public Awaitable GoToMenuAsync() => SwitchAsync(SceneNames.Menu, _loadingScreen);

        public Awaitable GoToGameplayAsync() => SwitchAsync(SceneNames.Gameplay, _loadingScreen);

        private async Awaitable SwitchAsync(string sceneName, ILoadingScreen screen)
        {
            if (_isSwitching || _scenes.CurrentScene == sceneName) return;

            _isSwitching = true;
            try
            {
                await screen.ShowAsync();
                _pools.DespawnAll();
                await _scenes.SwitchToAsync(sceneName);
                _popups.CloseCurrent();
                _audio.PlayMusic(sceneName == SceneNames.Menu ? AudioIds.MenuMusic : AudioIds.GameplayMusic);
                await screen.HideAsync();
            }
            finally
            {
                _isSwitching = false;
            }
        }
    }
}
