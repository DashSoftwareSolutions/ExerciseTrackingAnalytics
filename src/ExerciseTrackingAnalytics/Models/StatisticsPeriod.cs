namespace ExerciseTrackingAnalytics.Models
{
    public enum StatisticsPeriod
    {
        Day = 1,

        /// <summary>
        /// Monday through Sunday, as in Strava
        /// </summary>
        Week = 2,

        Month = 3,

        Year = 4,
    }
}
