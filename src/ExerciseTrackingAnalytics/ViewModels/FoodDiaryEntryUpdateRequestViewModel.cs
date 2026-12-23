using System.ComponentModel.DataAnnotations;
using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.ViewModels
{
    public class FoodDiaryEntryUpdateRequestViewModel
    {
        [Required]
        [Range(typeof(TimeSpan), "00:00:00", "23:59:59", ErrorMessage = "{0} must be a valid time of day")]
        public TimeSpan TimeOfDay { get; set; }

        [Range((int)MealType.Breakfast, (int)MealType.Other, ErrorMessage = "{0} is required")]
        public MealType Meal { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "1000000.00", ErrorMessage = "{0} must be between {1} and {2}")]
        public decimal NumServings { get; set; }
    }
}
