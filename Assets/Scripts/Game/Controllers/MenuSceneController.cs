using DG.Tweening;
using Project.Common.UI.Popups;
using Project.Core.Services;
using Project.Game.Services;
using Project.Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.Controllers
{
    public sealed class MenuSceneController : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private SettingsPopup _settingsPopup;

        [Header("Idle motion")]
        [SerializeField] private float _playPulseScale = 1.06f;
        [SerializeField] private float _playPulseDuration = 0.6f;
        [SerializeField] private Transform _character;
        [SerializeField] private float _characterBobHeight = 20f;
        [SerializeField] private float _characterBobDuration = 0.8f;

        private void Start()
        {
            _playButton.onClick.AddListener(async () => await AppServices.Get<SceneTransitionService>().GoToGameplayAsync());
            _settingsButton.onClick.AddListener(() => AppServices.Get<PopupService>().Show(_settingsPopup));

            _playButton.transform.DOScale(_playPulseScale, _playPulseDuration)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            _character.DOLocalMoveY(_character.localPosition.y + _characterBobHeight, _characterBobDuration)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }
    }
}
