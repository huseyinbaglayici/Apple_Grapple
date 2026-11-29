using System.Collections.Generic;
using Project.Core.Collections;
using Project.Game.Controllers.Weapon;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class UnitController : MonoBehaviour
    {
        private static readonly HashSet<UnitController> ActiveUnits = new();

        public static ReadOnlyHashSet<UnitController> Active => new(ActiveUnits);

        private static readonly int MovingHash = Animator.StringToHash("Moving");
        private static readonly int MovingSpeedMultiplierHash = Animator.StringToHash("MovingSpeedMultiplier");
        private const float MovingThreshold = 0.01f;

        [SerializeField] private UnitStatsConfig _stats;
        [Tooltip("Mirrored on X to face left.")]
        [SerializeField] private Transform _content;
        [SerializeField] private Animator _animator;

        private Rigidbody2D _rigidbody;
        private Vector2 _movementDirection;
        private Vector2 _knockbackVelocity;
        private bool _isLookingToLeft;

        public Vector2 FacingDirection { get; private set; } = Vector2.right;
        public UnitHealthController Health { get; private set; }
        public SwordGroupController Swords { get; private set; }
        public UnitIdentityController Identity { get; private set; }
        public Vector2 Velocity => _rigidbody.linearVelocity;
        public UnitStatsConfig Stats => _stats;

        public void SetStats(UnitStatsConfig stats)
        {
            _stats = stats;
            Health.RestoreFull();
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            Health = GetComponent<UnitHealthController>();
            Identity = GetComponent<UnitIdentityController>();
            // Include inactive: swords are hidden on death but still counted.
            Swords = GetComponentInChildren<SwordGroupController>(true);
        }

        private void OnEnable()
        {
            ActiveUnits.Add(this);
            _rigidbody.simulated = true;
        }

        private void OnDisable()
        {
            ActiveUnits.Remove(this);
            _rigidbody.simulated = false;
        }

        public void SetMovementDirection(Vector2 direction)
        {
            _movementDirection = Vector2.ClampMagnitude(direction, 1f);
            if (_movementDirection.sqrMagnitude > MovingThreshold * MovingThreshold) FacingDirection = _movementDirection.normalized;
        }

        public void Knockback(Vector2 velocity) => _knockbackVelocity = velocity;

        private void FixedUpdate()
        {
            var velocity = _movementDirection * _stats.MovementSpeed;
            _rigidbody.linearVelocity = velocity + _knockbackVelocity;
            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, _stats.KnockbackDeceleration * Time.fixedDeltaTime);
            UpdateFacing(velocity.x);
            UpdateAnimator(velocity);
        }

        private void UpdateFacing(float horizontalVelocity)
        {
            if (Mathf.Abs(horizontalVelocity) < MovingThreshold) return;
            var lookLeft = horizontalVelocity < 0f;
            if (lookLeft == _isLookingToLeft) return;

            _isLookingToLeft = lookLeft;
            var scale = _content.localScale;
            scale.x = Mathf.Abs(scale.x) * (lookLeft ? -1f : 1f);
            _content.localScale = scale;
        }

        private void UpdateAnimator(Vector2 velocity)
        {
            var speedRatio = _stats.MovementSpeed > 0f ? velocity.magnitude / _stats.MovementSpeed : 0f;
            _animator.SetBool(MovingHash, speedRatio > MovingThreshold);
            _animator.SetFloat(MovingSpeedMultiplierHash, Mathf.Max(speedRatio, MovingThreshold));
        }
    }
}