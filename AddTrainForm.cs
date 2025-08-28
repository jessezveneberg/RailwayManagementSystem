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
    public partial class AddTrainForm : Form
    {
        public Train CreatedTrain { get; private set; }

        private ComboBox typeComboBox;
        private TextBox numberTextBox;
        private TextBox capacityTextBox;
        private ComboBox routeComboBox;

        public AddTrainForm(List<Route> routes)
        {
            InitializeUI(routes);
        }

        private void InitializeUI(List<Route> routes)
        {
            this.Text = "Додати новий поїзд";
            this.Size = new Size(400, 300);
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
            typeComboBox.SelectedIndex = 0;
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
                Width = 200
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
                Width = 200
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
            }
            if (routeComboBox.Items.Count > 0) routeComboBox.SelectedIndex = 0;
            this.Controls.Add(routeComboBox);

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

            CreatedTrain = new PassengerTrain
            {
                Number = number,
                Capacity = capacity
            };

            this.DialogResult = DialogResult.OK;
        }
    }

}
