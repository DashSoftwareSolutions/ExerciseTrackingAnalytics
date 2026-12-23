using ExerciseTrackingAnalytics.Models;
using static ExerciseTrackingAnalytics.Constants;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public interface IFoodDiaryBusinessLogic
    {
        Task<BusinessLogicResponse<FoodDiaryEntry>> CreateFoodDiaryEntry(FoodDiaryEntry foodDiaryEntry);

        Task<BusinessLogicResponse<FoodDiaryEntry>> UpdateFoodDiaryEntry(Guid userId, long foodDiaryEntryId, TimeSpan timeOfDay, MealType meal, decimal numServings);

        Task<BusinessLogicResponse> DeleteFoodDiaryEntry(Guid userId, long foodDiaryEntryId);

        Task<BusinessLogicResponse<FoodDiaryDailySummary>> GetDailySummary(Guid userId, DateOnly date, string userTimeZone = DefaultTimeZoneId);
    }
}
