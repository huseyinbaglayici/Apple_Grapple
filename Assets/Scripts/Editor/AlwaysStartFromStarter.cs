using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Project.Editor
{
    [InitializeOnLoad]
    public static class AlwaysStartFromStarter
    {
        private const string StarterScenePath = "Assets/Scenes/Starter.unity";
        private const string TestRunnerScenePrefix = "InitTestScene";

        static AlwaysStartFromStarter() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;
            var isTestRun = SceneManager.GetActiveScene().name.StartsWith(TestRunnerScenePrefix);
            EditorSceneManager.playModeStartScene =
                isTestRun ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(StarterScenePath);
        }
    }
}
