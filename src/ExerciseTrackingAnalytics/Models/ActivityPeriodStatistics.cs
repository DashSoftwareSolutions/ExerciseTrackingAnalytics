namespace ExerciseTrackingAnalytics.Models
{
    public class ActivityPeriodStatistics : ActivityAggregateStatistics
    {
        /// <summary>
        /// First day of the period, in the user's time zone
        /// </summary>
        public DateTime PeriodStart { get; set; }
    }
}
