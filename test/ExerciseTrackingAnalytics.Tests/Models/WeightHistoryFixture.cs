using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.Tests.Models
{
    public class WeightHistoryFixture
    {
        private static readonly DateOnly _day1 = new(2026, 12, 1);

        [Theory]
        [InlineData(200, 190, 180, -10)] // still losing
        [InlineData(200, 180, 180, 0)]   // reached
        [InlineData(200, 178, 180, 0)]   // passed
        [InlineData(200, 205, 180, -25)] // moving away
        [InlineData(150, 155, 160, 5)]   // still gaining
        [InlineData(150, 162, 160, 0)]   // passed when gaining
        [InlineData(180, 183, 180, -3)]  // maintaining, now above
        [InlineData(180, 178, 180, 2)]   // maintaining, now below
        public void PoundsToGoal_Depends_On_Weight_When_Goal_Was_Set(int first, int latest, int target, int expected)
        {
            var history = new WeightHistory(
                [Entry(10, latest), Entry(0, first)],
                [Goal(0, target)]);

            Assert.Equal(expected, history.PoundsToGoal);
            Assert.Equal(latest - first, history.ChangeInPounds);
        }

        [Fact]
        public void Newest_Goal_Is_Current_And_Uses_The_Weight_At_Its_Start()
        {
            // Lost weight to 180, and then set a goal to gain some back
            var history = new WeightHistory(
                [Entry(0, 200), Entry(10, 180), Entry(20, 183)],
                [Goal(12, 185), Goal(0, 180)]);

            Assert.Equal(185, history.CurrentGoal!.TargetWeightInPounds);
            Assert.Equal(2, history.PoundsToGoal);
        }

        [Fact]
        public void Goal_Set_Before_The_First_Weigh_In_Uses_The_First_Weigh_In()
        {
            var history = new WeightHistory([Entry(5, 200), Entry(6, 199)], [Goal(0, 180)]);

            Assert.Equal(-19, history.PoundsToGoal);
        }

        [Fact]
        public void Missing_Entries_Or_Goals_Leave_The_Summary_Empty()
        {
            Assert.Null(new WeightHistory([], [Goal(0, 180)]).PoundsToGoal);
            Assert.Null(new WeightHistory([], []).ChangeInPounds);
            Assert.Null(new WeightHistory([Entry(0, 200)], []).PoundsToGoal);
        }

        private static WeightEntry Entry(int day, decimal weight) => new() { Date = _day1.AddDays(day), WeightInPounds = weight };

        private static WeightGoal Goal(int day, decimal weight) => new() { StartDate = _day1.AddDays(day), TargetWeightInPounds = weight };
    }
}
