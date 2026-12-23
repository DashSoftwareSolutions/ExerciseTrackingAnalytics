using System.Text.Json.Serialization;
using ExerciseTrackingAnalytics.Models;
using ExerciseTrackingAnalytics.ViewModels.Serialization;

namespace ExerciseTrackingAnalytics.ViewModels
{
    public class WeightHistoryResponseViewModel
    {
        public IEnumerable<WeightEntryResponseViewModel> Entries { get; private set; } = [];

        public IEnumerable<WeightGoalResponseViewModel> Goals { get; private set; } = [];

        public decimal? ChangeInPounds { get; private set; }

        public decimal? PoundsToGoal { get; private set; }

        public static WeightHistoryResponseViewModel FromModel(WeightHistory model)
        {
            return new WeightHistoryResponseViewModel()
            {
                Entries = model.Entries.Select(WeightEntryResponseViewModel.FromModel),
                Goals = model.Goals.Select(WeightGoalResponseViewModel.FromModel),
                ChangeInPounds = model.ChangeInPounds,
                PoundsToGoal = model.PoundsToGoal,
            };
        }
    }

    public class WeightEntryResponseViewModel
    {
        [JsonConverter(typeof(JsonDateOnlyConverter))]
        public DateOnly Date { get; private set; }

        public TimeSpan? TimeOfDay { get; private set; }

        public decimal WeightInPounds { get; private set; }

        public static WeightEntryResponseViewModel FromModel(WeightEntry model)
        {
            return new WeightEntryResponseViewModel()
            {
                Date = model.Date,
                TimeOfDay = model.TimeOfDay,
                WeightInPounds = model.WeightInPounds,
            };
        }
    }

    public class WeightGoalResponseViewModel
    {
        [JsonConverter(typeof(JsonDateOnlyConverter))]
        public DateOnly StartDate { get; private set; }

        public DateOnly? TargetDate { get; private set; }

        public decimal TargetWeightInPounds { get; private set; }

        public static WeightGoalResponseViewModel FromModel(WeightGoal model)
        {
            return new WeightGoalResponseViewModel()
            {
                StartDate = model.StartDate,
                TargetDate = model.TargetDate,
                TargetWeightInPounds = model.TargetWeightInPounds,
            };
        }
    }
}
