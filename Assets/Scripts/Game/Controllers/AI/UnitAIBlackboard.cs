using System.Collections.Generic;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Pickup;
using Project.Game.Controllers.Unit;
using UnityEngine;

namespace Project.Game.Controllers.AI
{
    public sealed class UnitAIBlackboard
    {
        public readonly UnitController Unit;
        public readonly MapController Map;

        public float TimeSinceThink;
        public int SwordCount;
        public UnitController NearestOpponent;
        public float NearestOpponentDistance;
        public Vector2 NearestOpponentPosition;
        public Vector2 NearestOpponentVelocity;
        public int NearestOpponentSwordCount;
        public bool IsOutgunned;
        public readonly List<UnitController> Threats = new();
        public float NearestThreatDistance;
        public WeaponPickupItemController NearestFreeBubble;
        public float NearestFreeBubbleDistance;

        public bool ThinkAgain;

        public Vector2 MoveDirection;

        public UnitAIBlackboard(UnitController unit, MapController map)
        {
            Unit = unit;
            Map = map;
        }

        public Vector2 Position => Unit.transform.position;
        public bool HasOpponent => NearestOpponent != null && NearestOpponent.isActiveAndEnabled;
        public bool HasFreeBubble => NearestFreeBubble != null && NearestFreeBubble.isActiveAndEnabled &&
                                     !NearestFreeBubble.IsCollectStarted;
    }
}
