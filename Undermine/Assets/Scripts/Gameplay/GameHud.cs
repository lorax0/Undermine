using Undermine.Core;
using Undermine.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Undermine.Gameplay
{
    [RequireComponent(typeof(UIDocument))]
    public class GameHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [SerializeField] private GameManager gameManager;

        private Label minesLabel;
        private Label timeLabel;
        private Label bestLabel;
        private VisualElement overlay;
        private Button muteButton;

        private void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            minesLabel = root.Q<Label>("mines-left");
            timeLabel = root.Q<Label>("time");
            bestLabel = root.Q<Label>("best-time");
            overlay = root.Q("overlay");

            root.Q<Label>("difficulty").text = gameManager.NoGuess
                ? $"{gameManager.Difficulty.Name} · No guessing"
                : gameManager.Difficulty.Name;
            root.Q("best").EnableInClassList(HiddenClass, gameManager.Difficulty.IsCustom);
            ShowBest(BestTimes.Get(gameManager.Difficulty, gameManager.NoGuess));
            muteButton = root.Q<Button>("mute");
            SoundPlayer.BindMuteButton(muteButton);
            root.Q<Button>("restart").clicked += gameManager.Restart;
            root.Q<Button>("menu").clicked += gameManager.LoadMenu;
            root.Q<Button>("play-again").clicked += gameManager.Restart;
            root.Q<Button>("back-to-menu").clicked += gameManager.LoadMenu;

            SoundPlayer.AddClickSounds(root);
            overlay.AddToClassList(HiddenClass);
            gameManager.GameEnded += ShowResult;
        }

        private void OnDestroy() => gameManager.GameEnded -= ShowResult;

        private void Update()
        {
            HandleShortcuts();

            Board board = gameManager.Board;
            minesLabel.text = (board.State == GameState.Won ? 0 : board.MinesLeft).ToString();
            timeLabel.text = TimeFormat.Clock(gameManager.ElapsedTime);
        }

        private void ShowResult(GameResult result)
        {
            VisualElement panel = overlay.Q("end-panel");
            panel.EnableInClassList("won", result.Won);
            panel.EnableInClassList("lost", !result.Won);

            overlay.Q<Label>("result-title").text = result.Won ? "Victory!" : "The powder blew!";
            overlay.Q<Label>("result-message").text = result.Won
                ? "The field is clear. The siege can begin."
                : "A sapper's first mistake is usually the last.";
            overlay.Q<Label>("result-time").text = TimeFormat.Clock(result.Time);

            overlay.Q<Label>("result-best").text = FormatBest(result.BestTime);
            overlay.Q("new-record").EnableInClassList(HiddenClass, !result.NewRecord);
            overlay.Q("best-row").EnableInClassList(HiddenClass, gameManager.Difficulty.IsCustom);

            ShowBest(result.BestTime);
            overlay.RemoveFromClassList(HiddenClass);
        }

        private void HandleShortcuts()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.rKey.wasPressedThisFrame) gameManager.Restart();
            else if (keyboard.escapeKey.wasPressedThisFrame) gameManager.LoadMenu();
            else if (keyboard.mKey.wasPressedThisFrame) SoundPlayer.ToggleMute(muteButton);
        }

        private void ShowBest(float? best) => bestLabel.text = FormatBest(best);

        private static string FormatBest(float? best) => best.HasValue ? TimeFormat.Clock(best.Value) : "--:--";
    }
}
