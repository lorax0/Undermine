using Undermine.Core;
using Undermine.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Undermine.Menu
{
    [RequireComponent(typeof(UIDocument))]
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private SettingsData settingsData;

        private VisualElement root;
        private Button muteButton;
        private SliderInt widthSlider;
        private SliderInt heightSlider;
        private SliderInt minesSlider;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;

            foreach (Difficulty preset in Difficulty.Presets)
                root.Q<Button>(preset.Name.ToLowerInvariant()).clicked += () => StartGame(preset);

            root.Q<Button>("mode-no-guess").clicked += () => SetMode(true);
            root.Q<Button>("mode-classic").clicked += () => SetMode(false);
            ShowMode();

            muteButton = root.Q<Button>("mute");
            SoundPlayer.BindMuteButton(muteButton);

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

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.mKey.wasPressedThisFrame) SoundPlayer.ToggleMute(muteButton);
        }

        public void StartGame(Difficulty difficulty)
        {
            settingsData.Difficulty = difficulty;
            SceneLoader.LoadScene(SceneLoader.Game);
        }

        private void SetMode(bool noGuess)
        {
            settingsData.NoGuess = noGuess;
            ShowMode();
        }

        private void ShowMode()
        {
            bool noGuess = settingsData.NoGuess;
            root.Q("mode-no-guess").EnableInClassList("selected", noGuess);
            root.Q("mode-classic").EnableInClassList("selected", !noGuess);
            root.Q<Label>("mode-info").text = noGuess
                ? "Every field can be cleared by logic alone"
                : "Fully random, sometimes you have to guess";

            foreach (Difficulty preset in Difficulty.Presets)
            {
                Button card = root.Q<Button>(preset.Name.ToLowerInvariant());
                card.Q<Label>(className: "card-info").text = $"{preset.Width} × {preset.Height} · {preset.Mines} kegs";
                float? best = BestTimes.Get(preset, noGuess);
                card.Q<Label>(className: "card-best").text = best.HasValue ? $"Best {TimeFormat.Clock(best.Value)}" : "No record yet";
            }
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
