using Project.Core.Extensions;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.AI.States
{
    public sealed class WanderState : UnitAIState
    {
        private const int MaxPointAttempts = 8;

        private readonly UnitAIConfig.WanderSettings _settings;
        private Vector2 _target;
        private float _pauseLeft;

        public WanderState(UnitAIBlackboard blackboard, UnitAIConfig.WanderSettings settings) : base(blackboard) => _settings = settings;

        public override void Enter()
        {
            _pauseLeft = 0f;
            PickTarget();
        }

        public override void Tick(float deltaTime)
        {
            if (_pauseLeft > 0f)
            {
                _pauseLeft -= deltaTime;
                if (_pauseLeft <= 0f) PickTarget();
                return;
            }

            var toTarget = _target - Blackboard.Position;
            if (toTarget.magnitude > _settings.ArriveDistance)
            {
                Blackboard.MoveDirection = toTarget.normalized;
                return;
            }

            Blackboard.MoveDirection = Vector2.zero;
            _pauseLeft = _settings.PauseDuration.RandomInRange();
        }

        private void PickTarget()
        {
            var origin = Blackboard.Position;
            var seeking = Blackboard.SwordCount > 0 && !Blackboard.IsOutgunned && Blackboard.NearestOpponent != null;
            for (var i = 0; i < MaxPointAttempts; i++)
            {
                var direction = seeking ? TowardOpponent(origin) : Random.insideUnitCircle.normalized;
                _target = origin + direction * _settings.PointDistance.RandomInRange();
                if (Blackboard.Map.Contains(_target, _settings.FenceMargin) && !IsTowardThreat(origin, _target)) return;
            }
            _target = Blackboard.Map.Clamp(_target, _settings.FenceMargin);
        }

        private Vector2 TowardOpponent(Vector2 origin)
        {
            var straight = ((Vector2)Blackboard.NearestOpponent.transform.position - origin).normalized;
            var spread = Random.Range(-_settings.SeekSpread, _settings.SeekSpread);
            return straight.Rotate(spread);
        }

        private bool IsTowardThreat(Vector2 origin, Vector2 point)
        {
            if (!Blackboard.IsOutgunned) return false;
            Vector2 threat = Blackboard.NearestOpponent.transform.position;
            return Vector2.Distance(point, threat) < Vector2.Distance(origin, threat);
        }
    }
}
