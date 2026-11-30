using System.Collections;
using Project.Common.UI.Popups;
using Project.Core.Debugging;
using Project.Core.Events;
using Project.Core.Services;
using Project.Game.Controllers.Map;
using Project.Game.Controllers.Pickup;
using Project.Game.Controllers.Player;
using Project.Game.Controllers.Unit;
using Project.Game.Helpers.Enums;
using Project.Game.Models;
using Project.Game.Services;
using Project.Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.Controllers
{
    public sealed class GameplaySceneController : MonoBehaviour
    {
        private const string WinDebugAction = "Win level";
        private const string LoseDebugAction = "Lose level";

        [Tooltip("Map, player, enemies and sword bubbles.")]
        [SerializeField] private LevelDataConfig _level;
        [SerializeField] private MapController _map;
        [SerializeField] private UnitFactoryController _units;
        [SerializeField] private PickupItemFactoryController _pickups;
        [SerializeField] private PlayerJoystickController _playerInput;
        [SerializeField] private CameraController _camera;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private PausePopup _pausePopup;
        [Tooltip("Seconds from the player's death to Lost, so the death plays out first.")]
        [SerializeField, Min(0f)] private float _loseDelay = 0.5f;
        [Tooltip("Seconds from the last enemy's death to Won.")]
        [SerializeField, Min(0f)] private float _winDelay = 1f;

        private GameState _state;
        private Coroutine _finishRoutine;

        private void Awake()
        {
            _map.Build(_level.Map);
            _units.Init(_level, _map);
            _playerInput.Init(_units.Player);
            _camera.SetTarget(_units.Player.transform);
            var spawnPoints = _level.FixedEnemySpawnPoints();
            spawnPoints.Add(_units.Player.transform.position);
            _pickups.Init(_level.SwordBubbles, _map, spawnPoints, _camera);
        }

        private void OnEnable() => EventBus<UnitDied>.Subscribe(OnUnitDied);

        private void OnDisable() => EventBus<UnitDied>.Unsubscribe(OnUnitDied);

        private void Start()
        {
            _pauseButton.onClick.AddListener(() => AppServices.Get<PopupService>().Show(_pausePopup));
            DebugPanel.AddAction(WinDebugAction, () => ForceFinish(GameState.Won));
            DebugPanel.AddAction(LoseDebugAction, () => ForceFinish(GameState.Lost));

            // UI subscribes in OnEnable, which runs before any Start.
            SetState(GameState.WaitingForInput);
            _playerInput.Pressed += OnFirstInput;
        }

        private void OnDestroy()
        {
            _playerInput.Pressed -= OnFirstInput;
            DebugPanel.RemoveAction(WinDebugAction);
            DebugPanel.RemoveAction(LoseDebugAction);
        }

        private void OnFirstInput()
        {
            _playerInput.Pressed -= OnFirstInput;
            SetState(GameState.Playing);
        }

        private void OnUnitDied(UnitDied evt)
        {
            if (_state == GameState.Lost)
            {
                FollowKiller();
                return;
            }

            if (_state != GameState.Playing || _finishRoutine != null) return;
            if (_units.Player.Health.IsDead)
                _finishRoutine = StartCoroutine(FinishRoutine(_loseDelay));
            else if (_units.AllEnemiesSpawned && UnitController.Active.Count == 1)
                _finishRoutine = StartCoroutine(FinishRoutine(_winDelay));
        }

        // Decided after the delay: dying in the same clash as the last enemy is a loss.
        private IEnumerator FinishRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            SetState(_units.Player.Health.IsDead ? GameState.Lost : GameState.Won);
        }

        private void ForceFinish(GameState state)
        {
            if (_state is GameState.Won or GameState.Lost) return;
            if (_finishRoutine != null) StopCoroutine(_finishRoutine);
            SetState(state);
        }

        private void SetState(GameState state)
        {
            _state = state;
            _playerInput.SetActive(state is GameState.WaitingForInput or GameState.Playing);
            _units.SetSpawning(state == GameState.Playing);
            foreach (var enemy in _units.Enemies) enemy.SetActive(state is GameState.Playing or GameState.Lost);
            _pickups.SetSpawning(state is GameState.Playing or GameState.Lost);
            if (state == GameState.Lost) FollowKiller();
            if (state is GameState.Won or GameState.Lost) AppServices.Get<ProgressService>().CompleteOnboarding();
            EventBus<GameStateChanged>.Raise(new GameStateChanged(state));
        }

        private void FollowKiller()
        {
            var watched = _units.Player.Health;
            // Bounded: two units can kill each other in the same clash.
            for (var i = 0; i <= _units.Enemies.Count && watched.IsDead && watched.Killer != null; i++)
                watched = watched.Killer;
            if (!watched.IsDead)
            {
                _camera.SetTarget(watched.transform);
                return;
            }

            foreach (var unit in UnitController.Active)
            {
                _camera.SetTarget(unit.transform);
                return;
            }
        }
    }
}
