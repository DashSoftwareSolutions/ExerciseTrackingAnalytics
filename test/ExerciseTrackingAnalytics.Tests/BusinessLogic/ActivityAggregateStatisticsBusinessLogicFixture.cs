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

        [Theory]
        [InlineData(StatisticsPeriod.Day, 30, "2026-11-24", "2026-12-23", 1)]
        [InlineData(StatisticsPeriod.Week, 26, "2026-06-29", "2026-12-21", 3)]
        [InlineData(StatisticsPeriod.Month, 24, "2025-01-01", "2026-12-01", 23)]
        [InlineData(StatisticsPeriod.Year, 3, "2024-01-01", "2026-01-01", 357)]
        public async Task By_Period_Fills_Gaps_Through_The_Current_Period(StatisticsPeriod period, int count, string firstStart, string lastStart, int daysSoFar)
        {
            // December 23, 2026 in Los Angeles, but already the 24th in UTC
            var repository = new FakeUserActivityRepository();
            repository.PeriodStatistics.Add(new() { PeriodStart = DateTime.Parse(firstStart), NumActivities = 4 });
            var businessLogic = new ActivityAggregateStatisticsBusinessLogic(
                repository,
                NullLogger<ActivityAggregateStatisticsBusinessLogic>.Instance,
                new FakeTimeProvider(new DateTime(2026, 12, 24, 5, 0, 0, DateTimeKind.Utc)));

            var response = await businessLogic.GetActivityStatisticsByPeriodAsync(Guid.NewGuid(), period, "America/Los_Angeles");

            Assert.True(response.IsSuccessful);
            var results = response.Data!;
            Assert.Equal(count, results.Count);
            Assert.Equal(DateTime.Parse(firstStart), results[0].PeriodStart);
            Assert.Equal(4, results[0].NumActivities);
            Assert.Equal(DateTime.Parse(lastStart), results[^1].PeriodStart);
            Assert.Equal(0, results[^1].NumActivities);
            Assert.Equal(daysSoFar, results[^1].NumDays);
            Assert.Equal((results[1].PeriodStart - results[0].PeriodStart).Days, results[0].NumDays);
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

            public List<ActivityPeriodStatistics> PeriodStatistics { get; } = [];

            public Task<IEnumerable<ActivityPeriodStatistics>> GetActivityStatisticsByPeriodAsync(Guid userId, StatisticsPeriod period, string userTimeZone, DateTime? dateRangeStartUtc) =>
                Task.FromResult(PeriodStatistics.AsEnumerable());

            public Task<UserActivity?> GetByIdAsync(long id) => throw new NotImplementedException();

            public Task<UserActivity?> GetByExternalAppIdAsync(ExerciseTrackingApp externalApp, long externalAppActivityId) => throw new NotImplementedException();

            public Task<IEnumerable<UserActivity>> GetByUserAndDateRange(Guid userId, DateTime dateRangeStartUtc, DateTime dateRangeEndUtc) => throw new NotImplementedException();

            public Task<bool> ExistsByExternalAppIdAsync(ExerciseTrackingApp externalApp, long externalAppActivityId) => throw new NotImplementedException();

            public Task<UserActivity?> InsertAsync(UserActivity userActivity) => throw new NotImplementedException();
        }
    }
}
