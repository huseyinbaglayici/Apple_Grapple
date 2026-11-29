using System;
using Project.Common.UI;
using Project.Game.Controllers.Unit;
using UnityEngine;

namespace Project.Game.Controllers.Player
{
    public sealed class PlayerJoystickController : MonoBehaviour
    {
        [SerializeField] private TouchJoystick _joystick;

        private UnitController _player;

        public event Action Pressed
        {
            add => _joystick.Pressed += value;
            remove => _joystick.Pressed -= value;
        }

        public void Init(UnitController player) => _player = player;

        public void SetActive(bool active)
        {
            _joystick.gameObject.SetActive(active);
            if (!active) _player.SetMovementDirection(Vector2.zero);
        }

        private void FixedUpdate()
        {
            if (_joystick.gameObject.activeSelf) _player.SetMovementDirection(_joystick.Direction);
        }
    }
}
