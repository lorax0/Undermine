using Undermine.Core;
using UnityEngine;

namespace Undermine.Utilities
{
    public static class BestTimes
    {
        public static float? Get(Difficulty difficulty, bool noGuess)
        {
            string key = Key(difficulty, noGuess);
            if (difficulty.IsCustom || !PlayerPrefs.HasKey(key)) return null;
            return PlayerPrefs.GetFloat(key);
        }

        public static bool Submit(Difficulty difficulty, bool noGuess, float seconds)
        {
            if (difficulty.IsCustom) return false;

            float? best = Get(difficulty, noGuess);
            if (best.HasValue && best.Value <= seconds) return false;

            PlayerPrefs.SetFloat(Key(difficulty, noGuess), seconds);
            PlayerPrefs.Save();
            return true;
        }

        private static string Key(Difficulty difficulty, bool noGuess) =>
            noGuess ? $"best_time.{difficulty.Name}.no_guess" : $"best_time.{difficulty.Name}";
    }
}
