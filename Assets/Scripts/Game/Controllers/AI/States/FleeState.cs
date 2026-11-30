using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.AI.States
{
    public sealed class FleeState : UnitAIState
    {
        private const int DirectionCount = 16;
        // Hysteresis (world units) so near-equal directions don't flicker.
        private const float KeepDirectionBonus = 0.5f;
        private const float SameDirectionDot = 0.9f;

        private readonly UnitAIConfig.FleeSettings _settings;

        public FleeState(UnitAIBlackboard blackboard, UnitAIConfig.FleeSettings settings) : base(blackboard) => _settings = settings;

        public override void Tick(float deltaTime)
        {
            if (!Blackboard.HasOpponent)
            {
                Blackboard.LookAgain = true;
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
            var best = (position - (Vector2)Blackboard.NearestOpponent.transform.position).normalized;
            var bestRoom = float.MinValue;
            for (var i = 0; i < DirectionCount; i++)
            {
                var angle = i * Mathf.PI * 2f / DirectionCount;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var ahead = position + direction * _settings.LookAhead;
                if (!Blackboard.Map.Contains(ahead, _settings.FenceMargin)) continue;
                var room = RoomFromThreats(ahead);
                if (Vector2.Dot(direction, current) > SameDirectionDot) room += KeepDirectionBonus;
                if (room <= bestRoom) continue;
                bestRoom = room;
                best = direction;
            }

            return best;
        }

        private float RoomFromThreats(Vector2 point)
        {
            if (Blackboard.Threats.Count == 0)
                return Vector2.Distance(point, Blackboard.NearestOpponent.transform.position);
            var room = float.MaxValue;
            foreach (var threat in Blackboard.Threats)
                room = Mathf.Min(room, Vector2.Distance(point, threat.transform.position));
            return room;
        }

        // Sense already excludes bubbles the opponent is closer to.
        private bool TryGrabBubble(Vector2 position, Vector2 away)
        {
            if (!Blackboard.HasFreeBubble) return false;
            var toBubble = (Vector2)Blackboard.NearestFreeBubble.transform.position - position;
            if (toBubble.magnitude > _settings.GrabDistance || Vector2.Angle(away, toBubble) > _settings.GrabAngle)
                return false;
            Blackboard.MoveDirection = toBubble.normalized;
            return true;
        }
    }
}
