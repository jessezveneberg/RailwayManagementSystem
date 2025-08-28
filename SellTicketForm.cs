using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RailwayManagementSystem
{
    public partial class SellTicketForm : Form
    {
        public Passenger CreatedPassenger { get; private set; }
        private List<Train> trains;

        private ComboBox trainComboBox;
        private ComboBox carriageComboBox;
        private ComboBox seatComboBox;
        private TextBox passengerNameTextBox;
        private Label priceLabel;

        public SellTicketForm(List<Train> trains)
        {
            this.trains = trains ?? throw new ArgumentNullException(nameof(trains));
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Продаж квитка";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            // Ініціалізація елементів управління
            InitializeControls();

            // Заповнення даними
            PopulateTrainComboBox();
            UpdateCarriagesComboBox();
            UpdateSeatsComboBox();
            UpdatePrice();
        }

        private void InitializeControls()
        {
            // Поїзд
            var trainLabel = new Label
            {
                Text = "Поїзд:",
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(trainLabel);

            trainComboBox = new ComboBox
            {
                Location = new Point(150, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            trainComboBox.SelectedIndexChanged += TrainComboBox_SelectedIndexChanged;
            this.Controls.Add(trainComboBox);

            // Вагон
            var carriageLabel = new Label
            {
                Text = "Вагон:",
                Location = new Point(20, 60),
                AutoSize = true
            };
            this.Controls.Add(carriageLabel);

            carriageComboBox = new ComboBox
            {
                Location = new Point(150, 60),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            carriageComboBox.SelectedIndexChanged += CarriageComboBox_SelectedIndexChanged;
            this.Controls.Add(carriageComboBox);

            // Місце
            var seatLabel = new Label
            {
                Text = "Місце:",
                Location = new Point(20, 100),
                AutoSize = true
            };
            this.Controls.Add(seatLabel);

            seatComboBox = new ComboBox
            {
                Location = new Point(150, 100),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Number"
            };
            this.Controls.Add(seatComboBox);

            // ПІБ пасажира
            var passengerLabel = new Label
            {
                Text = "ПІБ пасажира:",
                Location = new Point(20, 140),
                AutoSize = true
            };
            this.Controls.Add(passengerLabel);

            passengerNameTextBox = new TextBox
            {
                Location = new Point(150, 140),
                Width = 200
            };
            this.Controls.Add(passengerNameTextBox);

            // Ціна
            var priceTitleLabel = new Label
            {
                Text = "Ціна квитка:",
                Location = new Point(20, 180),
                AutoSize = true
            };
            this.Controls.Add(priceTitleLabel);

            priceLabel = new Label
            {
                Location = new Point(150, 180),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Text = "---"
            };
            this.Controls.Add(priceLabel);

            // Кнопки
            var okButton = new Button
            {
                Text = "Продати",
                Location = new Point(150, 220),
                Width = 100
            };
            okButton.Click += OkButton_Click;
            this.Controls.Add(okButton);

            var cancelButton = new Button
            {
                Text = "Скасувати",
                Location = new Point(260, 220),
                Width = 100
            };
            cancelButton.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancelButton);
        }

        private void PopulateTrainComboBox()
        {
            trainComboBox.Items.Clear();
            foreach (var train in trains)
            {
                trainComboBox.Items.Add(new { Display = $"№{train.Number} - {train.Route?.Name}", Train = train });
            }
            trainComboBox.DisplayMember = "Display";
            if (trainComboBox.Items.Count > 0) trainComboBox.SelectedIndex = 0;
        }

        private void UpdateCarriagesComboBox()
        {
            carriageComboBox.Items.Clear();

            if (trainComboBox.SelectedIndex >= 0 && trainComboBox.SelectedIndex < trains.Count)
            {
                var selectedTrain = trains[trainComboBox.SelectedIndex];
                foreach (var carriage in selectedTrain.Carriages)
                {
                    carriageComboBox.Items.Add(new { Display = $"Вагон {carriage.Number} ({carriage.Type})", Carriage = carriage });
                }
                carriageComboBox.DisplayMember = "Display";
                if (carriageComboBox.Items.Count > 0) carriageComboBox.SelectedIndex = 0;
            }
        }

        private void UpdateSeatsComboBox()
        {
            seatComboBox.Items.Clear();

            if (trainComboBox.SelectedIndex >= 0 && trainComboBox.SelectedIndex < trains.Count &&
                carriageComboBox.SelectedIndex >= 0 && carriageComboBox.SelectedIndex < trains[trainComboBox.SelectedIndex].Carriages.Count)
            {
                var selectedCarriage = trains[trainComboBox.SelectedIndex].Carriages[carriageComboBox.SelectedIndex];
                foreach (var seat in selectedCarriage.Seats)
                {
                    if (!seat.IsOccupied)
                    {
                        seatComboBox.Items.Add(seat);
                    }
                }
                if (seatComboBox.Items.Count > 0) seatComboBox.SelectedIndex = 0;
            }
            UpdatePrice();
        }

        private void UpdatePrice()
        {
            if (priceLabel == null) return;

            if (trainComboBox.SelectedIndex >= 0 && trainComboBox.SelectedIndex < trains.Count &&
                carriageComboBox.SelectedIndex >= 0 && carriageComboBox.SelectedIndex < trains[trainComboBox.SelectedIndex].Carriages.Count &&
                seatComboBox.SelectedIndex >= 0 && seatComboBox.SelectedIndex < seatComboBox.Items.Count)
            {
                var selectedTrain = trains[trainComboBox.SelectedIndex];
                var selectedCarriage = selectedTrain.Carriages[carriageComboBox.SelectedIndex];
                var selectedSeat = (Seat)seatComboBox.SelectedItem;

                decimal price = selectedTrain.CalculateTicketPrice(selectedCarriage.Number, selectedSeat.Number);
                priceLabel.Text = price.ToString("C");
            }
            else
            {
                priceLabel.Text = "---";
            }
        }

        private void TrainComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCarriagesComboBox();
        }

        private void CarriageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSeatsComboBox();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(passengerNameTextBox.Text))
            {
                MessageBox.Show("Введіть ПІБ пасажира", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (trainComboBox.SelectedIndex == -1 || carriageComboBox.SelectedIndex == -1 || seatComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть поїзд, вагон та місце", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var selectedTrain = trains[trainComboBox.SelectedIndex];
                var selectedCarriage = selectedTrain.Carriages[carriageComboBox.SelectedIndex];
                var selectedSeat = (Seat)seatComboBox.SelectedItem;

                selectedSeat.IsOccupied = true;

                CreatedPassenger = new Passenger
                {
                    FullName = passengerNameTextBox.Text,
                    Ticket = new Ticket
                    {
                        Train = selectedTrain,
                        Carriage = selectedCarriage,
                        Seat = selectedSeat,
                        Price = selectedTrain.CalculateTicketPrice(selectedCarriage.Number, selectedSeat.Number),
                        PurchaseDate = DateTime.Now
                    }
                };

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}