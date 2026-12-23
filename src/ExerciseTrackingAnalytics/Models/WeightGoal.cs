using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExerciseTrackingAnalytics.Extensions;
using ExerciseTrackingAnalytics.Models.Identity;

namespace ExerciseTrackingAnalytics.Models
{
    /// <summary>
    /// A target weight that applies from its start date until the next goal's start date.  Each user has at most one per start date.
    /// </summary>
    public class WeightGoal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; private set; }

        [Required]
        public Guid OwnerUserId { get; set; }
        public ApplicationUser? OwnerUser { get; private set; }

        [Required]
        public DateOnly StartDate { get; set; }

        /// <summary>
        /// When the user would like to reach the goal by
        /// </summary>
        public DateOnly? TargetDate { get; set; }

        [Required]
        [Column(TypeName = "NUMERIC(5,1)")]
        public decimal TargetWeightInPounds { get; set; }

        [Column(TypeName = "TIMESTAMP")]
        public DateTime RecordInsertDateUtc { get => _RecordInsertDateUtc; private set => _RecordInsertDateUtc = value.AsUtc(); }
        private DateTime _RecordInsertDateUtc;
    }
}
