using Project.Game.Controllers;
using Project.Game.Helpers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Project.Editor
{
    [InitializeOnLoad]
    public static class AlwaysStartFromStarter
    {
        private const string MenuPath = "Tools/Project/Always Start From Starter";
        private const string PrefKey = "Project.AlwaysStartFromStarter";
        private const string StarterScenePath = "Assets/Scenes/Starter.unity";
        private const string TestRunnerScenePrefix = "InitTestScene";

        static AlwaysStartFromStarter()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.delayCall += Apply;
        }

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        private static void Apply()
        {
            var starter = AssetDatabase.LoadAssetAtPath<SceneAsset>(StarterScenePath);
            EditorSceneManager.playModeStartScene = Enabled ? starter : null;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;
            var active = SceneManager.GetActiveScene().name;
            // PlayMode tests run from the Test Runner's own scene; forcing Starter would replace it.
            if (active.StartsWith(TestRunnerScenePrefix))
            {
                EditorSceneManager.playModeStartScene = null;
                return;
            }
            Apply();
            if (Enabled && SceneNames.IsContent(active))
                SessionState.SetString(BootSceneController.EditorStartSceneKey, active);
            else
                SessionState.EraseString(BootSceneController.EditorStartSceneKey);
        }
    }
}
