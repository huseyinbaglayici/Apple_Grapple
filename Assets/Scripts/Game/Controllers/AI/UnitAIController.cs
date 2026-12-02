using Project.Game.Controllers.Map;
using Project.Game.Controllers.Unit;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers.AI
{
    [RequireComponent(typeof(UnitController))]
    public sealed class UnitAIController : MonoBehaviour
    {
        // Jitter on the think interval so enemies don't move on a steady beat.
        private const float ReactionSpread = 0.2f;

        [SerializeField] private UnitAIConfig _config;

        private float _nextThinkTime;
        private bool _isThinking = true;

        public UnitController Unit { get; private set; }
        public UnitAIBrain Brain { get; private set; }

        private void Awake() => Unit = GetComponent<UnitController>();

        public void Init(MapController map, UnitAIConfig config)
        {
            if (config != null) _config = config;
            Brain = new UnitAIBrain(Unit, map, _config);
        }

        private void Start()
        {
            _nextThinkTime = Time.time + Random.Range(0f, _config.ReactionTime);
            Brain.Think();
        }

        public void SetThinking(bool thinking)
        {
            _isThinking = thinking;
            if (!thinking) Unit.SetMovementDirection(Vector2.zero);
        }

        private void Update()
        {
            if (Unit.Health.IsDead)
            {
                enabled = false;
                return;
            }
            if (!_isThinking) return;
            if (Time.time >= _nextThinkTime || Brain.Blackboard.ThinkAgain)
            {
                _nextThinkTime = Time.time + _config.ReactionTime * Random.Range(1f - ReactionSpread, 1f + ReactionSpread);
                Brain.Think();
            }
            Brain.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (_isThinking) Unit.SetMovementDirection(Brain.Blackboard.MoveDirection);
        }
    }
}
