using System;
using System.Drawing;
using System.Windows.Forms;

namespace RideShareApp_Simulation
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtDriver;
        private TextBox txtFrom;
        private TextBox txtTo;
        private DateTimePicker dtDate;
        private NumericUpDown numSeats;
        private Button btnAdd;
        private Button btnExperiment;
        private DataGridView grid;
        private TextBox txtResult;
        private Button btnDelete;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.txtDriver = new TextBox();
            this.txtFrom = new TextBox();
            this.txtTo = new TextBox();
            this.dtDate = new DateTimePicker();
            this.numSeats = new NumericUpDown();
            this.btnAdd = new Button();
            this.btnExperiment = new Button();
            this.grid = new DataGridView();
            this.txtResult = new TextBox();

            // Labels
            Label lblDriver = new Label() { Text = "Водитель:", Location = new Point(12, 0), Size = new Size(100, 20) };
            Label lblFrom = new Label() { Text = "Откуда:", Location = new Point(12, 40), Size = new Size(100, 20) };
            Label lblTo = new Label() { Text = "Куда:", Location = new Point(12, 80), Size = new Size(100, 20) };
            Label lblDate = new Label() { Text = "Дата:", Location = new Point(12, 120), Size = new Size(100, 20) };
            Label lblSeats = new Label() { Text = "Мест:", Location = new Point(12, 160), Size = new Size(100, 20) };

            // TextBoxes и другие контролы
            this.txtDriver.Location = new Point(12, 20); this.txtDriver.Size = new Size(150, 20);
            this.txtFrom.Location = new Point(12, 60); this.txtFrom.Size = new Size(150, 20);
            this.txtTo.Location = new Point(12, 100); this.txtTo.Size = new Size(150, 20);
            this.dtDate.Location = new Point(12, 140); this.dtDate.Size = new Size(150, 20);
            this.numSeats.Location = new Point(12, 180); this.numSeats.Minimum = 1; this.numSeats.Maximum = 10;

            this.btnAdd.Location = new Point(12, 220); this.btnAdd.Size = new Size(150, 30); this.btnAdd.Text = "Добавить поездку"; this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
            this.btnExperiment.Location = new Point(12, 260); this.btnExperiment.Size = new Size(150, 30); this.btnExperiment.Text = "Вычислить статистику"; this.btnExperiment.Click += new EventHandler(this.btnExperiment_Click);

            this.grid.Location = new Point(220, 12); this.grid.Size = new Size(500, 200);
            this.txtResult.Location = new Point(220, 220); this.txtResult.Size = new Size(500, 120); this.txtResult.Multiline = true; this.txtResult.ScrollBars = ScrollBars.Vertical; this.txtResult.ReadOnly = true;

            // MainForm
            this.ClientSize = new Size(740, 360);
            this.Controls.Add(lblDriver); this.Controls.Add(lblFrom); this.Controls.Add(lblTo); this.Controls.Add(lblDate); this.Controls.Add(lblSeats);
            this.Controls.Add(this.txtDriver); this.Controls.Add(this.txtFrom); this.Controls.Add(this.txtTo); this.Controls.Add(this.dtDate); this.Controls.Add(this.numSeats);
            this.Controls.Add(this.btnAdd); this.Controls.Add(this.btnExperiment); this.Controls.Add(this.grid); this.Controls.Add(this.txtResult);
            this.Text = "Симулятор поиска попутчиков";
            // Кнопка удалить поездку
            this.btnDelete = new Button();
            this.btnDelete.Location = new Point(12, 300);
            this.btnDelete.Size = new Size(150, 30);
            this.btnDelete.Text = "Удалить поездку";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            this.Controls.Add(this.btnDelete);

        }
    }
}
