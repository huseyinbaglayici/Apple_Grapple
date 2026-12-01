using Project.Common.UI.Popups;
using Project.Core.Services;
using Project.Game.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.UI
{
    public sealed class PausePopup : PopupBase
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _menuButton;

        protected override void Awake()
        {
            base.Awake();
            _continueButton.onClick.AddListener(Close);
            _menuButton.onClick.AddListener(async () => await AppServices.Get<SceneTransitionService>().GoToMenuAsync());
        }

        protected override void OnShow() => Time.timeScale = 0f;

        private void OnDisable() => Time.timeScale = 1f;
    }
}
