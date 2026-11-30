using System.Collections.Generic;
using System.Linq;

namespace Undermine.Core
{
    public static class Solver
    {
        private const int EndgameCells = 64;

        public static bool IsSolvable(int width, int height, IEnumerable<Coord> mines, Coord start)
        {
            var board = Board.WithMines(width, height, mines);
            board.Reveal(start);
            return Solve(board);
        }

        public static bool Solve(Board board)
        {
            var knownMines = new HashSet<Coord>();
            while (board.State == GameState.Playing)
            {
                var safe = new HashSet<Coord>();
                Deduce(board, knownMines, safe);
                if (safe.Count == 0) return false;

                foreach (Coord c in safe)
                {
                    board.Reveal(c);
                    if (board.State == GameState.Lost) return false;
                }
            }

            return board.State == GameState.Won;
        }

        private static void Deduce(Board board, HashSet<Coord> knownMines, HashSet<Coord> safe)
        {
            bool progress = true;
            while (progress && safe.Count == 0)
            {
                progress = false;
                List<Constraint> constraints = Constraints(board, knownMines);

                var unknown = new HashSet<Coord>(Hidden(board).Where(c => !knownMines.Contains(c)));
                var total = new Constraint(unknown, board.MineCount - knownMines.Count);
                progress |= Apply(total.Cells, total.Mines, knownMines, safe);
                if (unknown.Count <= EndgameCells) constraints.Add(total);

                foreach (Constraint c in constraints)
                    progress |= Apply(c.Cells, c.Mines, knownMines, safe);

                for (int i = 0; i < constraints.Count; i++)
                for (int j = 0; j < constraints.Count; j++)
                {
                    Constraint a = constraints[i], b = constraints[j];
                    if (i == j || a.Cells.Count >= b.Cells.Count || !a.Cells.IsSubsetOf(b.Cells)) continue;

                    var difference = new HashSet<Coord>(b.Cells);
                    difference.ExceptWith(a.Cells);
                    progress |= Apply(difference, b.Mines - a.Mines, knownMines, safe);
                }
            }
        }

        private static bool Apply(HashSet<Coord> cells, int mines, HashSet<Coord> knownMines, HashSet<Coord> safe)
        {
            var rest = new HashSet<Coord>();
            foreach (Coord c in cells)
            {
                if (knownMines.Contains(c)) mines--;
                else if (!safe.Contains(c)) rest.Add(c);
            }
            if (rest.Count == 0) return false;

            if (mines == 0)
            {
                safe.UnionWith(rest);
                return true;
            }

            if (mines == rest.Count)
            {
                knownMines.UnionWith(rest);
                return true;
            }

            return false;
        }

        private static List<Constraint> Constraints(Board board, HashSet<Coord> knownMines)
        {
            var result = new List<Constraint>();
            for (int x = 0; x < board.Width; x++)
            for (int y = 0; y < board.Height; y++)
            {
                var c = new Coord(x, y);
                if (board.GetState(c) != CellState.Revealed) continue;

                var cells = new HashSet<Coord>();
                int mines = board.AdjacentMines(c);
                foreach (Coord n in board.Neighbours(c))
                {
                    if (board.GetState(n) == CellState.Revealed) continue;
                    if (knownMines.Contains(n)) mines--;
                    else cells.Add(n);
                }

                if (cells.Count > 0) result.Add(new Constraint(cells, mines));
            }
            return result;
        }

        private static IEnumerable<Coord> Hidden(Board board)
        {
            for (int x = 0; x < board.Width; x++)
            for (int y = 0; y < board.Height; y++)
            {
                var c = new Coord(x, y);
                if (board.GetState(c) != CellState.Revealed) yield return c;
            }
        }

        private readonly struct Constraint
        {
            public readonly HashSet<Coord> Cells;
            public readonly int Mines;

            public Constraint(HashSet<Coord> cells, int mines)
            {
                Cells = cells;
                Mines = mines;
            }
        }
    }
}
