using Project.Game.Models;

namespace Project.Game.Controllers.AI.States
{
    public sealed class AttackState : UnitAIState
    {
        private readonly UnitAIConfig.AttackSettings _settings;

        public AttackState(UnitAIBlackboard blackboard, UnitAIConfig.AttackSettings settings) : base(blackboard) => _settings = settings;

        public override void Tick(float deltaTime)
        {
            if (!Blackboard.HasOpponent)
            {
                Blackboard.ThinkAgain = true;
                return;
            }
            var lead = Blackboard.TimeSinceThink + _settings.PredictionTime;
            var aim = Blackboard.NearestOpponentPosition + Blackboard.NearestOpponentVelocity * lead;
            Blackboard.MoveDirection = (aim - Blackboard.Position).normalized;
        }
    }
}
