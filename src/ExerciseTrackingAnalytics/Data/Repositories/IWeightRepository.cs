using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.Data.Repositories
{
    public interface IWeightRepository
    {
        Task<IEnumerable<WeightEntry>> GetEntriesAsync(Guid userId);

        Task<IEnumerable<WeightGoal>> GetGoalsAsync(Guid userId);

        /// <summary>
        /// Adds the user's weigh-in for a date, or replaces the existing one.
        /// </summary>
        Task SaveEntryAsync(Guid userId, DateOnly date, TimeSpan? timeOfDay, decimal weightInPounds);

        /// <summary>
        /// Adds the user's goal starting on a date, or replaces the existing one.
        /// </summary>
        Task SaveGoalAsync(Guid userId, DateOnly startDate, DateOnly? targetDate, decimal targetWeightInPounds);

        /// <returns>Whether there was a weigh-in to delete</returns>
        Task<bool> DeleteEntryAsync(Guid userId, DateOnly date);

        /// <returns>Whether there was a goal to delete</returns>
        Task<bool> DeleteGoalAsync(Guid userId, DateOnly startDate);
    }
}
