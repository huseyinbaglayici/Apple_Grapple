using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Unit Stats Config", fileName = "UnitStatsConfig")]
    public sealed class UnitStatsConfig : ScriptableObject
    {
        [Tooltip("Hits it takes before dying.")]
        [SerializeField, Min(1)] private int _maxHealth = 3;
        [Tooltip("Units per second.")]
        [SerializeField, Min(0f)] private float _movementSpeed = 6f;
        [Tooltip("Push speed when hit.")]
        [SerializeField, Min(0f)] private float _knockbackSpeed = 13f;
        [Tooltip("Push slowdown, units/s².")]
        [SerializeField, Min(0f)] private float _knockbackDeceleration = 100f;
        [Tooltip("Sand scratch radius relative to the default brush.")]
        [SerializeField, Range(0.05f, 1f)] private float _scratchRadiusScale = 0.75f;

        public int MaxHealth => _maxHealth;
        public float MovementSpeed => _movementSpeed;
        public float KnockbackSpeed => _knockbackSpeed;
        public float KnockbackDeceleration => _knockbackDeceleration;
        public float ScratchRadiusScale => _scratchRadiusScale;
    }
}
