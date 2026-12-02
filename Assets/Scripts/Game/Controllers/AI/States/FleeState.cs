using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.AI.States
{
    public sealed class FleeState : UnitAIState
    {
        private const int DirectionCount = 16;
        private const float KeepDirectionBonus = 0.5f;
        private const float SameDirectionDot = 0.9f;
        private const float MinSlide = 0.5f;

        private readonly UnitAIConfig.FleeSettings _settings;

        public FleeState(UnitAIBlackboard blackboard, UnitAIConfig.FleeSettings settings) : base(blackboard) => _settings = settings;

        public override void Tick(float deltaTime)
        {
            if (!AllThreatsAlive())
            {
                Blackboard.ThinkAgain = true;
                return;
            }

            var position = Blackboard.Position;
            var away = SafestDirection(position);
            if (TryGrabBubble(position, away)) return;
            Blackboard.MoveDirection = away;
        }

        private Vector2 SafestDirection(Vector2 position)
        {
            var current = Blackboard.MoveDirection;
            var best = Vector2.zero;
            var bestRoom = RoomFromThreats(position);
            for (var i = 0; i < DirectionCount; i++)
            {
                var angle = i * Mathf.PI * 2f / DirectionCount;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var ahead = Blackboard.Map.Clamp(position + direction * _settings.LookAhead, _settings.FenceMargin);
                var slide = ahead - position;
                if (slide.sqrMagnitude < MinSlide * MinSlide) continue;
                slide.Normalize();
                var room = RoomFromThreats(ahead);
                if (Vector2.Dot(slide, current) > SameDirectionDot) room += KeepDirectionBonus;
                if (room <= bestRoom) continue;
                bestRoom = room;
                best = slide;
            }

            return best;
        }

        private bool AllThreatsAlive()
        {
            foreach (var threat in Blackboard.Threats)
                if (threat == null || !threat.isActiveAndEnabled) return false;
            return Blackboard.Threats.Count > 0;
        }

        private float RoomFromThreats(Vector2 point)
        {
            var room = float.MaxValue;
            foreach (var threat in Blackboard.Threats)
                room = Mathf.Min(room, Vector2.Distance(point, threat.transform.position));
            return room;
        }

        private bool TryGrabBubble(Vector2 position, Vector2 away)
        {
            if (away == Vector2.zero || !Blackboard.HasFreeBubble) return false;
            var toBubble = (Vector2)Blackboard.NearestFreeBubble.transform.position - position;
            if (toBubble.magnitude > _settings.GrabDistance || Vector2.Angle(away, toBubble) > _settings.GrabAngle)
                return false;
            Blackboard.MoveDirection = toBubble.normalized;
            return true;
        }
    }
}
