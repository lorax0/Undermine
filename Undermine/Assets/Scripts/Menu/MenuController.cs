using Undermine.Core;
using Undermine.Utilities;
using UnityEngine;
using UnityEngine.UIElements;

namespace Undermine.Menu
{
    [RequireComponent(typeof(UIDocument))]
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private SettingsData settingsData;

        private SliderInt widthSlider;
        private SliderInt heightSlider;
        private SliderInt minesSlider;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;

            foreach (Difficulty preset in Difficulty.Presets)
                BindPreset(root.Q<Button>(preset.Name.ToLowerInvariant()), preset);

            widthSlider = root.Q<SliderInt>("width");
            heightSlider = root.Q<SliderInt>("height");
            minesSlider = root.Q<SliderInt>("mines");
            SetupSlider(widthSlider, Difficulty.MinSize, Difficulty.MaxSize);
            SetupSlider(heightSlider, Difficulty.MinSize, Difficulty.MaxSize);

            Difficulty last = settingsData.Difficulty;
            widthSlider.SetValueWithoutNotify(last.Width);
            heightSlider.SetValueWithoutNotify(last.Height);
            UpdateMinesRange();
            minesSlider.SetValueWithoutNotify(Mathf.Min(last.Mines, minesSlider.highValue));

            widthSlider.RegisterValueChangedCallback(_ => UpdateMinesRange());
            heightSlider.RegisterValueChangedCallback(_ => UpdateMinesRange());
            root.Q<Button>("start-custom").clicked += StartCustom;
            SoundPlayer.AddClickSounds(root);
        }

        public void StartGame(Difficulty difficulty)
        {
            settingsData.Difficulty = difficulty;
            SceneLoader.LoadScene(SceneLoader.Game);
        }

        private void BindPreset(Button card, Difficulty preset)
        {
            card.Q<Label>(className: "card-info").text = $"{preset.Width} × {preset.Height} · {preset.Mines} kegs";
            float? best = BestTimes.Get(preset);
            card.Q<Label>(className: "card-best").text = best.HasValue ? $"Best {TimeFormat.Clock(best.Value)}" : "No record yet";
            card.clicked += () => StartGame(preset);
        }

        private void StartCustom() =>
            StartGame(Difficulty.Custom(widthSlider.value, heightSlider.value, minesSlider.value));

        private void UpdateMinesRange()
        {
            int max = Difficulty.MaxMines(widthSlider.value, heightSlider.value);
            SetupSlider(minesSlider, 1, max);
            if (minesSlider.value > max) minesSlider.value = max;
        }

        private static void SetupSlider(SliderInt slider, int min, int max)
        {
            slider.lowValue = min;
            slider.highValue = max;
        }
    }
}
