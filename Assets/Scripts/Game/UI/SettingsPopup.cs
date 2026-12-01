using Project.Common.UI.Popups;
using Project.Core.Services;
using Project.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.UI
{
    public sealed class SettingsPopup : PopupBase
    {
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private GameObject _musicOffMark;
        [SerializeField] private Toggle _sfxToggle;
        [SerializeField] private GameObject _sfxOffMark;
        [SerializeField] private Button _closeButton;

        protected override void Awake()
        {
            base.Awake();
            var settings = AppServices.Get<SettingsService>();
            _musicToggle.onValueChanged.AddListener(isOn =>
            {
                settings.SetMusicOn(isOn);
                _musicOffMark.SetActive(!isOn);
            });
            _sfxToggle.onValueChanged.AddListener(isOn =>
            {
                settings.SetSfxOn(isOn);
                _sfxOffMark.SetActive(!isOn);
            });
            _closeButton.onClick.AddListener(Close);
        }

        protected override void OnShow()
        {
            var settings = AppServices.Get<SettingsService>();
            _musicToggle.SetIsOnWithoutNotify(settings.MusicOn);
            _musicOffMark.SetActive(!settings.MusicOn);
            _sfxToggle.SetIsOnWithoutNotify(settings.SfxOn);
            _sfxOffMark.SetActive(!settings.SfxOn);
        }
    }
}
