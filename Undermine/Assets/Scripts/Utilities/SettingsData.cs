using Undermine.Core;
using UnityEngine;

namespace Undermine.Utilities
{
    [CreateAssetMenu(fileName = "SettingsData", menuName = "Undermine/Settings Data")]
    public class SettingsData : ScriptableObject
    {
        private const string NoGuessKey = "no_guess";

        public Difficulty Difficulty { get; set; } = Difficulty.Siege;

        public bool NoGuess
        {
            get => PlayerPrefs.GetInt(NoGuessKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(NoGuessKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
