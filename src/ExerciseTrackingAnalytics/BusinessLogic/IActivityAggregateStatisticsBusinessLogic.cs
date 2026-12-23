using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public interface IActivityAggregateStatisticsBusinessLogic
    {
        Task<BusinessLogicResponse<ActivityDashboardData>> GetActivityAggregateStatisticsAsync(Guid userId, string userTimeZone);

        /// <summary>
        /// Gets statistics for each of the most recent days, weeks or months, or for every year, oldest first.
        /// The last one is the current period, and periods without activities are included.
        /// </summary>
        Task<BusinessLogicResponse<IReadOnlyList<ActivityPeriodStatistics>>> GetActivityStatisticsByPeriodAsync(Guid userId, StatisticsPeriod period, string userTimeZone);
    }
}
