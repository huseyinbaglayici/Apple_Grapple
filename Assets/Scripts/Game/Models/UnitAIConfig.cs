using System;
using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Unit AI Config", fileName = "UnitAIConfig")]
    public sealed class UnitAIConfig : ScriptableObject
    {
        [Tooltip("Seconds between decisions.")]
        [SerializeField, Min(0.02f)] private float _reactionTime = 0.3f;
        [SerializeField] private DecisionSettings _decisions = new();
        [SerializeField] private WanderSettings _wander = new();
        [SerializeField] private AttackSettings _attack = new();
        [SerializeField] private FleeSettings _flee = new();

        public float ReactionTime => _reactionTime;
        public DecisionSettings Decisions => _decisions;
        public WanderSettings Wander => _wander;
        public AttackSettings Attack => _attack;
        public FleeSettings Flee => _flee;

        [Serializable]
        public sealed class DecisionSettings
        {
            [Tooltip("Flee from stronger units this close.")]
            [Min(0f)] public float FleeStartDistance = 6f;
            [Tooltip("Stop fleeing past this.")]
            [Min(0f)] public float FleeStopDistance = 9f;
            [Tooltip("Chase opponents this close.")]
            [Min(0f)] public float AttackNoticeDistance = 7f;
            [Tooltip("Stop chasing past this.")]
            [Min(0f)] public float AttackGiveUpDistance = 11f;
            [Tooltip("Collect while swords are below this.")]
            [Min(1)] public int CollectBelowSwordCount = 6;
            [Tooltip("Goes for bubbles this close.")]
            [Min(0f)] public float BubbleNoticeDistance = 12f;
            [Tooltip("Notice distance growth per second.")]
            [Min(0f)] public float BubbleSearchGrowth = 2f;
        }

        [Serializable]
        public sealed class WanderSettings
        {
            [Tooltip("Min-max wander step.")]
            public Vector2 PointDistance = new(2f, 6f);
            [Tooltip("Min distance inside the fence.")]
            [Min(0f)] public float FenceMargin = 2f;
            [Tooltip("Close enough to count as arrived.")]
            [Min(0.05f)] public float ArriveDistance = 0.5f;
            [Tooltip("Max degrees off the opponent line.")]
            [Range(0f, 180f)] public float SeekSpread = 45f;
            [Tooltip("Skip points this close to a threat.")]
            [Min(0f)] public float ThreatSafeDistance = 10f;
        }

        [Serializable]
        public sealed class AttackSettings
        {
            [Tooltip("Seconds to lead the target.")]
            [Min(0f)] public float PredictionTime = 0.3f;
        }

        [Serializable]
        public sealed class FleeSettings
        {
            [Tooltip("Escape look-ahead distance.")]
            [Min(0.5f)] public float LookAhead = 3f;
            [Tooltip("Min distance inside the fence.")]
            [Min(0f)] public float FenceMargin = 1.5f;
            [Tooltip("Max bubble grab distance.")]
            [Min(0f)] public float GrabDistance = 6f;
            [Tooltip("Max degrees off the escape path.")]
            [Range(0f, 180f)] public float GrabAngle = 60f;
        }
    }
}
