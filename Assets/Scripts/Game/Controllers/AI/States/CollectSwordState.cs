using UnityEngine;

namespace Project.Game.Controllers.AI.States
{
    public sealed class CollectSwordState : UnitAIState
    {
        public CollectSwordState(UnitAIBlackboard blackboard) : base(blackboard) { }

        public override void Tick(float deltaTime)
        {
            if (!Blackboard.HasFreeBubble)
            {
                Blackboard.ThinkAgain = true;
                return;
            }
            Blackboard.MoveDirection = ((Vector2)Blackboard.NearestFreeBubble.transform.position - Blackboard.Position).normalized;
        }
    }
}
