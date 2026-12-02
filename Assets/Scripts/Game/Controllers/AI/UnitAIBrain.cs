using Project.Core.StateMachine;
using Project.Game.Controllers.AI.States;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Pickup;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.AI
{
    public sealed class UnitAIBrain
    {
        private readonly UnitAIConfig.DecisionSettings _settings;
        private readonly StateMachine<UnitAIStateType> _stateMachine;
        private float _bubbleSearchBonus;

        public UnitAIBrain(UnitController unit, MapController map, UnitAIConfig config)
        {
            _settings = config.Decisions;
            Blackboard = new UnitAIBlackboard(unit, map);
            _stateMachine = new StateMachine<UnitAIStateType>()
                .Add(UnitAIStateType.Wander, new WanderState(Blackboard, config.Wander))
                .Add(UnitAIStateType.CollectSword, new CollectSwordState(Blackboard))
                .Add(UnitAIStateType.Attack, new AttackState(Blackboard, config.Attack))
                .Add(UnitAIStateType.Flee, new FleeState(Blackboard, config.Flee));
        }

        public UnitAIBlackboard Blackboard { get; }
        public UnitAIStateType? State => _stateMachine.CurrentKey;

        public void Think()
        {
            Blackboard.TimeSinceThink = 0f;
            Blackboard.ThinkAgain = false;
            Sense();
            Decide();
        }

        public void Tick(float deltaTime)
        {
            Blackboard.TimeSinceThink += deltaTime;
            if (State == UnitAIStateType.Wander) _bubbleSearchBonus += _settings.BubbleSearchGrowth * deltaTime;
            _stateMachine.Tick(deltaTime);
        }

        private void Sense()
        {
            var blackboard = Blackboard;
            var position = blackboard.Position;
            var mySwords = blackboard.Unit.Swords.SwordCount;
            blackboard.SwordCount = mySwords;

            blackboard.NearestOpponent = null;
            blackboard.NearestOpponentDistance = float.MaxValue;
            blackboard.NearestThreat = null;
            blackboard.NearestThreatDistance = float.MaxValue;
            blackboard.Threats.Clear();
            foreach (var unit in UnitController.Active)
            {
                if (unit == blackboard.Unit) continue;
                var distance = Vector2.Distance(position, unit.transform.position);
                if (distance < blackboard.NearestOpponentDistance)
                {
                    blackboard.NearestOpponent = unit;
                    blackboard.NearestOpponentDistance = distance;
                }

                if (!UnitStrengthRules.IsOutgunned(mySwords, unit.Swords.SwordCount)) continue;
                if (distance < blackboard.NearestThreatDistance)
                {
                    blackboard.NearestThreat = unit;
                    blackboard.NearestThreatDistance = distance;
                }
                if (distance <= _settings.FleeStopDistance) blackboard.Threats.Add(unit);
            }

            var nearest = blackboard.NearestOpponent;
            blackboard.NearestOpponentPosition = nearest != null ? (Vector2)nearest.transform.position : Vector2.zero;
            blackboard.NearestOpponentVelocity = nearest != null ? nearest.Velocity : Vector2.zero;
            blackboard.IsOutgunned = nearest != null && UnitStrengthRules.IsOutgunned(mySwords, nearest.Swords.SwordCount);
            blackboard.NearestThreatPosition = blackboard.HasThreat ? (Vector2)blackboard.NearestThreat.transform.position : Vector2.zero;

            blackboard.NearestFreeBubble = null;
            blackboard.NearestFreeBubbleDistance = float.MaxValue;
            foreach (var bubble in WeaponPickupItemController.Active)
            {
                if (bubble.IsCollectStarted) continue;
                var distance = Vector2.Distance(position, bubble.transform.position);
                if (distance >= blackboard.NearestFreeBubbleDistance) continue;
                if (blackboard.HasThreat &&
                    Vector2.Distance(blackboard.NearestThreatPosition, bubble.transform.position) < distance) continue;
                blackboard.NearestFreeBubble = bubble;
                blackboard.NearestFreeBubbleDistance = distance;
            }
        }

        private void Decide()
        {
            var current = _stateMachine.CurrentKey;
            var mySwords = Blackboard.SwordCount;

            var fleeDistance = current == UnitAIStateType.Flee
                ? _settings.FleeStopDistance
                : _settings.FleeStartDistance;
            var wantsToFlee = Blackboard.NearestThreatDistance <= fleeDistance;

            var chaseDistance = current == UnitAIStateType.Attack
                ? _settings.AttackGiveUpDistance
                : _settings.AttackNoticeDistance;
            var wantsToAttack = mySwords > 0 && !Blackboard.IsOutgunned &&
                                Blackboard.NearestOpponentDistance <= chaseDistance;

            var wantsSwords = mySwords < _settings.CollectBelowSwordCount &&
                              Blackboard.NearestFreeBubbleDistance <= _settings.BubbleNoticeDistance + _bubbleSearchBonus;

            var next = wantsToFlee ? UnitAIStateType.Flee
                : wantsToAttack ? UnitAIStateType.Attack
                : wantsSwords ? UnitAIStateType.CollectSword
                : UnitAIStateType.Wander;
            if (current == next) return;
            if (next == UnitAIStateType.Wander) _bubbleSearchBonus = 0f;
            _stateMachine.ChangeState(next);
        }
    }
}