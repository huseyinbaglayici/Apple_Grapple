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

        public WanderState(UnitAIBlackboard blackboard, UnitAIConfig.WanderSettings settings) : base(blackboard) => _settings = settings;

        public override void Enter() => PickTarget();

        public override void Tick(float deltaTime)
        {
            if (Vector2.Distance(_target, Blackboard.Position) <= _settings.ArriveDistance) PickTarget();
            Blackboard.MoveDirection = (_target - Blackboard.Position).normalized;
        }

        private void PickTarget()
        {
            var origin = Blackboard.Position;
            var seeking = Blackboard.SwordCount > 0 && !Blackboard.IsOutgunned && Blackboard.NearestOpponent != null;
            for (var i = 0; i < MaxPointAttempts; i++)
            {
                var direction = seeking ? TowardOpponent(origin) : Random.insideUnitCircle.normalized;
                _target = origin + direction * _settings.PointDistance.RandomInRange();
                if (Blackboard.Map.Contains(_target, _settings.FenceMargin) && !IsNearThreat(_target)) return;
            }
            _target = Blackboard.Map.Clamp(_target, _settings.FenceMargin);
        }

        private Vector2 TowardOpponent(Vector2 origin)
        {
            var straight = ((Vector2)Blackboard.NearestOpponent.transform.position - origin).normalized;
            var spread = Random.Range(-_settings.SeekSpread, _settings.SeekSpread);
            return straight.Rotate(spread);
        }

        private bool IsNearThreat(Vector2 point) =>
            Blackboard.IsOutgunned &&
            Vector2.Distance(point, Blackboard.NearestOpponentPosition) < _settings.ThreatSafeDistance;
    }
}
