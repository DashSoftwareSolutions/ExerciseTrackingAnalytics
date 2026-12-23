using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public interface IWeightBusinessLogic
    {
        Task<BusinessLogicResponse<WeightHistory>> GetHistory(Guid userId);

        Task<BusinessLogicResponse> SaveEntry(Guid userId, DateOnly date, TimeSpan? timeOfDay, decimal weightInPounds);

        Task<BusinessLogicResponse> SaveGoal(Guid userId, DateOnly startDate, DateOnly? targetDate, decimal targetWeightInPounds);

        Task<BusinessLogicResponse> DeleteEntry(Guid userId, DateOnly date);

        Task<BusinessLogicResponse> DeleteGoal(Guid userId, DateOnly startDate);
    }
}
