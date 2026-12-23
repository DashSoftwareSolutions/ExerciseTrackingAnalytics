using System.ComponentModel.DataAnnotations;

namespace ExerciseTrackingAnalytics.ViewModels
{
    public class WeightGoalRequestViewModel
    {
        public DateOnly? TargetDate { get; set; }

        [Range(typeof(decimal), "1.0", "2000.0", ErrorMessage = "{0} must be between {1} and {2}")]
        public decimal TargetWeightInPounds { get; set; }
    }
}
