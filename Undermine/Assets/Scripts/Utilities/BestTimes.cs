using Undermine.Core;
using UnityEngine;

namespace Undermine.Utilities
{
    public static class BestTimes
    {
        public static float? Get(Difficulty difficulty)
        {
            if (difficulty.IsCustom || !PlayerPrefs.HasKey(Key(difficulty))) return null;
            return PlayerPrefs.GetFloat(Key(difficulty));
        }

        public static bool Submit(Difficulty difficulty, float seconds)
        {
            if (difficulty.IsCustom) return false;

            float? best = Get(difficulty);
            if (best.HasValue && best.Value <= seconds) return false;

            PlayerPrefs.SetFloat(Key(difficulty), seconds);
            PlayerPrefs.Save();
            return true;
        }

        private static string Key(Difficulty difficulty) => $"best_time.{difficulty.Name}";
    }
}
