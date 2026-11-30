using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Undermine.Core
{
    public class Board
    {
        public int Width { get; }
        public int Height { get; }
        public int MineCount { get; }
        public bool NoGuess { get; }
        public bool GuessFree { get; private set; }
        public GameState State { get; private set; } = GameState.Ready;
        public int FlagCount { get; private set; }
        public int MinesLeft => MineCount - FlagCount;
        public Coord? ExplodedCell { get; private set; }

        private readonly bool[,] mines;
        private readonly int[,] adjacent;
        private readonly CellState[,] states;
        private readonly Random random;
        private int hiddenSafeCells;

        private static readonly TimeSpan NoGuessBudget = TimeSpan.FromSeconds(1.5);

        public Board(int width, int height, int mineCount, int? seed = null, bool noGuess = false)
        {
            if (width < 1 || height < 1)
                throw new ArgumentOutOfRangeException(nameof(width), "Board must be at least 1x1");
            if (mineCount < 0 || mineCount >= width * height)
                throw new ArgumentOutOfRangeException(nameof(mineCount));

            Width = width;
            Height = height;
            MineCount = mineCount;
            NoGuess = noGuess;
            mines = new bool[width, height];
            adjacent = new int[width, height];
            states = new CellState[width, height];
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            hiddenSafeCells = width * height - mineCount;
        }

        public static Board WithMines(int width, int height, IEnumerable<Coord> minePositions)
        {
            var positions = new HashSet<Coord>(minePositions);
            var board = new Board(width, height, positions.Count);
            foreach (var mine in positions)
                board.mines[mine.X, mine.Y] = true;
            board.CountAdjacent();
            board.State = GameState.Playing;
            return board;
        }

        public bool IsInside(Coord c) => c.X >= 0 && c.Y >= 0 && c.X < Width && c.Y < Height;
        public bool IsMine(Coord c) => mines[c.X, c.Y];
        public int AdjacentMines(Coord c) => adjacent[c.X, c.Y];
        public CellState GetState(Coord c) => states[c.X, c.Y];
        public bool IsFinished => State == GameState.Won || State == GameState.Lost;

        public IEnumerable<Coord> Neighbours(Coord c)
        {
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                var n = new Coord(c.X + dx, c.Y + dy);
                if (IsInside(n)) yield return n;
            }
        }

        public IEnumerable<Coord> MinePositions()
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                if (mines[x, y]) yield return new Coord(x, y);
        }

        public IReadOnlyList<Coord> Reveal(Coord c)
        {
            var revealed = new List<Coord>();
            if (IsFinished || !IsInside(c) || GetState(c) != CellState.Hidden)
                return revealed;

            if (State == GameState.Ready)
            {
                PlaceMines(c);
                State = GameState.Playing;
            }

            if (IsMine(c))
            {
                states[c.X, c.Y] = CellState.Revealed;
                revealed.Add(c);
                ExplodedCell = c;
                State = GameState.Lost;
                return revealed;
            }

            FloodReveal(c, revealed);
            if (hiddenSafeCells == 0)
                State = GameState.Won;
            return revealed;
        }

        public IReadOnlyList<Coord> Chord(Coord c)
        {
            var revealed = new List<Coord>();
            if (State != GameState.Playing || !IsInside(c) || GetState(c) != CellState.Revealed)
                return revealed;

            int flags = 0;
            foreach (var n in Neighbours(c))
                if (GetState(n) == CellState.Flagged) flags++;
            if (flags != AdjacentMines(c))
                return revealed;

            foreach (var n in Neighbours(c))
            {
                if (GetState(n) != CellState.Hidden) continue;
                revealed.AddRange(Reveal(n));
                if (State == GameState.Lost) break;
            }
            return revealed;
        }

        public bool ToggleFlag(Coord c)
        {
            if (IsFinished || !IsInside(c)) return false;

            switch (GetState(c))
            {
                case CellState.Hidden:
                    states[c.X, c.Y] = CellState.Flagged;
                    FlagCount++;
                    return true;
                case CellState.Flagged:
                    states[c.X, c.Y] = CellState.Hidden;
                    FlagCount--;
                    return true;
                default:
                    return false;
            }
        }

        private void FloodReveal(Coord start, List<Coord> revealed)
        {
            var queue = new Queue<Coord>();
            queue.Enqueue(start);
            states[start.X, start.Y] = CellState.Revealed;

            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                revealed.Add(c);
                hiddenSafeCells--;
                if (AdjacentMines(c) != 0) continue;

                foreach (var n in Neighbours(c))
                {
                    if (GetState(n) != CellState.Hidden || IsMine(n)) continue;
                    states[n.X, n.Y] = CellState.Revealed;
                    queue.Enqueue(n);
                }
            }
        }

        private void PlaceMines(Coord firstClick)
        {
            var excluded = new HashSet<Coord>(Neighbours(firstClick)) { firstClick };
            if (Width * Height - excluded.Count < MineCount)
                excluded = new HashSet<Coord> { firstClick };

            var candidates = new List<Coord>();
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                var c = new Coord(x, y);
                if (!excluded.Contains(c)) candidates.Add(c);
            }

            List<Coord> layout = RandomLayout(candidates);
            if (NoGuess)
            {
                var timer = Stopwatch.StartNew();
                GuessFree = Solver.IsSolvable(Width, Height, layout, firstClick);
                while (!GuessFree && timer.Elapsed < NoGuessBudget)
                {
                    layout = RandomLayout(candidates);
                    GuessFree = Solver.IsSolvable(Width, Height, layout, firstClick);
                }
            }

            foreach (Coord mine in layout)
                mines[mine.X, mine.Y] = true;
            CountAdjacent();
        }

        private List<Coord> RandomLayout(List<Coord> candidates)
        {
            for (int i = 0; i < MineCount; i++)
            {
                int j = random.Next(i, candidates.Count);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }
            return candidates.GetRange(0, MineCount);
        }

        private void CountAdjacent()
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                if (!mines[x, y]) continue;
                foreach (var n in Neighbours(new Coord(x, y)))
                    adjacent[n.X, n.Y]++;
            }
        }
    }
}
