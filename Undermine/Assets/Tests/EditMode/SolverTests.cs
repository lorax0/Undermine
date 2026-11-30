using NUnit.Framework;
using Undermine.Core;

namespace Undermine.Tests
{
    public class SolverTests
    {
        private static Coord C(int x, int y) => new Coord(x, y);

        [Test]
        public void SolvesBoardThatNeedsOnlySimpleRules()
        {
            Assert.IsTrue(Solver.IsSolvable(3, 3, new[] { C(0, 0) }, C(2, 2)));
        }

        [Test]
        public void SolvesBoardThatNeedsSubsetRule()
        {
            Assert.IsTrue(Solver.IsSolvable(3, 3, new[] { C(1, 0) }, C(0, 2)));
        }

        [Test]
        public void DetectsFiftyFifty()
        {
            Assert.IsFalse(Solver.IsSolvable(3, 1, new[] { C(0, 0) }, C(1, 0)));
        }

        [Test]
        public void UsesTheTotalMineCount()
        {
            Assert.IsTrue(Solver.IsSolvable(3, 1, new[] { C(0, 0), C(2, 0) }, C(1, 0)));
        }

        [Test]
        public void NeverDigsAMine()
        {
            for (int seed = 0; seed < 150; seed++)
            {
                var board = Difficulty.Siege.CreateBoard(seed);
                board.Reveal(C(8, 8));
                Solver.Solve(board);

                Assert.AreNotEqual(GameState.Lost, board.State, $"seed {seed}");
            }
        }

        [Test]
        public void NoGuessBoardsCanBeSolvedFromTheFirstDig()
        {
            foreach (Difficulty difficulty in Difficulty.Presets)
            for (int seed = 0; seed < 10; seed++)
            {
                var start = C(difficulty.Width / 2, difficulty.Height / 2);
                var board = difficulty.CreateBoard(seed, noGuess: true);
                board.Reveal(start);

                Assert.IsTrue(board.GuessFree, $"{difficulty.Name} seed {seed}");
                Assert.IsTrue(Solver.IsSolvable(board.Width, board.Height, board.MinePositions(), start));
                Assert.IsTrue(Solver.Solve(board));
            }
        }

        [Test]
        public void RegularBoardsDoNotClaimToBeGuessFree()
        {
            var board = Difficulty.Siege.CreateBoard(3);
            board.Reveal(C(8, 8));

            Assert.IsFalse(board.NoGuess);
            Assert.IsFalse(board.GuessFree);
        }
    }
}
