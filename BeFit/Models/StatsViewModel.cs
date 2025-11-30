namespace BeFit.Models
{
    public class ExerciseStatsViewModel
    {
        public string ExerciseName { get; set; }
        public int UsageCountLast4Weeks { get; set; }
        public int TotalRepsAllTime { get; set; } // To pole jest kluczowe!
        public double AverageLoad { get; set; }
        public double MaxLoad { get; set; }
    }
}