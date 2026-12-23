using Microsoft.EntityFrameworkCore;
using ExerciseTrackingAnalytics.Models;

namespace ExerciseTrackingAnalytics.Data.Repositories
{
    public class WeightRepository : IWeightRepository
    {
        private readonly ApplicationDbContext _db;

        public WeightRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<WeightEntry>> GetEntriesAsync(Guid userId)
        {
            return await _db
                .WeightEntries!
                .AsNoTracking()
                .Where(e => e.OwnerUserId == userId)
                .OrderBy(e => e.Date)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<WeightGoal>> GetGoalsAsync(Guid userId)
        {
            return await _db
                .WeightGoals!
                .AsNoTracking()
                .Where(g => g.OwnerUserId == userId)
                .OrderBy(g => g.StartDate)
                .ToArrayAsync();
        }

        public async Task SaveEntryAsync(Guid userId, DateOnly date, TimeSpan? timeOfDay, decimal weightInPounds)
        {
            var entry = await _db.WeightEntries!.FirstOrDefaultAsync(e => e.OwnerUserId == userId && e.Date == date);

            if (entry == null)
            {
                entry = new WeightEntry() { OwnerUserId = userId, Date = date };
                _db.WeightEntries!.Add(entry);
            }

            entry.TimeOfDay = timeOfDay;
            entry.WeightInPounds = weightInPounds;
            await _db.SaveChangesAsync();
        }

        public async Task SaveGoalAsync(Guid userId, DateOnly startDate, DateOnly? targetDate, decimal targetWeightInPounds)
        {
            var goal = await _db.WeightGoals!.FirstOrDefaultAsync(g => g.OwnerUserId == userId && g.StartDate == startDate);

            if (goal == null)
            {
                goal = new WeightGoal() { OwnerUserId = userId, StartDate = startDate };
                _db.WeightGoals!.Add(goal);
            }

            goal.TargetDate = targetDate;
            goal.TargetWeightInPounds = targetWeightInPounds;
            await _db.SaveChangesAsync();
        }

        public async Task<bool> DeleteEntryAsync(Guid userId, DateOnly date)
        {
            return await _db.WeightEntries!.Where(e => e.OwnerUserId == userId && e.Date == date).ExecuteDeleteAsync() > 0;
        }

        public async Task<bool> DeleteGoalAsync(Guid userId, DateOnly startDate)
        {
            return await _db.WeightGoals!.Where(g => g.OwnerUserId == userId && g.StartDate == startDate).ExecuteDeleteAsync() > 0;
        }
    }
}
