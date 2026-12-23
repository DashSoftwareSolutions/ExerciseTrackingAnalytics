using ExerciseTrackingAnalytics.BusinessLogic;
using ExerciseTrackingAnalytics.Data.Repositories;
using ExerciseTrackingAnalytics.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace ExerciseTrackingAnalytics.Tests.BusinessLogic
{
    public class FoodDiaryBusinessLogicFixture
    {
        private static readonly Guid _userId = Guid.NewGuid();
        private static readonly Guid _otherUserId = Guid.NewGuid();

        private readonly FakeFoodDiaryEntryRepository _entries = new();
        private readonly FakeMasterFoodRepository _foods = new();
        private readonly FoodDiaryBusinessLogic _businessLogic;

        public FoodDiaryBusinessLogicFixture()
        {
            // The activity repository is only used by the daily summary
            _businessLogic = new(NullLogger<FoodDiaryBusinessLogic>.Instance, _entries, _foods, null!);
        }

        [Fact]
        public async Task Create_Saves_New_Food_With_Entry()
        {
            var food = new MasterFood() { Name = "Oatmeal" };

            var response = await _businessLogic.CreateFoodDiaryEntry(new() { OwnerUserId = _userId, Food = food });

            Assert.True(response.IsSuccessful);
            Assert.Same(food, _entries.Entry!.Food);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Create_Accepts_Shared_And_Own_Foods(bool isOwnFood)
        {
            _foods.Food = new() { Name = "Oatmeal", OwnerUserId = isOwnFood ? _userId : null };

            var response = await _businessLogic.CreateFoodDiaryEntry(new() { OwnerUserId = _userId, FoodId = 1 });

            Assert.True(response.IsSuccessful);
        }

        [Fact]
        public async Task Create_Rejects_Private_Food_Of_Another_User()
        {
            _foods.Food = new() { Name = "Oatmeal", OwnerUserId = _otherUserId };

            var response = await _businessLogic.CreateFoodDiaryEntry(new() { OwnerUserId = _userId, FoodId = 1 });

            Assert.Equal(ErrorType.RequestNotValid, response.ErrorType);
            Assert.Null(_entries.Entry);
        }

        [Fact]
        public async Task Create_Returns_Conflict_For_Duplicate_Food()
        {
            _entries.InsertException = new DbUpdateException(
                "Duplicate",
                new PostgresException("Duplicate", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation));

            var response = await _businessLogic.CreateFoodDiaryEntry(new() { OwnerUserId = _userId, Food = new() { Name = "Oatmeal" } });

            Assert.Equal(ErrorType.Conflict, response.ErrorType);
            Assert.Contains("Oatmeal", response.ErrorMessage);
        }

        [Fact]
        public async Task Update_Changes_Own_Entry()
        {
            _entries.Entry = new() { OwnerUserId = _userId, Meal = MealType.Breakfast };

            var response = await _businessLogic.UpdateFoodDiaryEntry(_userId, 1, TimeSpan.FromHours(12), MealType.Lunch, 2.5m);

            Assert.True(response.IsSuccessful);
            Assert.Equal(TimeSpan.FromHours(12), _entries.Entry.TimeOfDay);
            Assert.Equal(MealType.Lunch, _entries.Entry.Meal);
            Assert.Equal(2.5m, _entries.Entry.NumServings);
        }

        [Fact]
        public async Task Update_And_Delete_Do_Not_Find_Entry_Of_Another_User()
        {
            _entries.Entry = new() { OwnerUserId = _otherUserId, Meal = MealType.Breakfast };

            var updateResponse = await _businessLogic.UpdateFoodDiaryEntry(_userId, 1, TimeSpan.FromHours(12), MealType.Lunch, 2.5m);
            var deleteResponse = await _businessLogic.DeleteFoodDiaryEntry(_userId, 1);

            Assert.Equal(ErrorType.RequestedEntityNotFound, updateResponse.ErrorType);
            Assert.Equal(ErrorType.RequestedEntityNotFound, deleteResponse.ErrorType);
            Assert.Equal(MealType.Breakfast, _entries.Entry!.Meal);
        }

        [Fact]
        public async Task Delete_Removes_Own_Entry()
        {
            _entries.Entry = new() { OwnerUserId = _userId };

            var response = await _businessLogic.DeleteFoodDiaryEntry(_userId, 1);

            Assert.True(response.IsSuccessful);
            Assert.Null(_entries.Entry);
        }

        private class FakeFoodDiaryEntryRepository : IFoodDiaryEntryRepository
        {
            public FoodDiaryEntry? Entry { get; set; }

            public Exception? InsertException { get; set; }

            public Task<FoodDiaryEntry?> GetByIdAsync(long foodDiaryEntryId) => Task.FromResult(Entry);

            public Task<FoodDiaryEntry> InsertAsync(FoodDiaryEntry foodDiaryEntry)
            {
                if (InsertException != null)
                    throw InsertException;

                Entry = foodDiaryEntry;
                return Task.FromResult(foodDiaryEntry);
            }

            public Task UpdateAsync(FoodDiaryEntry foodDiaryEntry) => Task.CompletedTask;

            public Task DeleteAsync(FoodDiaryEntry foodDiaryEntry)
            {
                Entry = null;
                return Task.CompletedTask;
            }

            public Task<IEnumerable<FoodDiaryEntry>> GetByUserAndDateAsync(Guid userId, DateOnly date) => throw new NotImplementedException();

            public Task<IEnumerable<FoodDiaryEntry>> GetByUserAndDateRangeAsync(Guid userId, DateOnly startDate, DateOnly endDate) => throw new NotImplementedException();
        }

        private class FakeMasterFoodRepository : IMasterFoodRepository
        {
            public MasterFood? Food { get; set; }

            public Task<MasterFood?> GetByIdAsync(long masterFoodId) => Task.FromResult(Food);

            public Task<MasterFood> InsertAsync(MasterFood masterFood) => throw new NotImplementedException();

            public Task<IEnumerable<MasterFood>> SearchAsync(Guid contextUserId, string? searchTerm, string? barcode) => throw new NotImplementedException();
        }
    }
}
