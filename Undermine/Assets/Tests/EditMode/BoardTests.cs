using System.Linq;
using NUnit.Framework;
using Undermine.Core;

namespace Undermine.Tests
{
    public class BoardTests
    {
        private static Coord C(int x, int y) => new Coord(x, y);

        [Test]
        public void FirstRevealNeverHitsMineOrNeighbours()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var board = new Board(9, 9, 10, seed);
                board.Reveal(C(4, 4));

                Assert.AreNotEqual(GameState.Lost, board.State, $"seed {seed}");
                Assert.AreEqual(0, board.AdjacentMines(C(4, 4)), $"seed {seed}");
                Assert.AreEqual(10, board.MinePositions().Count());
            }
        }

        [Test]
        public void FirstRevealIsSafeEvenWhenNeighboursCannotBeExcluded()
        {
            var board = new Board(3, 3, 8, 1);
            board.Reveal(C(1, 1));

            Assert.AreEqual(GameState.Won, board.State);
            Assert.IsFalse(board.IsMine(C(1, 1)));
        }

        [Test]
        public void SameSeedGivesSameLayout()
        {
            var a = new Board(16, 16, 40, 42);
            var b = new Board(16, 16, 40, 42);
            a.Reveal(C(0, 0));
            b.Reveal(C(0, 0));

            CollectionAssert.AreEquivalent(a.MinePositions(), b.MinePositions());
        }

        [Test]
        public void AdjacentCountsAreCorrect()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0), C(2, 2) });

            Assert.AreEqual(1, board.AdjacentMines(C(1, 0)));
            Assert.AreEqual(2, board.AdjacentMines(C(1, 1)));
            Assert.AreEqual(0, board.AdjacentMines(C(2, 0)));
            Assert.AreEqual(1, board.AdjacentMines(C(2, 1)));
        }

        [Test]
        public void RevealingZeroFloodsUntilNumbers()
        {
            var board = Board.WithMines(5, 5, new[] { C(4, 4) });
            var revealed = board.Reveal(C(0, 0));

            Assert.AreEqual(24, revealed.Count);
            Assert.AreEqual(CellState.Hidden, board.GetState(C(4, 4)));
            Assert.AreEqual(GameState.Won, board.State);
        }

        [Test]
        public void FloodDoesNotOpenFlaggedCells()
        {
            var board = Board.WithMines(5, 5, new[] { C(4, 4) });
            board.ToggleFlag(C(0, 4));
            board.Reveal(C(0, 0));

            Assert.AreEqual(CellState.Flagged, board.GetState(C(0, 4)));
            Assert.AreEqual(GameState.Playing, board.State);
        }

        [Test]
        public void RevealingMineLoses()
        {
            var board = Board.WithMines(3, 3, new[] { C(1, 1) });
            board.Reveal(C(1, 1));

            Assert.AreEqual(GameState.Lost, board.State);
            Assert.AreEqual(C(1, 1), board.ExplodedCell);
        }

        [Test]
        public void NothingChangesAfterGameEnds()
        {
            var board = Board.WithMines(3, 3, new[] { C(1, 1) });
            board.Reveal(C(1, 1));

            Assert.IsEmpty(board.Reveal(C(0, 0)));
            Assert.IsFalse(board.ToggleFlag(C(0, 0)));
            Assert.AreEqual(CellState.Hidden, board.GetState(C(0, 0)));
        }

        [Test]
        public void FlaggedCellCannotBeRevealed()
        {
            var board = Board.WithMines(3, 3, new[] { C(1, 1) });
            board.ToggleFlag(C(1, 1));

            Assert.IsEmpty(board.Reveal(C(1, 1)));
            Assert.AreEqual(GameState.Playing, board.State);
        }

        [Test]
        public void FlagsOnSafeCellsDoNotWin()
        {
            var board = Board.WithMines(2, 1, new[] { C(0, 0) });
            board.ToggleFlag(C(1, 0));

            Assert.AreEqual(GameState.Playing, board.State);
        }

        [Test]
        public void FlagToggleUpdatesMinesLeft()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0), C(2, 2) });

            Assert.IsTrue(board.ToggleFlag(C(0, 0)));
            Assert.AreEqual(1, board.MinesLeft);
            Assert.IsTrue(board.ToggleFlag(C(0, 0)));
            Assert.AreEqual(2, board.MinesLeft);
        }

        [Test]
        public void RevealedCellCannotBeFlagged()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0) });
            board.Reveal(C(1, 1));

            Assert.IsFalse(board.ToggleFlag(C(1, 1)));
            Assert.AreEqual(0, board.FlagCount);
        }

        [Test]
        public void ChordRevealsNeighboursWhenFlagsMatch()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0) });
            board.Reveal(C(1, 1));
            board.ToggleFlag(C(0, 0));
            var revealed = board.Chord(C(1, 1));

            Assert.AreEqual(7, revealed.Count);
            Assert.AreEqual(GameState.Won, board.State);
        }

        [Test]
        public void ChordDoesNothingWhenFlagsDoNotMatch()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0) });
            board.Reveal(C(1, 1));

            Assert.IsEmpty(board.Chord(C(1, 1)));
        }

        [Test]
        public void ChordWithWrongFlagLoses()
        {
            var board = Board.WithMines(3, 3, new[] { C(0, 0) });
            board.Reveal(C(1, 1));
            board.ToggleFlag(C(2, 2));
            board.Chord(C(1, 1));

            Assert.AreEqual(GameState.Lost, board.State);
            Assert.AreEqual(C(0, 0), board.ExplodedCell);
        }

        [Test]
        public void WinRequiresAllSafeCellsRevealed()
        {
            var board = Board.WithMines(3, 1, new[] { C(1, 0) });
            board.Reveal(C(0, 0));
            Assert.AreEqual(GameState.Playing, board.State);

            board.Reveal(C(2, 0));
            Assert.AreEqual(GameState.Won, board.State);
        }

        [Test]
        public void LargeOpenBoardFloodsWithoutStackOverflow()
        {
            var board = Board.WithMines(200, 200, new[] { C(199, 199) });
            board.Reveal(C(0, 0));

            Assert.AreEqual(GameState.Won, board.State);
        }

        [Test]
        public void RejectsTooManyMines()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Board(3, 3, 9));
        }
    }
}
