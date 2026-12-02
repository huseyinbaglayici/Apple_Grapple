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

    public readonly struct SwordsClashed : IEvent
    {
        public readonly Transform First;
        public readonly Transform Second;

        public SwordsClashed(Transform first, Transform second)
        {
            First = first;
            Second = second;
        }

        public bool Involves(Transform unit) => First == unit || Second == unit;
    }

    public readonly struct UnitDied : IEvent
    {
        public readonly Vector2 Position;
        public readonly Transform Killer;

        public UnitDied(Vector2 position, Transform killer)
        {
            Position = position;
            Killer = killer;
        }
    }
}
