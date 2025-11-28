using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace RideShareApp_Simulation
{
    public partial class MainForm : Form
    {
        private List<Ride> rides = new List<Ride>();

        public MainForm()
        {
            InitializeComponent();
        }

        // Добавление поездки
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Ride ride = new Ride()
            {
                Driver = txtDriver.Text,
                From = txtFrom.Text,
                To = txtTo.Text,
                Date = dtDate.Value,
                Seats = (int)numSeats.Value
            };

            rides.Add(ride);
            LoadRides();
        }

        // Загрузка поездок в DataGridView
        private void LoadRides()
        {
            var dt = new DataTable();
            dt.Columns.Add("Водитель");
            dt.Columns.Add("Откуда");
            dt.Columns.Add("Куда");
            dt.Columns.Add("Дата");
            dt.Columns.Add("Мест");

            foreach (var r in rides)
            {
                dt.Rows.Add(r.Driver, r.From, r.To, r.Date.ToShortDateString(), r.Seats);
            }

            grid.DataSource = dt;
        }

        // Вычислительный эксперимент
        private void btnExperiment_Click(object sender, EventArgs e)
        {
            if (rides.Count == 0)
            {
                MessageBox.Show("Нет поездок для анализа!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int totalSeats = rides.Sum(r => r.Seats);
            double averageSeats = rides.Average(r => r.Seats);

            var grouped = rides.GroupBy(r => new { r.From, r.To })
                               .Select(g => new { Route = $"{g.Key.From} -> {g.Key.To}", Count = g.Count() });

            string result = $"Всего мест: {totalSeats}\r\nСреднее количество мест: {averageSeats:F2}\r\n\r\nПо маршрутам:\r\n";

            foreach (var g in grouped)
            {
                result += $"{g.Route}: {g.Count} поездок\r\n";
            }

            txtResult.Text = result;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count > 0)
            {
                int index = grid.SelectedRows[0].Index;

                if (index >= 0 && index < rides.Count)
                {
                    rides.RemoveAt(index); // удаляем поездку из списка
                    LoadRides(); // обновляем таблицу
                }
            }
            else
            {
                MessageBox.Show("Выберите поездку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }

    public class Ride
    {
        public string Driver { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime Date { get; set; }
        public int Seats { get; set; }
    }
}
