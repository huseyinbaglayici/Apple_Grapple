using System.Collections.Generic;
using DG.Tweening;
using Project.Core.Pooling;
using Project.Core.Services;
using Project.Game.Controllers.Unit;
using UnityEngine;

namespace Project.Game.Controllers.Weapon
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class SwordGroupController : MonoBehaviour
    {
        [SerializeField] private RotatingSwordController _swordPrefab;
        [SerializeField, Min(0f)] private float _placementRadius = 1.4f;
        [Tooltip("Degrees per second, clockwise.")]
        [SerializeField] private float _rotationSpeed = 300f;
        [Tooltip("Units per second.")]
        [SerializeField, Min(0f)] private float _slotMoveSpeed = 3.5f;
        [Tooltip("Degrees per second.")]
        [SerializeField, Min(0f)] private float _slotRotateSpeed = 100f;
        [Tooltip("Seconds to re-space evenly after a sword breaks.")]
        [SerializeField, Min(0.01f)] private float _respaceDuration = 2.5f;
        [SerializeField] private Ease _respaceEase = Ease.InOutSine;

        private readonly List<RotatingSwordController> _swords = new();
        private readonly List<float> _slotAngles = new();
        private readonly List<float> _respaceFrom = new();
        private readonly List<float> _respaceDelta = new();
        private float _respaceElapsed;
        private bool _isRespacing;
        private Rigidbody2D _rigidbody;

        public int SwordCount => _swords.Count;
        public RotatingSwordController SwordPrefab => _swordPrefab;
        public UnitHealthController OwnerHealth { get; private set; }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            OwnerHealth = GetComponentInParent<UnitHealthController>();
        }

        private void FixedUpdate() => _rigidbody.MoveRotation(_rigidbody.rotation - _rotationSpeed * Time.fixedDeltaTime);

        private void Update()
        {
            if (_isRespacing) Respace(Time.deltaTime);
            for (var i = 0; i < _swords.Count; i++)
            {
                var slot = Slot(_slotAngles[i]);
                var sword = _swords[i].transform;
                sword.localPosition = Vector3.MoveTowards(sword.localPosition, slot.position, _slotMoveSpeed * Time.deltaTime);
                sword.localRotation = Quaternion.RotateTowards(sword.localRotation, slot.rotation, _slotRotateSpeed * Time.deltaTime);
            }
        }

        public void AddSwords(int count)
        {
            for (var i = 0; i < count; i++) AddSword();
        }

        public void AddSword()
        {
            if (OwnerHealth.IsDead) return;
            var sword = AppServices.Get<PoolService>().Spawn(_swordPrefab, transform.position, transform);
            _swords.Add(sword);
            _isRespacing = false;
            var start = _slotAngles.Count > 0 ? _slotAngles[0] : 0f;
            _slotAngles.Clear();
            for (var i = 0; i < _swords.Count; i++) _slotAngles.Add(start + Step * i);
            var slot = Slot(_slotAngles[^1]);
            sword.transform.SetLocalPositionAndRotation(slot.position, slot.rotation);
            sword.Attach(this);
        }

        public void RemoveSword(RotatingSwordController sword)
        {
            var index = _swords.IndexOf(sword);
            if (index < 0) return;
            _swords.RemoveAt(index);
            _slotAngles.RemoveAt(index);
            StartRespacing();
        }

        public void Clear()
        {
            var pool = AppServices.Get<PoolService>();
            foreach (var sword in _swords) pool.Despawn(sword);
            _swords.Clear();
            _slotAngles.Clear();
            _isRespacing = false;
        }

        private float Step => 360f / _swords.Count;

        private void StartRespacing()
        {
            if (_swords.Count == 0) return;
            // Even slots shifted by the swords' average drift, so together they move as little as possible.
            var reference = _slotAngles[0];
            var drift = 0f;
            for (var i = 0; i < _slotAngles.Count; i++) drift += Mathf.DeltaAngle(reference, _slotAngles[i] - Step * i);
            var offset = reference + drift / _slotAngles.Count;

            _respaceFrom.Clear();
            _respaceDelta.Clear();
            for (var i = 0; i < _slotAngles.Count; i++)
            {
                _respaceFrom.Add(_slotAngles[i]);
                _respaceDelta.Add(Mathf.DeltaAngle(_slotAngles[i], offset + Step * i));
            }
            _respaceElapsed = 0f;
            _isRespacing = true;
        }

        private void Respace(float deltaTime)
        {
            _respaceElapsed += deltaTime;
            var progress = DOVirtual.EasedValue(0f, 1f, Mathf.Clamp01(_respaceElapsed / _respaceDuration), _respaceEase);
            for (var i = 0; i < _slotAngles.Count; i++) _slotAngles[i] = _respaceFrom[i] + _respaceDelta[i] * progress;
            if (_respaceElapsed >= _respaceDuration) _isRespacing = false;
        }

        private Pose Slot(float angle)
        {
            var direction = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            return new Pose(direction * _placementRadius, Quaternion.Euler(0f, 0f, angle));
        }
    }
}
