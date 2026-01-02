using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Data.Sqlite;

namespace HabitLogger
{
    /// <summary>
    /// Interaction logic for Logger.xaml
    /// </summary>
    public partial class Logger : Window
    {
        public Logger()
        {
            InitializeComponent();

            var dt = new DataTable();
            using (var conn = new SqliteConnection("Data Source=habits.db"))
            {
                conn.Open();

                string sql = "SELECT * FROM Habits";
                using (var cmd = new SqliteCommand(sql, conn)) using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);

                }

                allHabits.ItemsSource = dt.DefaultView;
            }
        }
    }
}
