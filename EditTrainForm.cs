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
    public partial class EditTrainForm : Form
    {
        private Train trainToEdit;
        private List<Route> routes;
        private ComboBox typeComboBox;
        private TextBox numberTextBox;
        private TextBox capacityTextBox;
        private ComboBox routeComboBox;
        private DataGridView carriagesGridView;

        public EditTrainForm(Train train, List<Route> routes)
        {
            this.trainToEdit = train;
            this.routes = routes;
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Редагувати поїзд";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            var typeLabel = new Label
            {
                Text = "Тип поїзда:",
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(typeLabel);

            typeComboBox = new ComboBox
            {
                Location = new Point(150, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            typeComboBox.Items.AddRange(new object[] { "Пасажирський" });
            typeComboBox.SelectedItem = trainToEdit.Type;
            this.Controls.Add(typeComboBox);

            var numberLabel = new Label
            {
                Text = "Номер поїзда:",
                Location = new Point(20, 60),
                AutoSize = true
            };
            this.Controls.Add(numberLabel);

            numberTextBox = new TextBox
            {
                Location = new Point(150, 60),
                Width = 200,
                Text = trainToEdit.Number.ToString()
            };
            this.Controls.Add(numberTextBox);

            var capacityLabel = new Label
            {
                Text = "Місткість:",
                Location = new Point(20, 100),
                AutoSize = true
            };
            this.Controls.Add(capacityLabel);

            capacityTextBox = new TextBox
            {
                Location = new Point(150, 100),
                Width = 200,
                Text = trainToEdit.Capacity.ToString()
            };
            this.Controls.Add(capacityTextBox);

            var routeLabel = new Label
            {
                Text = "Маршрут:",
                Location = new Point(20, 140),
                AutoSize = true
            };
            this.Controls.Add(routeLabel);

            routeComboBox = new ComboBox
            {
                Location = new Point(150, 140),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var route in routes)
            {
                routeComboBox.Items.Add(route.Name);
                if (trainToEdit.Route != null && route.Name == trainToEdit.Route.Name)
                {
                    routeComboBox.SelectedItem = route.Name;
                }
            }
            if (routeComboBox.SelectedIndex == -1 && routeComboBox.Items.Count > 0)
                routeComboBox.SelectedIndex = 0;
            this.Controls.Add(routeComboBox);

            var carriagesLabel = new Label
            {
                Text = "Вагони:",
                Location = new Point(20, 180),
                AutoSize = true
            };
            this.Controls.Add(carriagesLabel);

            carriagesGridView = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(440, 120),
                ReadOnly = true
            };
            carriagesGridView.Columns.Add("Number", "Номер");
            carriagesGridView.Columns.Add("Type", "Тип");
            carriagesGridView.Columns.Add("Seats", "Місць");
            UpdateCarriagesGrid();
            this.Controls.Add(carriagesGridView);

            var okButton = new Button
            {
                Text = "Зберегти",
                Location = new Point(150, 330),
                Width = 100
            };
            okButton.Click += OkButton_Click;
            this.Controls.Add(okButton);

            var cancelButton = new Button
            {
                Text = "Скасувати",
                Location = new Point(260, 330),
                Width = 100
            };
            cancelButton.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancelButton);
        }

        private void UpdateCarriagesGrid()
        {
            carriagesGridView.Rows.Clear();
            foreach (var carriage in trainToEdit.Carriages)
            {
                carriagesGridView.Rows.Add(carriage.Number, carriage.Type, carriage.SeatCount);
            }
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(numberTextBox.Text, out int number))
            {
                MessageBox.Show("Введіть коректний номер поїзда", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(capacityTextBox.Text, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Введіть коректну місткість", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (routeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть маршрут", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            trainToEdit.Number = number;
            trainToEdit.Capacity = capacity;
            trainToEdit.Route = routes[routeComboBox.SelectedIndex];

            this.DialogResult = DialogResult.OK;
        }
    }
}
