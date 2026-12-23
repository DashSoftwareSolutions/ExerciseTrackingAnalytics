using ExerciseTrackingAnalytics.Data.Repositories;
using ExerciseTrackingAnalytics.Extensions;
using ExerciseTrackingAnalytics.Models;
using ExerciseTrackingAnalytics.Services.Time;

namespace ExerciseTrackingAnalytics.BusinessLogic
{
    public class ActivityAggregateStatisticsBusinessLogic : IActivityAggregateStatisticsBusinessLogic
    {
        private readonly IUserActivityRepository _databaseRepository;
        private readonly ILogger<ActivityAggregateStatisticsBusinessLogic> _logger;
        private readonly ITimeProvider _timeProvider;

        public ActivityAggregateStatisticsBusinessLogic(
            IUserActivityRepository databaseRepository,
            ILogger<ActivityAggregateStatisticsBusinessLogic> logger,
            ITimeProvider timeProvider)
        {
            _databaseRepository = databaseRepository;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public async Task<BusinessLogicResponse<ActivityDashboardData>> GetActivityAggregateStatisticsAsync(Guid userId, string userTimeZone)
        {
            if (!userTimeZone.IsValidTimeZoneId())
                return new(ErrorType.RequestNotValid, $"Time Zone ID '{userTimeZone}' is not a valid IANA Time Zone Database ID (e.g. America/Los_Angeles for U.S. Pacific Time)");

            var utcNow = _timeProvider.UtcNow;
            var localNow = utcNow.ConvertToTimeZoneFromUtc(userTimeZone);

            _logger.LogDebug(
                "Current time is {utcNow:O} UTC / {localNow:O} in Time Zone {timeZone}",
                utcNow,
                localNow,
                userTimeZone);

            var currentWeekStartUtc = GetPeriodStart(localNow, StatisticsPeriod.Week).ConvertToUtcFromTimeZone(userTimeZone);
            var currentMonthStartUtc = new DateTime(localNow.Year, localNow.Month, 1, 0, 0, 0).ConvertToUtcFromTimeZone(userTimeZone);
            var currentYearStartUtc = new DateTime(localNow.Year, 1, 1, 0, 0, 0).ConvertToUtcFromTimeZone(userTimeZone);

            try
            {
                var weekToDateStatsRetrievalTask = _databaseRepository.GetActivityAggregateStatisticsAsync(userId, currentWeekStartUtc, utcNow);
                var monthToDateStatsRetrievalTask = _databaseRepository.GetActivityAggregateStatisticsAsync(userId, currentMonthStartUtc, utcNow);
                var yearToDateStatsRetrievalTask = _databaseRepository.GetActivityAggregateStatisticsAsync(userId, currentYearStartUtc, utcNow);
                
                await Task.WhenAll(weekToDateStatsRetrievalTask, monthToDateStatsRetrievalTask, yearToDateStatsRetrievalTask);

                var weekToDateStats = await weekToDateStatsRetrievalTask;
                weekToDateStats.NumDays = (int)Math.Ceiling((utcNow - currentWeekStartUtc).TotalDays);

                var monthToDateStats = await monthToDateStatsRetrievalTask;
                monthToDateStats.NumDays = (int)Math.Ceiling((utcNow - currentMonthStartUtc).TotalDays);

                var yearToDateStats = await yearToDateStatsRetrievalTask;
                yearToDateStats.NumDays = (int)Math.Ceiling((utcNow - currentYearStartUtc).TotalDays);

                var result = new ActivityDashboardData()
                {
                    WeekToDate = weekToDateStats,
                    MonthToDate = monthToDateStats,
                    YearToDate = yearToDateStats,
                };

                return new(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get Activity Aggregate Statistics");
                return new(ErrorType.RuntimeException, "User's activity dashboard data could not be retrieved due to a technical error");
            }
        }

        public async Task<BusinessLogicResponse<IReadOnlyList<ActivityPeriodStatistics>>> GetActivityStatisticsByPeriodAsync(Guid userId, StatisticsPeriod period, string userTimeZone)
        {
            if (!userTimeZone.IsValidTimeZoneId())
                return new(ErrorType.RequestNotValid, $"Time Zone ID '{userTimeZone}' is not a valid IANA Time Zone Database ID (e.g. America/Los_Angeles for U.S. Pacific Time)");

            var localToday = _timeProvider.UtcNow.ConvertToTimeZoneFromUtc(userTimeZone).Date;
            var currentPeriodStart = GetPeriodStart(localToday, period);

            DateTime? firstPeriodStart = period switch
            {
                StatisticsPeriod.Day => AddPeriods(currentPeriodStart, period, -29),
                StatisticsPeriod.Week => AddPeriods(currentPeriodStart, period, -25),
                StatisticsPeriod.Month => AddPeriods(currentPeriodStart, period, -23),
                _ => null, // all years
            };

            try
            {
                var statistics = await _databaseRepository.GetActivityStatisticsByPeriodAsync(
                    userId,
                    period,
                    userTimeZone,
                    firstPeriodStart?.ConvertToUtcFromTimeZone(userTimeZone));

                var statisticsByStart = statistics.ToDictionary(s => s.PeriodStart);
                var results = new List<ActivityPeriodStatistics>();
                var start = firstPeriodStart ?? statisticsByStart.Keys.Append(currentPeriodStart).Min();

                while (start <= currentPeriodStart)
                {
                    var nextStart = AddPeriods(start, period, 1);
                    var result = statisticsByStart.GetValueOrDefault(start) ?? new ActivityPeriodStatistics() { PeriodStart = start };

                    // Only count the days of the current period up to today
                    var end = nextStart <= localToday ? nextStart : localToday.AddDays(1);
                    result.NumDays = (end - start).Days;

                    results.Add(result);
                    start = nextStart;
                }

                return new(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get activity statistics by {period}", period);
                return new(ErrorType.RuntimeException, "Your exercise statistics could not be retrieved due to a technical error");
            }
        }

        private static DateTime GetPeriodStart(DateTime localTime, StatisticsPeriod period)
        {
            return period switch
            {
                StatisticsPeriod.Day => localTime.Date,
                StatisticsPeriod.Week => localTime.Date.AddDays(-(((int)localTime.DayOfWeek + 6) % 7)), // Monday
                StatisticsPeriod.Month => new DateTime(localTime.Year, localTime.Month, 1),
                StatisticsPeriod.Year => new DateTime(localTime.Year, 1, 1),
                _ => throw new ArgumentOutOfRangeException(nameof(period)),
            };
        }

        private static DateTime AddPeriods(DateTime periodStart, StatisticsPeriod period, int count)
        {
            return period switch
            {
                StatisticsPeriod.Day => periodStart.AddDays(count),
                StatisticsPeriod.Week => periodStart.AddDays(7 * count),
                StatisticsPeriod.Month => periodStart.AddMonths(count),
                StatisticsPeriod.Year => periodStart.AddYears(count),
                _ => throw new ArgumentOutOfRangeException(nameof(period)),
            };
        }
    }
}
