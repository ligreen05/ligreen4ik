using System;
using System.Drawing;
using System.Windows.Forms;

namespace RideShareApp_DB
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
        private Button btnDelete;
        private DataGridView grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.numSeats = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblDriver = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDriver
            // 
            this.txtDriver.Location = new System.Drawing.Point(12, 20);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(150, 20);
            this.txtDriver.TabIndex = 6;
            // 
            // txtFrom
            // 
            this.txtFrom.Location = new System.Drawing.Point(12, 60);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(150, 20);
            this.txtFrom.TabIndex = 7;
            // 
            // txtTo
            // 
            this.txtTo.Location = new System.Drawing.Point(12, 100);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(150, 20);
            this.txtTo.TabIndex = 8;
            // 
            // dtDate
            // 
            this.dtDate.Location = new System.Drawing.Point(12, 140);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(150, 20);
            this.dtDate.TabIndex = 9;
            // 
            // numSeats
            // 
            this.numSeats.Location = new System.Drawing.Point(12, 180);
            this.numSeats.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numSeats.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSeats.Name = "numSeats";
            this.numSeats.Size = new System.Drawing.Size(120, 20);
            this.numSeats.TabIndex = 10;
            this.numSeats.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 220);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 30);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "Добавить поездку";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grid
            // 
            this.grid.Location = new System.Drawing.Point(220, 12);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(596, 300);
            this.grid.TabIndex = 12;
            // 
            // lblDriver
            // 
            this.lblDriver.Location = new System.Drawing.Point(12, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(100, 20);
            this.lblDriver.TabIndex = 1;
            this.lblDriver.Text = "Водитель:";
            // 
            // lblFrom
            // 
            this.lblFrom.Location = new System.Drawing.Point(12, 40);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(100, 20);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "Откуда:";
            // 
            // lblTo
            // 
            this.lblTo.Location = new System.Drawing.Point(12, 80);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(100, 20);
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "Куда:";
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(12, 120);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(100, 20);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Дата:";
            // 
            // lblSeats
            // 
            this.lblSeats.Location = new System.Drawing.Point(12, 160);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.Size = new System.Drawing.Size(100, 20);
            this.lblSeats.TabIndex = 5;
            this.lblSeats.Text = "Мест:";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(12, 260);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 30);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.Text = "Удалить поездку";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(828, 389);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblSeats);
            this.Controls.Add(this.txtDriver);
            this.Controls.Add(this.txtFrom);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.dtDate);
            this.Controls.Add(this.numSeats);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grid);
            this.Name = "MainForm";
            this.Text = "Сервис поиска попутчиков";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblDriver;
        private Label lblFrom;
        private Label lblTo;
        private Label lblDate;
        private Label lblSeats;
    }
}
