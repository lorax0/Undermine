using System.Collections;
using NUnit.Framework;
using Undermine.Core;
using Undermine.Gameplay;
using Undermine.Menu;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Undermine.Tests
{
    public class GameFlowTests
    {
        [UnityTest]
        public IEnumerator MenuStartsGameAndFirstClickIsSafe()
        {
            SceneManager.LoadScene("MenuScene");
            yield return null;

            Object.FindFirstObjectByType<MenuController>().StartGame(Difficulty.Skirmish);
            yield return null;
            yield return null;

            Assert.AreEqual("GameScene", SceneManager.GetActiveScene().name);

            var game = Object.FindFirstObjectByType<GameManager>();
            Assert.AreEqual(81, Object.FindObjectsByType<Square>(FindObjectsSortMode.None).Length);

            game.Reveal(new Coord(4, 4));
            game.ToggleFlag(new Coord(0, 0));
            yield return null;

            Assert.AreNotEqual(GameState.Lost, game.Board.State);
            Assert.Greater(game.ElapsedTime, -1f);

            var hud = Object.FindFirstObjectByType<GameHud>().GetComponent<UIDocument>().rootVisualElement;
            int expected = game.Board.GetState(new Coord(0, 0)) == CellState.Flagged ? 9 : 10;
            Assert.AreEqual(expected.ToString(), hud.Q<Label>("mines-left").text);
            StringAssert.StartsWith("Skirmish", hud.Q<Label>("difficulty").text);
        }

        [UnityTest]
        public IEnumerator HoldingPlantsBannerInsteadOfDigging()
        {
            SceneManager.LoadScene("MenuScene");
            yield return null;
            Object.FindFirstObjectByType<MenuController>().StartGame(Difficulty.Skirmish);
            yield return null;
            yield return null;

            var game = Object.FindFirstObjectByType<GameManager>();
            Square square = null;
            foreach (var s in Object.FindObjectsByType<Square>(FindObjectsSortMode.None))
                if (s.Coord == new Coord(2, 2)) square = s;

            var press = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            square.OnPointerDown(press);
            yield return new WaitForSecondsRealtime(0.6f);
            square.OnPointerUp(press);
            square.OnPointerClick(press);
            yield return null;

            Assert.AreEqual(CellState.Flagged, game.Board.GetState(new Coord(2, 2)));
            Assert.AreEqual(GameState.Ready, game.Board.State);
        }

        [UnityTest]
        public IEnumerator LosingShowsResultPanel()
        {
            SceneManager.LoadScene("MenuScene");
            yield return null;
            Object.FindFirstObjectByType<MenuController>().StartGame(Difficulty.Skirmish);
            yield return null;
            yield return null;

            var game = Object.FindFirstObjectByType<GameManager>();
            game.Reveal(new Coord(4, 4));
            foreach (Coord mine in game.Board.MinePositions())
            {
                game.Reveal(mine);
                break;
            }

            var hud = Object.FindFirstObjectByType<GameHud>().GetComponent<UIDocument>().rootVisualElement;
            var overlay = hud.Q("overlay");
            float timeout = Time.realtimeSinceStartup + 5f;
            while (overlay.ClassListContains("hidden") && Time.realtimeSinceStartup < timeout)
                yield return null;

            Assert.AreEqual(GameState.Lost, game.Board.State);
            Assert.IsFalse(overlay.ClassListContains("hidden"));
            Assert.AreEqual("The powder blew!", hud.Q<Label>("result-title").text);
        }
    }
}
