using System.Data;
using System.Windows;
using Microsoft.Data.Sqlite;

namespace HabitLogger
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();

            var dt = new DataTable();
            using (var conn = new SqliteConnection("Data Source=habits.db"))
            {
                conn.Open();

                string sql = "SELECT * FROM Habits WHERE Overdue=1";
                using (var cmd = new SqliteCommand(sql, conn)) using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);

                }

                overdueHabits.ItemsSource = dt.DefaultView;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Logger logger = new Logger();
            logger.Show();
        }
    }
}