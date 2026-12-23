using System.ComponentModel.DataAnnotations;

namespace ExerciseTrackingAnalytics.ViewModels
{
    public class WeightEntryRequestViewModel
    {
        [Range(typeof(TimeSpan), "00:00:00", "23:59:59", ErrorMessage = "{0} must be a valid time of day")]
        public TimeSpan? TimeOfDay { get; set; }

        [Range(typeof(decimal), "1.0", "2000.0", ErrorMessage = "{0} must be between {1} and {2}")]
        public decimal WeightInPounds { get; set; }
    }
}
