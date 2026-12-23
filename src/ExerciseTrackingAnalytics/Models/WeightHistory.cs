namespace ExerciseTrackingAnalytics.Models
{
    public class WeightHistory
    {
        public WeightHistory(IEnumerable<WeightEntry> entries, IEnumerable<WeightGoal> goals)
        {
            Entries = entries.OrderBy(e => e.Date).ToArray();
            Goals = goals.OrderBy(g => g.StartDate).ToArray();
        }

        /// <summary>
        /// Weigh-ins, oldest first
        /// </summary>
        public IReadOnlyList<WeightEntry> Entries { get; }

        /// <summary>
        /// Goals, oldest first
        /// </summary>
        public IReadOnlyList<WeightGoal> Goals { get; }

        public WeightEntry? FirstEntry => Entries.FirstOrDefault();

        public WeightEntry? LatestEntry => Entries.LastOrDefault();

        public WeightGoal? CurrentGoal => Goals.LastOrDefault();

        public decimal? ChangeInPounds => LatestEntry?.WeightInPounds - FirstEntry?.WeightInPounds;

        /// <summary>
        /// Pounds left to reach the current goal: negative to lose, positive to gain, and zero once it has been reached or passed.
        /// </summary>
        public decimal? PoundsToGoal
        {
            get
            {
                if (LatestEntry == null || CurrentGoal == null)
                    return null;

                // Whether the goal is to lose or gain depends on the weight when it was set
                var weightAtStart = (Entries.LastOrDefault(e => e.Date <= CurrentGoal.StartDate) ?? FirstEntry!).WeightInPounds;
                var target = CurrentGoal.TargetWeightInPounds;
                var remaining = target - LatestEntry.WeightInPounds;

                var isPassed = (weightAtStart > target && remaining > 0) || (weightAtStart < target && remaining < 0);
                return isPassed ? 0 : remaining;
            }
        }
    }
}
