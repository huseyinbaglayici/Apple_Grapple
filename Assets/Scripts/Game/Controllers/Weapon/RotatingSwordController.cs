using System.Collections.Generic;
using DG.Tweening;
using Project.Common.Tween;
using Project.Core.Audio;
using Project.Core.Collections;
using Project.Core.Events;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Weapon
{
    public sealed class RotatingSwordController : MonoBehaviour, IPoolable
    {
        private static readonly HashSet<RotatingSwordController> ActiveSwords = new();

        public static ReadOnlyHashSet<RotatingSwordController> Active => new(ActiveSwords);

        [SerializeField] private Transform _content;
        [SerializeField] private Collider2D _hitboxTrigger;
        [SerializeField] private ParticleSystem _clashParticlePrefab;
        [SerializeField, Min(0f)] private float _showDuration = 0.7f;
        [SerializeField] private Ease _showEase = Ease.OutQuart;
        [Tooltip("The hitbox turns on before the growth ends.")]
        [SerializeField, Min(0f)] private float _hitboxEnableTime = 0.5f;
        [Tooltip("Repeat hits on the same unit within this time are ignored.")]
        [SerializeField, Min(0f)] private float _sameUnitHitCooldown = 0.3f;
        [Tooltip("Middle of the blade in Content space.")]
        [SerializeField] private Vector2 _bladeCenter = new(0.652f, 0f);
        [Tooltip("Seconds per turn while flying off.")]
        [SerializeField, Min(0.01f)] private float _breakSpinDuration = 0.2f;
        [SerializeField, Min(0.01f)] private float _breakFlySpeed = 30f;
        [SerializeField, Min(0f)] private float _breakFlyDistance = 100f;

        private SwordGroupController _owner;
        private Sequence _showSequence;
        private Tween _breakSpinTween;
        private Tween _breakFlyTween;
        private bool _isBroken;
        private UnitHealthController _lastHitUnit;
        private float _lastHitTime;

        public bool IsBroken => _isBroken;

        public SwordGroupController Owner => _owner;

        // Physics delivers a step's triggers after it; a sword despawned earlier in that batch has no owner.
        private bool IsLive => _owner != null && !_isBroken;

        public Vector2 ScratchPoint => _content.TransformPoint(_bladeCenter);

        private void Awake()
        {
            _showSequence = DOTween.Sequence()
                .Insert(0f, _content.DOScale(Vector3.one, _showDuration).SetEase(_showEase))
                .InsertCallback(_hitboxEnableTime, () => _hitboxTrigger.enabled = true)
                .SetLink(gameObject)
                .Reusable();
            _breakSpinTween = _content.DOLocalRotate(Vector3.back * 360f, _breakSpinDuration, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject)
                .Reusable();
        }

        private void OnEnable() => ActiveSwords.Add(this);

        private void OnDisable() => ActiveSwords.Remove(this);

        public void OnSpawn()
        {
            _isBroken = false;
            _lastHitUnit = null;
            // Break() unparents with world scale kept; reset it.
            transform.localScale = Vector3.one;
            _content.localRotation = Quaternion.identity;
        }

        public void OnDespawn()
        {
            _showSequence.Pause();
            _breakSpinTween.Pause();
            _breakFlyTween?.Kill();
            _breakFlyTween = null;
            _owner = null;
        }

        public void Attach(SwordGroupController owner)
        {
            _owner = owner;
            _content.localScale = Vector3.zero;
            _hitboxTrigger.enabled = false;
            _showSequence.Restart();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var body = other.attachedRigidbody;
            if (!IsLive || body == null) return;
            if (body.TryGetComponent(out RotatingSwordController otherSword)) Clash(otherSword, other);
            else if (body.TryGetComponent(out UnitHealthController unit) && unit != _owner.OwnerHealth) Hit(unit);
        }

        private void Hit(UnitHealthController unit)
        {
            if (unit == _lastHitUnit && Time.time - _lastHitTime < _sameUnitHitCooldown) return;
            _lastHitUnit = unit;
            _lastHitTime = Time.time;
            unit.TakeHit(transform.right, _owner.OwnerHealth);
        }

        private void Clash(RotatingSwordController otherSword, Collider2D other)
        {
            if (!otherSword.IsLive || otherSword._owner == _owner) return;

            // Both swords get the trigger; the first one handles the clash.
            var point = (Vector2)(_hitboxTrigger.bounds.center + other.bounds.center) * 0.5f;
            AppServices.Get<PoolService>().Spawn(_clashParticlePrefab, point);
            EventBus<SwordsClashed>.Raise(new SwordsClashed(_owner.OwnerHealth.transform, otherSword._owner.OwnerHealth.transform));
            AppServices.Get<AudioService>().PlaySfx(AudioIds.SwordClash);
            Break();
            otherSword.Break();
        }

        private void Break()
        {
            _isBroken = true;
            _owner.RemoveSword(this);
            _showSequence.Pause();
            _hitboxTrigger.enabled = false;
            transform.SetParent(null, worldPositionStays: true);

            _breakSpinTween.Restart();
            _breakFlyTween = transform.DOMove(transform.position + transform.right * _breakFlyDistance, _breakFlySpeed)
                .SetSpeedBased(true).SetEase(Ease.Linear).SetLink(gameObject)
                .OnComplete(() => AppServices.Get<PoolService>().Despawn(this));
        }
    }
}