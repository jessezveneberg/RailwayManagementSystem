using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RailwayManagementSystem
{
    public partial class AddRouteForm : Form
    {
        public Route CreatedRoute { get; private set; }

        private TextBox nameTextBox;
        private TextBox stationsTextBox;
        private DateTimePicker departurePicker;
        private DateTimePicker arrivalPicker;

        public AddRouteForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Додати новий маршрут";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            var nameLabel = new Label
            {
                Text = "Назва маршруту:",
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(nameLabel);

            nameTextBox = new TextBox
            {
                Location = new Point(150, 20),
                Width = 200
            };
            this.Controls.Add(nameTextBox);

            var stationsLabel = new Label
            {
                Text = "Станції (через кому):",
                Location = new Point(20, 60),
                AutoSize = true
            };
            this.Controls.Add(stationsLabel);

            stationsTextBox = new TextBox
            {
                Location = new Point(150, 60),
                Width = 200
            };
            this.Controls.Add(stationsTextBox);

            var departureLabel = new Label
            {
                Text = "Час відправлення:",
                Location = new Point(20, 100),
                AutoSize = true
            };
            this.Controls.Add(departureLabel);

            departurePicker = new DateTimePicker
            {
                Location = new Point(150, 100),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            this.Controls.Add(departurePicker);

            var arrivalLabel = new Label
            {
                Text = "Час прибуття:",
                Location = new Point(20, 140),
                AutoSize = true
            };
            this.Controls.Add(arrivalLabel);

            arrivalPicker = new DateTimePicker
            {
                Location = new Point(150, 140),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            this.Controls.Add(arrivalPicker);

            var okButton = new Button
            {
                Text = "Додати",
                Location = new Point(150, 200),
                Width = 100
            };
            okButton.Click += OkButton_Click;
            this.Controls.Add(okButton);

            var cancelButton = new Button
            {
                Text = "Скасувати",
                Location = new Point(260, 200),
                Width = 100
            };
            cancelButton.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancelButton);
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введіть назву маршруту", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(stationsTextBox.Text))
            {
                MessageBox.Show("Введіть станції маршруту", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (departurePicker.Value >= arrivalPicker.Value)
            {
                MessageBox.Show("Час прибуття повинен бути пізніше часу відправлення", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedRoute = new Route
            {
                Name = nameTextBox.Text,
                Stations = new List<string>(stationsTextBox.Text.Split(',')),
                DepartureTime = departurePicker.Value,
                ArrivalTime = arrivalPicker.Value
            };

            this.DialogResult = DialogResult.OK;
        }
    }

}
