using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Unit Stats Config", fileName = "UnitStatsConfig")]
    public sealed class UnitStatsConfig : ScriptableObject
    {
        [Tooltip("Hits it takes before dying.")]
        [SerializeField, Min(1)] private int _maxHealth = 3;
        [SerializeField, Min(0f)] private float _movementSpeed = 6f;
        [SerializeField, Min(0f)] private float _knockbackSpeed = 13f;
        [Tooltip("Units/s² the knockback loses until it stops.")]
        [SerializeField, Min(0f)] private float _knockbackDeceleration = 100f;

        public int MaxHealth => _maxHealth;
        public float MovementSpeed => _movementSpeed;
        public float KnockbackSpeed => _knockbackSpeed;
        public float KnockbackDeceleration => _knockbackDeceleration;
    }
}
