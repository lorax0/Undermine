using NUnit.Framework;
using Undermine.Core;

namespace Undermine.Tests
{
    public class TimeFormatTests
    {
        [TestCase(0f, "00:00")]
        [TestCase(9.99f, "00:09")]
        [TestCase(75.5f, "01:15")]
        [TestCase(-3f, "00:00")]
        [TestCase(100000f, "99:59")]
        public void FormatsAsMinutesAndSeconds(float seconds, string expected)
        {
            Assert.AreEqual(expected, TimeFormat.Clock(seconds));
        }
    }
}
