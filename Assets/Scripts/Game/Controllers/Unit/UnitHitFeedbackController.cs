using DG.Tweening;
using Project.Core.Audio;
using Project.Core.Services;
using Project.Game.Helpers;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    public sealed class UnitHitFeedbackController : MonoBehaviour
    {
        private static readonly int FlashId = Shader.PropertyToID("_Flash");
        private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

        [Tooltip("Body parts drawn with the Game/UnitSprite shader.")]
        [SerializeField] private SpriteRenderer[] _flashRenderers;
        [SerializeField, Min(0f)] private float _flashDuration = 0.13f;

        [Header("Death")]
        [Tooltip("Not Content: Content is flipped for facing.")]
        [SerializeField] private Transform _visual;
        [Tooltip("Body parts and shadow drawn with the Game/UnitSprite shader.")]
        [SerializeField] private SpriteRenderer[] _dissolveRenderers;
        [SerializeField, Min(0f)] private float _deathSlideDistance = 3.3f;
        [SerializeField, Min(0f)] private float _deathSlideDuration = 0.34f;
        [SerializeField, Min(0f)] private float _deathDissolveDuration = 0.5f;
        [SerializeField] private float _deathTilt = 45f;

        private MaterialPropertyBlock _block;
        private Tween _flashTween;

        private void Awake() => _block = new MaterialPropertyBlock();

        public void PlayHit()
        {
            AppServices.Get<AudioService>().PlaySfx(AudioIds.UnitHit);
            _flashTween?.Kill();
            _flashTween = DOVirtual.Float(1f, 0f, _flashDuration, flash => SetProperty(_flashRenderers, FlashId, flash))
                .SetEase(Ease.InQuad)
                .SetLink(gameObject);
        }

        public void PlayDeath(Vector2 direction)
        {
            var tilt = Random.value < 0.5f ? -_deathTilt : _deathTilt;
            var target = transform.position + (Vector3)(direction.normalized * _deathSlideDistance);
            DOTween.Sequence()
                .Insert(0f, transform.DOMove(target, _deathSlideDuration).SetEase(Ease.OutCubic))
                .Insert(0f, _visual.DOLocalRotate(new Vector3(0f, 0f, tilt), _deathDissolveDuration, RotateMode.LocalAxisAdd))
                .Insert(0f, DOVirtual.Float(0f, 1f, _deathDissolveDuration, dissolve => SetProperty(_dissolveRenderers, DissolveId, dissolve)))
                .SetLink(gameObject)
                .OnComplete(() => gameObject.SetActive(false));
        }

        private void SetProperty(SpriteRenderer[] renderers, int propertyId, float value)
        {
            foreach (var spriteRenderer in renderers)
            {
                spriteRenderer.GetPropertyBlock(_block);
                _block.SetFloat(propertyId, value);
                spriteRenderer.SetPropertyBlock(_block);
            }
        }
    }
}
