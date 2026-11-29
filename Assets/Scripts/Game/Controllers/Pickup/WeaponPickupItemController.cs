using System;
using System.Collections.Generic;
using DG.Tweening;
using Project.Common.Tween;
using Project.Core.Audio;
using Project.Core.Collections;
using Project.Core.Pooling;
using Project.Core.Services;
using UnityEngine;

namespace Project.Game.Controllers.Pickup
{
    public sealed class WeaponPickupItemController : MonoBehaviour, IPoolable
    {
        private static readonly HashSet<WeaponPickupItemController> ActiveItems = new();

        public static ReadOnlyHashSet<WeaponPickupItemController> Active => new(ActiveItems);

        [SerializeField] private Collider2D _triggerCollider;
        [SerializeField] private SpriteRenderer _shadowRenderer;
        [SerializeField] private Transform _itemTransform;
        [SerializeField] private ParticleSystem _pickupParticlePrefab;
        [SerializeField, Min(0.01f)] private float _weaponRotationTweenDuration = 5f;
        [SerializeField, Min(0.01f)] private float _collectTweenDuration = 0.3f;
        [SerializeField] private Ease _collectTweenEase = Ease.InBack;
        [SerializeField] private float _collectTweenEaseOvershoot = 1.7f;

        private Tween _weaponRotationTween;
        private Tween _collectTween;
        private bool _isCollectStarted;

        public bool IsCollectStarted => _isCollectStarted;

        public static float DistanceToNearestFree(Vector2 point)
        {
            var nearest = float.MaxValue;
            foreach (var item in ActiveItems)
                if (!item._isCollectStarted)
                    nearest = Mathf.Min(nearest, Vector2.Distance(point, item.transform.position));
            return nearest;
        }

        private void Awake() =>
            _weaponRotationTween = _itemTransform
                .DOLocalRotate(Vector3.back * 360f, _weaponRotationTweenDuration, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear)
                .SetLoops(-1)
                .SetLink(gameObject)
                .Reusable();

        private void OnEnable()
        {
            ActiveItems.Add(this);
            _weaponRotationTween.Play();
        }

        private void OnDisable()
        {
            ActiveItems.Remove(this);
            _weaponRotationTween.Pause();
        }

        public void OnSpawn()
        {
            _isCollectStarted = false;
            _triggerCollider.enabled = true;
            _shadowRenderer.enabled = true;
        }

        public void OnDespawn()
        {
            _collectTween?.Kill();
            _collectTween = null;
        }

        public void StartCollect(Transform collector, Action onCollected)
        {
            if (_isCollectStarted) return;
            _isCollectStarted = true;
            _triggerCollider.enabled = false;
            _shadowRenderer.enabled = false;

            // Tween the offset so it follows a moving collector.
            _collectTween = DOTween.To(
                    () => transform.position - collector.position,
                    offset => { if (collector != null) transform.position = collector.position + offset; },
                    Vector3.zero, _collectTweenDuration)
                .SetEase(_collectTweenEase, _collectTweenEaseOvershoot)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    _collectTween = null;
                    var pool = AppServices.Get<PoolService>();
                    pool.Spawn(_pickupParticlePrefab, transform.position);
                    AppServices.Get<AudioService>().PlaySfx(AudioIds.SwordPickup);
                    onCollected();
                    pool.Despawn(this);
                });
        }
    }
}
