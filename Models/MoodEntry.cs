using SQLite;

namespace RandomUpdate.Models
{
    public class MoodEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public DateTime Date { get; set; }

        public int MoodScore { get; set; }

        public string? Note { get; set; }
    }
}