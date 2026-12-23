using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExerciseTrackingAnalytics.Extensions;
using ExerciseTrackingAnalytics.Models.Identity;

namespace ExerciseTrackingAnalytics.Models
{
    /// <summary>
    /// A weigh-in.  Each user has at most one per date.
    /// </summary>
    public class WeightEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; private set; }

        [Required]
        public Guid OwnerUserId { get; set; }
        public ApplicationUser? OwnerUser { get; private set; }

        [Required]
        public DateOnly Date { get; set; }

        public TimeSpan? TimeOfDay { get; set; }

        [Required]
        [Column(TypeName = "NUMERIC(5,1)")]
        public decimal WeightInPounds { get; set; }

        [Column(TypeName = "TIMESTAMP")]
        public DateTime RecordInsertDateUtc { get => _RecordInsertDateUtc; private set => _RecordInsertDateUtc = value.AsUtc(); }
        private DateTime _RecordInsertDateUtc;
    }
}
