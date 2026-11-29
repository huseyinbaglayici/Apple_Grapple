using Project.Core.Events;
using Project.Game.Models;
using Project.Game.UI;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    [RequireComponent(typeof(UnitController), typeof(UnitHitFeedbackController))]
    public sealed class UnitHealthController : MonoBehaviour
    {
        [SerializeField] private UnitHudUI _hud;

        private int _health;
        private UnitController _unit;
        private UnitHitFeedbackController _feedback;

        public bool IsDead => _health <= 0;

        public UnitHealthController Killer { get; private set; }

        private void Awake()
        {
            _unit = GetComponent<UnitController>();
            _feedback = GetComponent<UnitHitFeedbackController>();
            RestoreFull();
        }

        public void RestoreFull()
        {
            _health = _unit.Stats.MaxHealth;
            Killer = null;
            _hud.SetHealth(1f, instant: true);
        }

        public void TakeHit(Vector2 direction, UnitHealthController attacker)
        {
            if (IsDead) return;
            _health--;
            _hud.SetHealth((float)_health / _unit.Stats.MaxHealth);
            _feedback.PlayHit();
            if (IsDead)
            {
                Killer = attacker;
                Die(direction);
            }
            else _unit.Knockback(direction.normalized * _unit.Stats.KnockbackSpeed);
        }

        private void Die(Vector2 direction)
        {
            _hud.gameObject.SetActive(false);
            _unit.Swords.Clear();
            _unit.Swords.gameObject.SetActive(false);
            _unit.enabled = false;
            // Raised after leaving UnitController.Active so listeners count only the living.
            EventBus<UnitDied>.Raise(new UnitDied(transform.position));
            _feedback.PlayDeath(direction);
        }
    }
}
