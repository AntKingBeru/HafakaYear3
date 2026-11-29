namespace Hafaka.TimeSystem
{
    public readonly struct GameTime
    {
        public readonly int Day;
        public readonly float TotalMinutes;
        
        public GameTime(int day, float totalMinutes)
        {
            Day = day;
            TotalMinutes = totalMinutes;
        }
        
        public int Hour => (int)(TotalMinutes / 60f) % 24;
        public int Minute => (int)TotalMinutes % 60;
        
        public override string ToString() => $"Day {Day} {Hour:00}:{Minute:00}";
    }
}