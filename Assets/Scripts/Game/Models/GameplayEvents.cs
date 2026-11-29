using Project.Core.Events;
using Project.Game.Helpers.Enums;
using UnityEngine;

namespace Project.Game.Models
{
    public readonly struct GameStateChanged : IEvent
    {
        public readonly GameState State;
        public GameStateChanged(GameState state) => State = state;
    }

    public readonly struct SwordsClashed : IEvent { }

    public readonly struct UnitDied : IEvent
    {
        public readonly Vector2 Position;
        public UnitDied(Vector2 position) => Position = position;
    }
}
