using NUnit.Framework;
using Undermine.Core;

namespace Undermine.Tests
{
    public class DifficultyTests
    {
        [Test]
        public void PresetsMatchClassicBoards()
        {
            Assert.AreEqual(10, Difficulty.Skirmish.Mines);
            Assert.AreEqual(40, Difficulty.Siege.Mines);
            Assert.AreEqual(99, Difficulty.Conquest.Mines);
            Assert.AreEqual(30, Difficulty.Conquest.Width);
        }

        [Test]
        public void PresetsCreateValidBoards()
        {
            foreach (var preset in Difficulty.Presets)
            {
                var board = preset.CreateBoard(1);
                Assert.AreEqual(preset.Width, board.Width);
                Assert.AreEqual(preset.Mines, board.MineCount);
                Assert.IsFalse(preset.IsCustom);
            }
        }

        [Test]
        public void CustomIsClampedToLimits()
        {
            var custom = Difficulty.Custom(100, 1, 1000);

            Assert.AreEqual(Difficulty.MaxSize, custom.Width);
            Assert.AreEqual(Difficulty.MinSize, custom.Height);
            Assert.AreEqual(Difficulty.MaxMines(custom.Width, custom.Height), custom.Mines);
            Assert.IsTrue(custom.IsCustom);
        }

        [Test]
        public void CustomNeedsAtLeastOneMine()
        {
            Assert.AreEqual(1, Difficulty.Custom(5, 5, 0).Mines);
        }
    }
}
