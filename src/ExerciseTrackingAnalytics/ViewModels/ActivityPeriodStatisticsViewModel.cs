using System.Text.Json.Serialization;
using ExerciseTrackingAnalytics.Models;
using ExerciseTrackingAnalytics.ViewModels.Serialization;

namespace ExerciseTrackingAnalytics.ViewModels
{
    public class ActivityPeriodStatisticsViewModel
    {
        [JsonConverter(typeof(JsonDateOnlyConverter))]
        public DateOnly PeriodStart { get; private set; }

        public ActivityAggregateStatisticsViewModel Statistics { get; private set; } = new();

        public static ActivityPeriodStatisticsViewModel FromModel(ActivityPeriodStatistics model)
        {
            return new ActivityPeriodStatisticsViewModel()
            {
                PeriodStart = DateOnly.FromDateTime(model.PeriodStart),
                Statistics = ActivityAggregateStatisticsViewModel.FromModel(model),
            };
        }
    }
}
