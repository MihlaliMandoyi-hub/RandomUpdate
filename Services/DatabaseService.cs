using SQLite;
using RandomUpdate.Models;

namespace RandomUpdate.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _connection;

        private async Task InitAsync()
        {
            if (_connection is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "randomupdate.db3");
            _connection = new SQLiteAsyncConnection(dbPath);

            await _connection.CreateTableAsync<Habit>();
            await _connection.CreateTableAsync<HabitEntry>();
            await _connection.CreateTableAsync<MoodEntry>();
        }

        // ----- Habit methods -----

        public async Task<List<Habit>> GetActiveHabitsAsync()
        {
            await InitAsync();
            return await _connection!.Table<Habit>()
                .Where(h => !h.IsArchived)
                .ToListAsync();
        }

        public async Task<Habit?> GetHabitByIdAsync(int id)
        {
            await InitAsync();
            return await _connection!.Table<Habit>()
                .Where(h => h.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveHabitAsync(Habit habit)
        {
            await InitAsync();
            if (habit.Id != 0)
                return await _connection!.UpdateAsync(habit);

            return await _connection!.InsertAsync(habit);
        }

        public async Task<int> ArchiveHabitAsync(Habit habit)
        {
            await InitAsync();
            habit.IsArchived = true;
            return await _connection!.UpdateAsync(habit);
        }

        // ----- HabitEntry methods -----

        public async Task<List<HabitEntry>> GetHabitEntriesForDateAsync(DateTime date)
        {
            await InitAsync();
            return await _connection!.Table<HabitEntry>()
                .Where(e => e.Date == date.Date)
                .ToListAsync();
        }

        public async Task<List<HabitEntry>> GetHabitEntriesInRangeAsync(DateTime start, DateTime endExclusive)
        {
            await InitAsync();
            return await _connection!.Table<HabitEntry>()
                .Where(e => e.Date >= start.Date && e.Date < endExclusive.Date)
                .ToListAsync();
        }

        public async Task<int> SaveHabitEntryAsync(HabitEntry entry)
        {
            await InitAsync();
            entry.Date = entry.Date.Date;
            if (entry.Id != 0)
                return await _connection!.UpdateAsync(entry);

            return await _connection!.InsertAsync(entry);
        }

        // Counts consecutive completed days working backward from today.
        // Stops at the first day that's missing or not completed.
        public async Task<int> GetCurrentStreakAsync(int habitId)
        {
            await InitAsync();

            var allEntries = await _connection!.Table<HabitEntry>()
                .Where(e => e.HabitId == habitId && e.IsCompleted)
                .ToListAsync();

            var completedDates = new HashSet<DateTime>(allEntries.Select(e => e.Date));

            int streak = 0;
            var checkDate = DateTime.Today;

            while (completedDates.Contains(checkDate))
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }

            return streak;
        }

        // ----- MoodEntry methods -----

        public async Task<MoodEntry?> GetMoodEntryForDateAsync(DateTime date)
        {
            await InitAsync();
            return await _connection!.Table<MoodEntry>()
                .Where(m => m.Date == date.Date)
                .FirstOrDefaultAsync();
        }

        public async Task<List<MoodEntry>> GetMoodEntriesInRangeAsync(DateTime start, DateTime endExclusive)
        {
            await InitAsync();
            return await _connection!.Table<MoodEntry>()
                .Where(m => m.Date >= start.Date && m.Date < endExclusive.Date)
                .ToListAsync();
        }

        public async Task<int> SaveMoodEntryAsync(MoodEntry entry)
        {
            await InitAsync();
            entry.Date = entry.Date.Date;
            if (entry.Id != 0)
                return await _connection!.UpdateAsync(entry);

            return await _connection!.InsertAsync(entry);
        }
    }
}