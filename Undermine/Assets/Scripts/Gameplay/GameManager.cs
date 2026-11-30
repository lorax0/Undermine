using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Undermine.Core;
using Undermine.Utilities;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Undermine.Gameplay
{
    public class GameManager : MonoBehaviour
    {
        public event Action<GameResult> GameEnded;

        [SerializeField] private SettingsData settingsData;
        [SerializeField] private Square squarePrefab;
        [SerializeField] private Transform squaresPooler;
        [SerializeField] private float cameraMargin = 0.6f;
        [SerializeField, Range(0f, 0.3f)] private float topBarFraction = 0.12f;
        [SerializeField] private float explosionInterval = 0.04f;
        [SerializeField] private Sprite backdropSprite;
        [SerializeField] private Color backdropTint = new Color(0.32f, 0.27f, 0.25f);

        public Board Board { get; private set; }
        public Difficulty Difficulty { get; private set; }
        public bool NoGuess { get; private set; }
        public float ElapsedTime { get; private set; }

        private Square[,] squares;

        private void Awake()
        {
            Difficulty = settingsData.Difficulty;
            NoGuess = settingsData.NoGuess;
            Board = Difficulty.CreateBoard(noGuess: NoGuess);
        }

        private void Start()
        {
            CreateSquares();
            FitCamera();
        }

        private void Update()
        {
            if (Board.State == GameState.Playing) ElapsedTime += Time.deltaTime;
        }

        public void Restart() => SceneLoader.Reload();

        public void LoadMenu() => SceneLoader.LoadScene(SceneLoader.Menu);

        public void Reveal(Coord coord)
        {
            if (Board.GetState(coord) == CellState.Revealed)
                Apply(Board.Chord(coord));
            else
                Apply(Board.Reveal(coord));
        }

        public void Chord(Coord coord) => Apply(Board.Chord(coord));

        public void ToggleFlag(Coord coord)
        {
            if (!Board.ToggleFlag(coord)) return;

            bool flagged = Board.GetState(coord) == CellState.Flagged;
            if (flagged)
                squares[coord.X, coord.Y].ShowFlag();
            else
                squares[coord.X, coord.Y].ShowHidden();
            SoundPlayer.Play(Sound.Flag, flagged ? 1f : 0.8f);
        }

        private void CreateSquares()
        {
            squares = new Square[Board.Width, Board.Height];
            for (int x = 0; x < Board.Width; x++)
            for (int y = 0; y < Board.Height; y++)
            {
                Square square = Instantiate(squarePrefab, new Vector3(x, y), Quaternion.identity, squaresPooler);
                square.Init(new Coord(x, y));
                square.Revealed += s => Reveal(s.Coord);
                square.Chorded += s => Chord(s.Coord);
                square.Flagged += s => ToggleFlag(s.Coord);
                squares[x, y] = square;
            }
        }

        private void FitCamera()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            float usable = 1f - topBarFraction;
            float byHeight = (Board.Height + cameraMargin * 2) / (2f * usable);
            float byWidth = (Board.Width + cameraMargin * 2) / (2f * cam.aspect);
            cam.orthographicSize = Mathf.Max(byHeight, byWidth);

            float centerY = (Board.Height - 1) / 2f + cam.orthographicSize * topBarFraction;
            cam.transform.position = new Vector3((Board.Width - 1) / 2f, centerY, cam.transform.position.z);
            CreateBackdrop(cam);
        }

        private void CreateBackdrop(Camera cam)
        {
            if (backdropSprite == null) return;

            var backdrop = new GameObject("Backdrop").AddComponent<SpriteRenderer>();
            backdrop.sprite = backdropSprite;
            backdrop.color = backdropTint;
            backdrop.sortingOrder = -10;

            float height = cam.orthographicSize * 2f;
            Vector3 size = backdropSprite.bounds.size;
            float scale = Mathf.Max(height * cam.aspect / size.x, height / size.y);
            backdrop.transform.localScale = Vector3.one * scale;
            backdrop.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 5f);
        }

        private void Apply(IReadOnlyList<Coord> revealed)
        {
            foreach (Coord c in revealed)
            {
                if (!Board.IsMine(c))
                    squares[c.X, c.Y].ShowNumber(Board.AdjacentMines(c));
            }

            if (Board.State == GameState.Lost) Lose();
            else if (Board.State == GameState.Won) Win();
            else if (revealed.Count > 0) SoundPlayer.Play(Sound.Dig, Random.Range(0.9f, 1.1f));
        }

        private void Win()
        {
            foreach (Coord mine in Board.MinePositions())
                squares[mine.X, mine.Y].ShowFlag();

            float? previousBest = BestTimes.Get(Difficulty, NoGuess);
            bool record = BestTimes.Submit(Difficulty, NoGuess, ElapsedTime);
            SoundPlayer.Play(Sound.Victory);
            GameEnded?.Invoke(new GameResult(true, ElapsedTime, record ? ElapsedTime : previousBest, record));
        }

        private void Lose()
        {
            for (int x = 0; x < Board.Width; x++)
            for (int y = 0; y < Board.Height; y++)
            {
                var c = new Coord(x, y);
                if (Board.GetState(c) == CellState.Flagged && !Board.IsMine(c))
                    squares[x, y].ShowWrongFlag();
            }

            SoundPlayer.Play(Sound.Explosion);
            StartCoroutine(ExplodeMines());
        }

        private IEnumerator ExplodeMines()
        {
            Coord first = Board.ExplodedCell.GetValueOrDefault();
            float delay = squares[first.X, first.Y].Explode(true);
            yield return new WaitForSeconds(Mathf.Min(delay, 0.5f));

            IEnumerable<Coord> rest = Board.MinePositions()
                .Where(c => c != first && Board.GetState(c) != CellState.Flagged)
                .OrderBy(_ => Random.value);

            foreach (Coord mine in rest)
            {
                squares[mine.X, mine.Y].ShowKeg();
                yield return new WaitForSeconds(explosionInterval);
            }

            yield return new WaitForSeconds(0.4f);
            SoundPlayer.Play(Sound.Defeat);
            GameEnded?.Invoke(new GameResult(false, ElapsedTime, BestTimes.Get(Difficulty, NoGuess), false));
        }
    }
}
