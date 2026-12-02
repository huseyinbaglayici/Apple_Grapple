using DG.Tweening;
using Project.Common.UI;
using Project.Common.UI.Popups;
using Project.Core.Audio;
using Project.Core.Debugging;
using Project.Core.Pooling;
using Project.Core.SceneLoading;
using Project.Core.Services;
using Project.Core.Settings;
using Project.Game.Helpers;
using Project.Game.Services;
using UnityEngine;

namespace Project.Game.Controllers
{
    [DefaultExecutionOrder(-1000)]
    public sealed class BootSceneController : MonoBehaviour
    {
        private const string GoToMenuDebugAction = "Go to Menu";
        private const int TweenerCapacity = 400;
        private const int SequenceCapacity = 150;

        [SerializeField] private AudioService _audio;
        [SerializeField] private BootLoadingPage _bootPage;
        [SerializeField] private LoadingPage _loadingPage;
        [SerializeField] private Transform _popupRoot;
        [SerializeField] private Transform _poolRoot;
        [SerializeField] private AudioLibrary _audioLibrary;
        [SerializeField] private int _targetFrameRate = 60;

        private void Awake()
        {
            Application.targetFrameRate = _targetFrameRate;
            DOTween.SetTweensCapacity(TweenerCapacity, SequenceCapacity);
            _audio.Init(_audioLibrary);

            var pools = new PoolService(_poolRoot);
            var popups = new PopupService(_popupRoot);
            var flow = new SceneTransitionService(new SceneLoader(), _loadingPage, _bootPage, popups, pools, _audio);
            AppServices.Register(_audio);
            AppServices.Register(new SettingsService(_audio));
            AppServices.Register(pools);
            AppServices.Register(popups);
            AppServices.Register(new ProgressService());
            AppServices.Register(flow);
            DebugPanel.AddAction(GoToMenuDebugAction, async () => await flow.GoToMenuAsync());
        }

        private async void Start()
        {
            var firstScene = AppServices.Get<ProgressService>().OnboardingDone ? SceneNames.Menu : SceneNames.Gameplay;
            await AppServices.Get<SceneTransitionService>().BootIntoAsync(firstScene);
        }

        private void OnDestroy()
        {
            DebugPanel.RemoveAction(GoToMenuDebugAction);
            AppServices.Clear();
        }
    }
}
