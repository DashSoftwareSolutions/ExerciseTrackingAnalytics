using ExerciseTrackingAnalytics.Data.Repositories;
using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public class WeightBusinessLogic : IWeightBusinessLogic
    {
        private readonly ILogger<WeightBusinessLogic> _logger;
        private readonly IWeightRepository _weightRepository;

        public WeightBusinessLogic(ILogger<WeightBusinessLogic> logger, IWeightRepository weightRepository)
        {
            _logger = logger;
            _weightRepository = weightRepository;
        }

        public async Task<BusinessLogicResponse<WeightHistory>> GetHistory(Guid userId)
        {
            try
            {
                var entries = await _weightRepository.GetEntriesAsync(userId);
                var goals = await _weightRepository.GetGoalsAsync(userId);
                return new(new WeightHistory(entries, goals));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get weight history");
                return new(ErrorType.RuntimeException, "We were unable to retrieve your weight history due to an internal error.  Please try again.");
            }
        }

        public async Task<BusinessLogicResponse> SaveEntry(Guid userId, DateOnly date, TimeSpan? timeOfDay, decimal weightInPounds)
        {
            try
            {
                await _weightRepository.SaveEntryAsync(userId, date, timeOfDay, weightInPounds);
                return new();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save weigh-in for {date}", date);
                return new(ErrorType.RuntimeException, "We were unable to save your weight due to an internal error.  Please try again.");
            }
        }

        public async Task<BusinessLogicResponse> SaveGoal(Guid userId, DateOnly startDate, DateOnly? targetDate, decimal targetWeightInPounds)
        {
            if (targetDate <= startDate)
                return new(ErrorType.RequestNotValid, "The date to reach your goal by must be after its starting date.");

            try
            {
                await _weightRepository.SaveGoalAsync(userId, startDate, targetDate, targetWeightInPounds);
                return new();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save weight goal starting {startDate}", startDate);
                return new(ErrorType.RuntimeException, "We were unable to save your goal due to an internal error.  Please try again.");
            }
        }

        public async Task<BusinessLogicResponse> DeleteEntry(Guid userId, DateOnly date)
        {
            try
            {
                return await _weightRepository.DeleteEntryAsync(userId, date)
                    ? new()
                    : new(ErrorType.RequestedEntityNotFound, $"No weight was found for {date:yyyy-MM-dd}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete weigh-in for {date}", date);
                return new(ErrorType.RuntimeException, "We were unable to delete your weight due to an internal error.  Please try again.");
            }
        }

        public async Task<BusinessLogicResponse> DeleteGoal(Guid userId, DateOnly startDate)
        {
            try
            {
                return await _weightRepository.DeleteGoalAsync(userId, startDate)
                    ? new()
                    : new(ErrorType.RequestedEntityNotFound, $"No goal was found starting on {startDate:yyyy-MM-dd}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete weight goal starting {startDate}", startDate);
                return new(ErrorType.RuntimeException, "We were unable to delete your goal due to an internal error.  Please try again.");
            }
        }
    }
}
