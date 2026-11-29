namespace Project.Game.Helpers
{
    public static class SceneNames
    {
        public const string Menu = "Menu";
        public const string Gameplay = "Gameplay";

        public static bool IsContent(string sceneName) => sceneName == Menu || sceneName == Gameplay;
    }
}
