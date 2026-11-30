using Project.Game.Controllers.AI;
using UnityEditor;
using UnityEngine;

namespace Project.Editor.AI
{
    public static class UnitAIGizmoDrawer
    {
        private const float MoveDirectionLength = 2f;
        private const float LabelOffset = 1.4f;
        private const int LabelFontSize = 14;

        private static GUIStyle _labelStyle;

        private static GUIStyle LabelStyle => _labelStyle ??= new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = LabelFontSize,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected)]
        private static void Draw(UnitAIController ai, GizmoType type)
        {
            if (!Application.isPlaying || !ai.enabled) return;
            var brain = ai.Brain;
            if (brain == null) return;
            var blackboard = brain.Blackboard;

            var from = (Vector3)blackboard.Position;
            DrawOpponent(blackboard, from);
            DrawBubble(blackboard, from);
            DrawMoveDirection(blackboard, from);
            DrawLabel(brain, from);
        }

        private static void DrawOpponent(UnitAIBlackboard blackboard, Vector3 from)
        {
            if (blackboard.NearestOpponent == null) return;
            Gizmos.color = blackboard.SwordCount >= blackboard.NearestOpponentSwordCount ? Color.green : Color.red;
            Gizmos.DrawLine(from, blackboard.NearestOpponent.transform.position);
        }

        private static void DrawBubble(UnitAIBlackboard blackboard, Vector3 from)
        {
            if (blackboard.NearestFreeBubble == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(from, blackboard.NearestFreeBubble.transform.position);
        }

        private static void DrawMoveDirection(UnitAIBlackboard blackboard, Vector3 from)
        {
            if (blackboard.MoveDirection == Vector2.zero) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(from, (Vector3)blackboard.MoveDirection * MoveDirectionLength);
        }

        private static void DrawLabel(UnitAIBrain brain, Vector3 from)
        {
            var blackboard = brain.Blackboard;
            var distance = blackboard.NearestOpponent != null ? $" | {blackboard.NearestOpponentDistance:F1}u" : "";
            var text = $"{brain.State} | swords {blackboard.SwordCount} vs {blackboard.NearestOpponentSwordCount}{distance}";
            Handles.Label(from + Vector3.down * LabelOffset, text, LabelStyle);
        }
    }
}
