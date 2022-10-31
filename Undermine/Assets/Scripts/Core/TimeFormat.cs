namespace Undermine.Core
{
    public static class TimeFormat
    {
        public static string Clock(float seconds)
        {
            int total = seconds < 0 ? 0 : (int)seconds;
            if (total > 99 * 60 + 59) total = 99 * 60 + 59;
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
