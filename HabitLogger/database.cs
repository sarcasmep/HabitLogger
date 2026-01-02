using Microsoft.Data.Sqlite;
using System.IO;
using System.Windows.Markup;

public static class DatabaseInitializer
{
    /// <summary>
    /// Initialise database and pre-populate with habits for demo purposes
    /// </summary>
    public static void Initialize()
    {
        using (var conn = new SqliteConnection("Data Source=habits.db"))
        {
            conn.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Habits (
                               Id INTEGER PRIMARY KEY AUTOINCREMENT,
                               Type TEXT NOT NULL,
                               Frequency INTEGER,
                               Description TEXT,
                               Overdue INTEGER NOT NULL
                           );";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            string sql_insert = @" INSERT INTO Habits (Type, Frequency, Overdue) VALUES ('Water', 2, 1); ";

            using (var cmd = new SqliteCommand(sql_insert, conn))
            { 
                cmd.ExecuteNonQuery(); 
            }
        }
    }
}
