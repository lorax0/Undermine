namespace Undermine.Gameplay
{
    public readonly struct GameResult
    {
        public readonly bool Won;
        public readonly float Time;
        public readonly float? BestTime;
        public readonly bool NewRecord;

        public GameResult(bool won, float time, float? bestTime, bool newRecord)
        {
            Won = won;
            Time = time;
            BestTime = bestTime;
            NewRecord = newRecord;
        }
    }
}
