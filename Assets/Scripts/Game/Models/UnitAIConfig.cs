using System;
using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Unit AI Config", fileName = "UnitAIConfig")]
    public sealed class UnitAIConfig : ScriptableObject
    {
        [Tooltip("Seconds between decisions; acts on stale info in between.")]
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
            [Tooltip("Flees when a clearly stronger opponent is this close.")]
            [Min(0f)] public float FleeStartDistance = 6f;
            [Tooltip("Stops fleeing beyond this distance.")]
            [Min(0f)] public float FleeStopDistance = 9f;
            [Tooltip("With a sword, chases opponents this close.")]
            [Min(0f)] public float AttackNoticeDistance = 7f;
            [Tooltip("Gives up beyond this; above notice distance to avoid flip-flopping.")]
            [Min(0f)] public float AttackGiveUpDistance = 11f;
            [Min(1)] public int CollectBelowSwordCount = 6;
            [Min(0f)] public float BubbleNoticeDistance = 12f;
            [Tooltip("While wandering, bubble notice distance grows by this much per second so a cornered unit still finds swords.")]
            [Min(0f)] public float BubbleSearchGrowth = 2f;
        }

        [Serializable]
        public sealed class WanderSettings
        {
            [Tooltip("Distance to the next wander point.")]
            public Vector2 PointDistance = new(2f, 6f);
            [Tooltip("Min distance inside the fence.")]
            [Min(0f)] public float FenceMargin = 2f;
            [Min(0.05f)] public float ArriveDistance = 0.5f;
            [Tooltip("Max degrees off the line when seeking an opponent.")]
            [Range(0f, 180f)] public float SeekSpread = 45f;
            [Tooltip("When outgunned, skips points closer than this to the opponent. Keep above Flee Start Distance.")]
            [Min(0f)] public float ThreatSafeDistance = 10f;
        }

        [Serializable]
        public sealed class AttackSettings
        {
            [Tooltip("Seconds to lead the target (0 = aim straight).")]
            [Min(0f)] public float PredictionTime = 0.3f;
        }

        [Serializable]
        public sealed class FleeSettings
        {
            [Tooltip("How far ahead escape points are scored.")]
            [Min(0.5f)] public float LookAhead = 3f;
            [Tooltip("Escape points are kept this far inside the fence.")]
            [Min(0f)] public float FenceMargin = 1.5f;
            [Tooltip("Max distance to grab a bubble while fleeing.")]
            [Min(0f)] public float GrabDistance = 6f;
            [Tooltip("Max degrees off the escape direction.")]
            [Range(0f, 180f)] public float GrabAngle = 60f;
        }
    }
}
