using DG.Tweening;
using Project.Common.UI;
using Project.Common.UI.Popups;
using Project.Core.Audio;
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
        public const string EditorStartSceneKey = "Project.EditorStartScene";
        private const int TweenerCapacity = 400;
        private const int SequenceCapacity = 150;

        [SerializeField] private AudioService _audio;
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

            AppServices.Register(_audio);
            AppServices.Register(new SettingsService(_audio));
            AppServices.Register(new PoolService(_poolRoot));
            AppServices.Register(new PopupService(_popupRoot));
            AppServices.Register(new SceneLoader());
            AppServices.Register(new ProgressService());
            AppServices.Register(new SceneTransitionService(
                AppServices.Get<SceneLoader>(), _loadingPage, AppServices.Get<PopupService>(),
                AppServices.Get<PoolService>(), _audio));
        }

        private async void Start()
        {
            // First launch goes straight into gameplay as onboarding.
            var startScene = AppServices.Get<ProgressService>().OnboardingDone ? SceneNames.Menu : SceneNames.Gameplay;
#if UNITY_EDITOR
            var requested = UnityEditor.SessionState.GetString(EditorStartSceneKey, string.Empty);
            UnityEditor.SessionState.EraseString(EditorStartSceneKey);
            if (SceneNames.IsContent(requested)) startScene = requested;
#endif
            var flow = AppServices.Get<SceneTransitionService>();
            if (startScene == SceneNames.Gameplay) await flow.GoToGameplayAsync();
            else await flow.GoToMenuAsync();
        }

        private void OnDestroy() => AppServices.Clear();
    }
}
