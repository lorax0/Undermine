using Undermine.Core;
using UnityEngine;

namespace Undermine.Utilities
{
    [CreateAssetMenu(fileName = "SettingsData", menuName = "Undermine/Settings Data")]
    public class SettingsData : ScriptableObject
    {
        public Difficulty Difficulty { get; set; } = Difficulty.Siege;
    }
}
