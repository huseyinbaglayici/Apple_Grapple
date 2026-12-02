using Project.Game.Controllers.Map;
using Project.Game.Models;
using UnityEditor;
using UnityEngine;

namespace Project.Editor.Level
{
    [CustomEditor(typeof(LevelDataConfig))]
    public sealed class LevelDataConfigEditor : UnityEditor.Editor
    {
        private const string MapField = "_map";
        private const string PlayerField = "_player";
        private const string EnemiesField = "_enemies";
        private const string PlacedBubblesPath = "_swordBubbles." + nameof(LevelDataConfig.SwordBubbleSettings.PlacedClusters);
        private const string UseSpawnPoint = nameof(LevelDataConfig.PlayerSpawn.UseSpawnPoint);
        private const string SpawnPoint = nameof(LevelDataConfig.PlayerSpawn.SpawnPoint);
        private const string Profile = nameof(LevelDataConfig.PlayerSpawn.Profile);
        private const float PickButtonWidth = 110f;
        private const float ClearButtonWidth = 50f;
        private const float HandleSize = 0.12f;

        private static readonly Color Sand = new(0.85f, 0.68f, 0.38f, 0.35f);
        private static readonly Color Fence = new(0.45f, 0.28f, 0.12f, 1f);
        private static readonly Color PlayerColor = new(0.3f, 1f, 0.4f, 1f);
        private static readonly Color EnemyColor = new(1f, 0.35f, 0.3f, 1f);
        private static readonly Color BubbleColor = new(0.35f, 0.75f, 1f, 1f);

        [System.NonSerialized] private string _picking;
        [System.NonSerialized] private bool _addingBubbles;

        private void OnEnable() => SceneView.duringSceneGui += DrawInSceneView;

        private void OnDisable() => SceneView.duringSceneGui -= DrawInSceneView;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            serializedObject.Update();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Spawn points", EditorStyles.boldLabel);
            SpawnRow(serializedObject.FindProperty(PlayerField));
            var enemies = serializedObject.FindProperty(EnemiesField);
            for (var i = 0; i < enemies.arraySize; i++) SpawnRow(enemies.GetArrayElementAtIndex(i));
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Placed sword bubbles", EditorStyles.boldLabel);
            if (GUILayout.Button(_addingBubbles ? "Click in Scene to add, Esc to stop" : "Add in Scene"))
            {
                _addingBubbles = !_addingBubbles;
                _picking = null;
            }
            serializedObject.ApplyModifiedProperties();
        }

        private void SpawnRow(SerializedProperty spawn)
        {
            var use = spawn.FindPropertyRelative(UseSpawnPoint);
            using var row = new EditorGUILayout.HorizontalScope();
            EditorGUILayout.LabelField(SpawnLabel(spawn),
                use.boolValue ? spawn.FindPropertyRelative(SpawnPoint).vector2Value.ToString("0.0") : "automatic");
            var picking = _picking == spawn.propertyPath;
            if (GUILayout.Button(picking ? "Click in Scene..." : "Pick", GUILayout.Width(PickButtonWidth)))
            {
                _picking = picking ? null : spawn.propertyPath;
                _addingBubbles = false;
            }
            using (new EditorGUI.DisabledScope(!use.boolValue))
                if (GUILayout.Button("Clear", GUILayout.Width(ClearButtonWidth)))
                    use.boolValue = false;
        }

        private void DrawInSceneView(SceneView view)
        {
            serializedObject.Update();
            DrawMap();
            DrawPoint(serializedObject.FindProperty(PlayerField), PlayerColor);
            var enemies = serializedObject.FindProperty(EnemiesField);
            for (var i = 0; i < enemies.arraySize; i++) DrawPoint(enemies.GetArrayElementAtIndex(i), EnemyColor);
            var bubbles = serializedObject.FindProperty(PlacedBubblesPath);
            for (var i = 0; i < bubbles.arraySize; i++) DrawBubbles(bubbles.GetArrayElementAtIndex(i));
            if (_picking != null) PlaceWithClick(serializedObject.FindProperty(_picking));
            else if (_addingBubbles) AddBubblesWithClick(bubbles);
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawMap()
        {
            var map = serializedObject.FindProperty(MapField);
            var size = new Vector2(map.FindPropertyRelative(nameof(LevelDataConfig.MapSettings.WidthInCells)).intValue,
                map.FindPropertyRelative(nameof(LevelDataConfig.MapSettings.HeightInCells)).intValue) * MapController.CellSize;
            Handles.DrawSolidRectangleWithOutline(new Rect(-size * 0.5f, size), Sand, Fence);
        }

        private static void DrawPoint(SerializedProperty spawn, Color color)
        {
            if (!spawn.FindPropertyRelative(UseSpawnPoint).boolValue) return;
            var point = spawn.FindPropertyRelative(SpawnPoint);
            var position = (Vector3)point.vector2Value;
            Handles.color = color;
            var moved = Handles.FreeMoveHandle(position, HandleUtility.GetHandleSize(position) * HandleSize, Vector3.zero,
                Handles.DotHandleCap);
            if (moved != position) point.vector2Value = moved;
            Handles.Label(position + Vector3.up, SpawnLabel(spawn), EditorStyles.boldLabel);
        }

        private static void DrawBubbles(SerializedProperty cluster)
        {
            var point = cluster.FindPropertyRelative(nameof(LevelDataConfig.PlacedCluster.Point));
            var count = cluster.FindPropertyRelative(nameof(LevelDataConfig.PlacedCluster.Count)).intValue;
            var position = (Vector3)point.vector2Value;
            Handles.color = BubbleColor;
            var moved = Handles.FreeMoveHandle(position, HandleUtility.GetHandleSize(position) * HandleSize, Vector3.zero,
                Handles.DotHandleCap);
            if (moved != position) point.vector2Value = moved;
            Handles.Label(position + Vector3.up, count == 1 ? "1 sword" : $"{count} swords", EditorStyles.boldLabel);
        }

        private void AddBubblesWithClick(SerializedProperty bubbles)
        {
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            var current = Event.current;
            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
            {
                _addingBubbles = false;
                current.Use();
                Repaint();
                return;
            }
            if (current.type != EventType.MouseDown || current.button != 0) return;

            bubbles.InsertArrayElementAtIndex(bubbles.arraySize);
            var cluster = bubbles.GetArrayElementAtIndex(bubbles.arraySize - 1);
            cluster.FindPropertyRelative(nameof(LevelDataConfig.PlacedCluster.Point)).vector2Value =
                MapPointUnder(current.mousePosition);
            // A new element copies the previous one, or is zeroed when it's the first.
            var count = cluster.FindPropertyRelative(nameof(LevelDataConfig.PlacedCluster.Count));
            count.intValue = Mathf.Max(1, count.intValue);
            current.Use();
            Repaint();
        }

        private void PlaceWithClick(SerializedProperty spawn)
        {
            if (spawn == null)
            {
                _picking = null; // enemy list changed under us
                return;
            }

            // Keeps the click from selecting scene objects.
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            var current = Event.current;
            var click = current.type == EventType.MouseDown && current.button == 0;
            var cancel = current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape;
            if (!click && !cancel) return;

            if (click)
            {
                spawn.FindPropertyRelative(SpawnPoint).vector2Value =
                    MapPointUnder(current.mousePosition);
                spawn.FindPropertyRelative(UseSpawnPoint).boolValue = true;
            }

            _picking = null;
            current.Use();
            Repaint();
        }

        // A ray's origin is the clicked point only in a 2D Scene view; the map plane works in both.
        private static Vector2 MapPointUnder(Vector2 mousePosition)
        {
            var ray = HandleUtility.GUIPointToWorldRay(mousePosition);
            new Plane(Vector3.forward, Vector3.zero).Raycast(ray, out var distance);
            return ray.GetPoint(distance);
        }

        private static string SpawnLabel(SerializedProperty spawn)
        {
            var profile = spawn.FindPropertyRelative(Profile).objectReferenceValue as UnitProfileConfig;
            return profile != null ? profile.Nickname : spawn.displayName;
        }
    }
}
