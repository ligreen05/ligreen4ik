using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace RideShareApp_DB
{
    public partial class MainForm : Form
    {
        private SQLiteConnection conn;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            conn = new SQLiteConnection("Data Source=Поездки.db;Version=3;");
            conn.Open();
            CreateTables();
            LoadRides();
        }

        private void CreateTables()
        {
            using (var cmd = new SQLiteCommand(conn))
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Поездки (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Машина TEXT,
                    Откуда TEXT,
                    Куда TEXT,
                    Дата TEXT,
                    Места INTEGER
                );";
                cmd.ExecuteNonQuery();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var cmd = new SQLiteCommand(conn))
            {
                cmd.CommandText = "INSERT INTO Поездки(Машина, Откуда, Куда, Дата, Места) VALUES(@d, @f, @t, @dt, @s)";
                cmd.Parameters.AddWithValue("@d", txtDriver.Text);
                cmd.Parameters.AddWithValue("@f", txtFrom.Text);
                cmd.Parameters.AddWithValue("@t", txtTo.Text);
                cmd.Parameters.AddWithValue("@dt", dtDate.Value.ToShortDateString());
                cmd.Parameters.AddWithValue("@s", numSeats.Value);
                cmd.ExecuteNonQuery();
            }
            LoadRides();
        }

        private void LoadRides()
        {
            using (var da = new SQLiteDataAdapter("SELECT * FROM Поездки", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                grid.DataSource = dt;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count > 0)
            {
                // Получаем id выбранной поездки
                int id = Convert.ToInt32(grid.SelectedRows[0].Cells["id"].Value);

                using (var cmd = new SQLiteCommand(conn))
                {
                    cmd.CommandText = "DELETE FROM Поездки WHERE id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // Обновляем таблицу
                LoadRides();
            }
            else
            {
                MessageBox.Show("Выберите поездку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}

