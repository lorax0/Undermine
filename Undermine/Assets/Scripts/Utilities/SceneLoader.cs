using UnityEngine.SceneManagement;

namespace Undermine.Utilities
{
    public static class SceneLoader
    {
        public const string Menu = "MenuScene";
        public const string Game = "GameScene";

        public static void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

        public static void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
