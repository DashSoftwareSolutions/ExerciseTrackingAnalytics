using ExerciseTrackingAnalytics.BusinessLogic;
using ExerciseTrackingAnalytics.Data.Repositories;
using ExerciseTrackingAnalytics.Models;
using ExerciseTrackingAnalytics.Services.Time;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExerciseTrackingAnalytics.Tests.BusinessLogic
{
    public class ActivityAggregateStatisticsBusinessLogicFixture
    {
        // Midnight on Monday, December 21, 2026 in Los Angeles is 08:00 UTC
        [Theory]
        [InlineData("2026-12-21T08:30:00Z", "2026-12-21T08:00:00Z", 1)] // Monday, just after midnight
        [InlineData("2026-12-23T17:00:00Z", "2026-12-21T08:00:00Z", 3)] // Wednesday
        [InlineData("2026-12-28T07:30:00Z", "2026-12-21T08:00:00Z", 7)] // Sunday night, already Monday in UTC
        [InlineData("2027-01-01T20:00:00Z", "2026-12-28T08:00:00Z", 5)] // Week that spans two years
        public async Task Week_To_Date_Starts_On_Local_Monday(string utcNow, string expectedStartUtc, int expectedNumDays)
        {
            var now = DateTimeOffset.Parse(utcNow).UtcDateTime;
            var repository = new FakeUserActivityRepository();
            var businessLogic = new ActivityAggregateStatisticsBusinessLogic(
                repository,
                NullLogger<ActivityAggregateStatisticsBusinessLogic>.Instance,
                new FakeTimeProvider(now));

            var response = await businessLogic.GetActivityAggregateStatisticsAsync(Guid.NewGuid(), "America/Los_Angeles");

            Assert.True(response.IsSuccessful);
            var weekToDate = response.Data!.WeekToDate!;
            Assert.Equal(expectedNumDays, weekToDate.NumDays);
            Assert.Equal((DateTimeOffset.Parse(expectedStartUtc).UtcDateTime, now), repository.Ranges[weekToDate]);
        }

        private class FakeTimeProvider(DateTime utcNow) : ITimeProvider
        {
            public DateTime Now => utcNow.ToLocalTime();

            public DateTime UtcNow => utcNow;
        }

        private class FakeUserActivityRepository : IUserActivityRepository
        {
            public Dictionary<ActivityAggregateStatistics, (DateTime?, DateTime?)> Ranges { get; } = [];

            public Task<ActivityAggregateStatistics> GetActivityAggregateStatisticsAsync(Guid userId, DateTime? dateRangeStartUtc, DateTime? dateRangeEndUtc)
            {
                var statistics = new ActivityAggregateStatistics();
                Ranges[statistics] = (dateRangeStartUtc, dateRangeEndUtc);
                return Task.FromResult(statistics);
            }

            public Task<UserActivity?> GetByIdAsync(long id) => throw new NotImplementedException();

            public Task<UserActivity?> GetByExternalAppIdAsync(ExerciseTrackingApp externalApp, long externalAppActivityId) => throw new NotImplementedException();

            public Task<IEnumerable<UserActivity>> GetByUserAndDateRange(Guid userId, DateTime dateRangeStartUtc, DateTime dateRangeEndUtc) => throw new NotImplementedException();

            public Task<bool> ExistsByExternalAppIdAsync(ExerciseTrackingApp externalApp, long externalAppActivityId) => throw new NotImplementedException();

            public Task<UserActivity?> InsertAsync(UserActivity userActivity) => throw new NotImplementedException();
        }
    }
}
