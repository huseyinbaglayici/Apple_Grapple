using Project.Core.StateMachine;

namespace Project.Game.Controllers.AI.States
{
    public enum UnitAIStateType
    {
        Wander,
        CollectSword,
        Attack,
        Flee
    }

    public abstract class UnitAIState : State
    {
        protected readonly UnitAIBlackboard Blackboard;

        protected UnitAIState(UnitAIBlackboard blackboard) => Blackboard = blackboard;
    }
}
