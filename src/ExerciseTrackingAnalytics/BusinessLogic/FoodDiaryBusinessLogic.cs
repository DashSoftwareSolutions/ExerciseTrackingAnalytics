using Microsoft.EntityFrameworkCore;
using NodaTime;
using Npgsql;
using ExerciseTrackingAnalytics.Data.Repositories;
using ExerciseTrackingAnalytics.Models;
using static ExerciseTrackingAnalytics.Constants;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public class FoodDiaryBusinessLogic : IFoodDiaryBusinessLogic
    {
        private readonly ILogger<FoodDiaryBusinessLogic> _logger;
        private readonly IFoodDiaryEntryRepository _foodDiaryEntryRepository;
        private readonly IMasterFoodRepository _masterFoodRepository;
        private readonly IUserActivityRepository _userActivityRepository;

        public FoodDiaryBusinessLogic(
            ILogger<FoodDiaryBusinessLogic> logger,
            IFoodDiaryEntryRepository foodDiaryEntryRepository,
            IMasterFoodRepository masterFoodRepository,
            IUserActivityRepository userActivityRepository)
        {
            _logger = logger;
            _foodDiaryEntryRepository = foodDiaryEntryRepository;
            _masterFoodRepository = masterFoodRepository;
            _userActivityRepository = userActivityRepository;
        }

        public async Task<BusinessLogicResponse<FoodDiaryEntry>> CreateFoodDiaryEntry(FoodDiaryEntry foodDiaryEntry)
        {
            try
            {
                if (foodDiaryEntry.FoodId > 0)
                {
                    var food = await _masterFoodRepository.GetByIdAsync(foodDiaryEntry.FoodId);

                    // Private foods can only be used by their owner
                    if (food == null || (food.OwnerUserId.HasValue && food.OwnerUserId != foodDiaryEntry.OwnerUserId))
                        return new(ErrorType.RequestNotValid, $"Food ID {foodDiaryEntry.FoodId} was not found.");

                    foodDiaryEntry.Food = food;
                }
                else if (foodDiaryEntry.Food == null)
                {
                    return new(ErrorType.RequestNotValid, $"Either 'food' or 'foodId' is required.");
                }

                // A new food is inserted along with the entry, so either both are saved or neither is
                var savedEntry = await _foodDiaryEntryRepository.InsertAsync(foodDiaryEntry);
                return new(savedEntry);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                _logger.LogWarning(ex, "Food diary entry conflicts with an existing food");
                return new(ErrorType.Conflict, $"You already have a food named '{foodDiaryEntry.Food?.Name}'.  Please search for it, or use a different name.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create food diary entry");
                return new(ErrorType.RuntimeException, "We're sorry.  We were unable to save your food diary entry due to an internal error.  Please try your request again.  If the problem persists, please contact support.");
            }
        }

        public async Task<BusinessLogicResponse<FoodDiaryEntry>> UpdateFoodDiaryEntry(Guid userId, long foodDiaryEntryId, TimeSpan timeOfDay, MealType meal, decimal numServings)
        {
            try
            {
                var entry = await _foodDiaryEntryRepository.GetByIdAsync(foodDiaryEntryId);

                if (entry == null || entry.OwnerUserId != userId)
                    return new(ErrorType.RequestedEntityNotFound, $"Food diary entry ID {foodDiaryEntryId} was not found.");

                entry.TimeOfDay = timeOfDay;
                entry.Meal = meal;
                entry.NumServings = numServings;

                await _foodDiaryEntryRepository.UpdateAsync(entry);
                return new(entry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update food diary entry {foodDiaryEntryId}", foodDiaryEntryId);
                return new(ErrorType.RuntimeException, "We're sorry.  We were unable to update your food diary entry due to an internal error.  Please try your request again.  If the problem persists, please contact support.");
            }
        }

        public async Task<BusinessLogicResponse> DeleteFoodDiaryEntry(Guid userId, long foodDiaryEntryId)
        {
            try
            {
                var entry = await _foodDiaryEntryRepository.GetByIdAsync(foodDiaryEntryId);

                if (entry == null || entry.OwnerUserId != userId)
                    return new(ErrorType.RequestedEntityNotFound, $"Food diary entry ID {foodDiaryEntryId} was not found.");

                await _foodDiaryEntryRepository.DeleteAsync(entry);
                return new();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete food diary entry {foodDiaryEntryId}", foodDiaryEntryId);
                return new(ErrorType.RuntimeException, "We're sorry.  We were unable to delete your food diary entry due to an internal error.  Please try your request again.  If the problem persists, please contact support.");
            }
        }

        public async Task<BusinessLogicResponse<FoodDiaryDailySummary>> GetDailySummary(Guid userId, DateOnly date, string userTimeZone = DefaultTimeZoneId)
        {
            try
            {
                var foodDiaryEntries = await _foodDiaryEntryRepository.GetByUserAndDateAsync(userId, date);

                var timeZone = DateTimeZoneProviders.Tzdb.GetZoneOrNull(userTimeZone);

                if (timeZone == null)
                    return new(ErrorType.RequestNotValid, $"Time Zone ID '{userTimeZone}' does not seem to be a valid IANA / Olson / Tzdb Time Zone identifier (e.g. 'America/Los_Angeles' for the United States Pacific Time Zone).");

                var localStartOfDay = date.ToDateTime(new TimeOnly(0, 0));
                var localEndOfDay = localStartOfDay.AddDays(1).Subtract(TimeSpan.FromMilliseconds(1));
                var exerciseQueryStartDateUtc = LocalDateTime.FromDateTime(localStartOfDay).InZoneLeniently(timeZone);
                var exerciseQueryEndDateUtc = LocalDateTime.FromDateTime(localEndOfDay).InZoneLeniently(timeZone);

                var exerciseEntries = await _userActivityRepository.GetByUserAndDateRange(
                    userId,
                    DateTime.SpecifyKind(exerciseQueryStartDateUtc.ToDateTimeUtc(), DateTimeKind.Unspecified),
                    DateTime.SpecifyKind(exerciseQueryEndDateUtc.ToDateTimeUtc(), DateTimeKind.Unspecified));

                var result = new FoodDiaryDailySummary(date, foodDiaryEntries, exerciseEntries);
                return new(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create food diary entry");
                return new(ErrorType.RuntimeException, $"We're sorry.  We were unable to retrieve your food diary for {date:d}.  Please try your request again.  If the problem persists, please contact support.");
            }
        }
    }
}
