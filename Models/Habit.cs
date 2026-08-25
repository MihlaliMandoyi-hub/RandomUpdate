using SQLite;

namespace RandomUpdate.Models
{
    public class Habit
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ColorHex { get; set; } = "#6B8F71";

        public string IconGlyph { get; set; } = "⭐";

        public DateTime CreatedDate { get; set; } = DateTime.Today;

        public bool IsArchived { get; set; } = false;
    }
}