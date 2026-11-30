using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Undermine.Core;
using Undermine.Gameplay;
using Undermine.Menu;
using UnityEngine;

namespace Undermine.Capture
{
    public class CaptureTour : MonoBehaviour
    {
        private string directory;
        private int frame;
        private bool recording;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-capture");
            if (i < 0 || i + 1 >= args.Length) return;

            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            var go = new GameObject("CaptureTour");
            DontDestroyOnLoad(go);
            go.AddComponent<CaptureTour>().directory = args[i + 1];
        }

        private IEnumerator Start()
        {
            Directory.CreateDirectory(Path.Combine(directory, "frames"));
            yield return new WaitForSeconds(1.5f);
            yield return Shot("menu");
            StartCoroutine(Record());
            yield return new WaitForSeconds(1.5f);

            FindFirstObjectByType<MenuController>().StartGame(Difficulty.Siege);
            yield return new WaitForSeconds(1f);
            var game = FindFirstObjectByType<GameManager>();
            yield return Shot("start");

            game.Reveal(new Coord(7, 8));
            yield return new WaitForSeconds(0.6f);
            yield return AutoPlay(game, 26);
            yield return Shot("playing");

            Coord mine = game.Board.MinePositions().First(c => game.Board.GetState(c) == CellState.Hidden);
            yield return EndOf(game, () => game.Reveal(mine));
            yield return new WaitForSeconds(1.5f);
            recording = false;
            yield return Shot("defeat");

            game.Restart();
            yield return new WaitForSeconds(1f);
            game = FindFirstObjectByType<GameManager>();
            game.Reveal(new Coord(7, 8));
            yield return new WaitForSeconds(3.2f);
            var board = game.Board;
            yield return EndOf(game, () =>
            {
                foreach (Coord c in AllCells(board).Where(c => !board.IsMine(c)).ToList())
                    game.Reveal(c);
            });
            yield return new WaitForSeconds(1f);
            yield return Shot("victory");

            Application.Quit();
        }

        private IEnumerator Record()
        {
            recording = true;
            while (recording)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(directory, "frames", $"{frame++:0000}.png"));
                yield return new WaitForSeconds(0.1f);
            }
        }

        private IEnumerator AutoPlay(GameManager game, int moves)
        {
            Board board = game.Board;
            for (int i = 0; i < moves && board.State == GameState.Playing; i++)
            {
                Coord? next = AllCells(board)
                    .Where(c => board.GetState(c) == CellState.Hidden)
                    .Where(c => board.Neighbours(c).Any(n => board.GetState(n) == CellState.Revealed))
                    .OrderBy(c => c.X + c.Y * 0.5f)
                    .Cast<Coord?>()
                    .FirstOrDefault();
                if (next == null) break;

                if (board.IsMine(next.Value)) game.ToggleFlag(next.Value);
                else game.Reveal(next.Value);
                yield return new WaitForSeconds(0.3f);
            }
        }

        private static IEnumerator EndOf(GameManager game, Action action)
        {
            bool ended = false;
            game.GameEnded += _ => ended = true;
            action();
            float timeout = Time.realtimeSinceStartup + 15f;
            while (!ended && Time.realtimeSinceStartup < timeout)
                yield return null;
        }

        private static IEnumerable<Coord> AllCells(Board board)
        {
            for (int y = board.Height - 1; y >= 0; y--)
            for (int x = 0; x < board.Width; x++)
                yield return new Coord(x, y);
        }

        private IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(directory, $"{name}.png"));
            yield return null;
        }
    }
}
