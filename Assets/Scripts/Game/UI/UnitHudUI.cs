using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.UI
{
    public sealed class UnitHudUI : MonoBehaviour
    {
        [SerializeField] private NameplateUI _nameplate;
        [SerializeField] private Image _healthFill;
        [SerializeField] private Image _damageFill;

        [SerializeField, Min(0f)] private float _damageFillDelay = 0.25f;
        [SerializeField, Min(0f)] private float _damageFillDuration = 0.3f;

        private Tween _damageTween;

        private void OnDisable() => _damageTween?.Kill();

        public void SetIdentity(string nickname, Sprite flag) => _nameplate.Set(nickname, flag);

        public void SetHealth(float normalizedHealth, bool instant = false)
        {
            _healthFill.fillAmount = normalizedHealth;
            _damageTween?.Kill();
            if (instant || normalizedHealth >= _damageFill.fillAmount)
            {
                _damageFill.fillAmount = normalizedHealth;
                return;
            }

            _damageTween = _damageFill.DOFillAmount(normalizedHealth, _damageFillDuration).SetDelay(_damageFillDelay);
        }
    }
}