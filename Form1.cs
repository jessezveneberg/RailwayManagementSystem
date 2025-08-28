using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RailwayManagementSystem
{
    public partial class Form1 : Form
    {
        private List<Train> trains = new List<Train>();
        private List<Passenger> passengers = new List<Passenger>();
        private List<Route> routes = new List<Route>();

        private TabControl tabControl;
        private DataGridView trainsGridView;
        private DataGridView routesGridView;
        private DataGridView ticketsGridView;
        private DataGridView reportsGridView;

        public Form1()
        {
            InitializeUI();
            InitializeSampleData();
        }

        private void InitializeUI()
        {
            this.Text = "Система управління залізничними перевезеннями";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Створення TabControl
            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(860, 540),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(tabControl);

            // Вкладка "Поїзди"
            InitializeTrainsTab();

            // Вкладка "Маршрути"
            InitializeRoutesTab();

            // Вкладка "Квитки"
            InitializeTicketsTab();

            // Вкладка "Звіти"
            InitializeReportsTab();

            UpdateDataGridViews();
        }

        private void InitializeTrainsTab()
        {
            var trainsTab = new TabPage("Поїзди");
            tabControl.TabPages.Add(trainsTab);

            trainsGridView = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(820, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            trainsTab.Controls.Add(trainsGridView);

            var addTrainBtn = new Button
            {
                Text = "Додати поїзд",
                Location = new Point(10, 420),
                Size = new Size(120, 30)
            };
            addTrainBtn.Click += AddTrainBtn_Click;
            trainsTab.Controls.Add(addTrainBtn);

            var editTrainBtn = new Button
            {
                Text = "Редагувати",
                Location = new Point(140, 420),
                Size = new Size(120, 30)
            };
            editTrainBtn.Click += EditTrainBtn_Click;
            trainsTab.Controls.Add(editTrainBtn);

            var deleteTrainBtn = new Button
            {
                Text = "Видалити",
                Location = new Point(270, 420),
                Size = new Size(120, 30)
            };
            deleteTrainBtn.Click += DeleteTrainBtn_Click;
            trainsTab.Controls.Add(deleteTrainBtn);
        }

        private void InitializeRoutesTab()
        {
            var routesTab = new TabPage("Маршрути");
            tabControl.TabPages.Add(routesTab);

            routesGridView = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(820, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            routesTab.Controls.Add(routesGridView);

            var addRouteBtn = new Button
            {
                Text = "Додати маршрут",
                Location = new Point(10, 420),
                Size = new Size(120, 30)
            };
            addRouteBtn.Click += AddRouteBtn_Click;
            routesTab.Controls.Add(addRouteBtn);
        }

        private void InitializeTicketsTab()
        {
            var ticketsTab = new TabPage("Квитки");
            tabControl.TabPages.Add(ticketsTab);

            ticketsGridView = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(820, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ticketsTab.Controls.Add(ticketsGridView);

            var sellTicketBtn = new Button
            {
                Text = "Продати квиток",
                Location = new Point(10, 420),
                Size = new Size(120, 30)
            };
            sellTicketBtn.Click += SellTicketBtn_Click;
            ticketsTab.Controls.Add(sellTicketBtn);

            var returnTicketBtn = new Button
            {
                Text = "Повернути квиток",
                Location = new Point(140, 420),
                Size = new Size(120, 30)
            };
            returnTicketBtn.Click += ReturnTicketBtn_Click;
            ticketsTab.Controls.Add(returnTicketBtn);
        }

        private void InitializeReportsTab()
        {
            var reportsTab = new TabPage("Звіти");
            tabControl.TabPages.Add(reportsTab);

            var reportLabel = new Label
            {
                Text = "Звіти про заповненість поїздів",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            reportsTab.Controls.Add(reportLabel);

            reportsGridView = new DataGridView
            {
                Location = new Point(10, 40),
                Size = new Size(820, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            reportsTab.Controls.Add(reportsGridView);

            var refreshBtn = new Button
            {
                Text = "Оновити звіти",
                Location = new Point(10, 450),
                Size = new Size(120, 30)
            };
            refreshBtn.Click += (s, e) => UpdateReportsGridView();
            reportsTab.Controls.Add(refreshBtn);
        }

        private void InitializeSampleData()
        {
            // Додаємо маршрути
            var route1 = new Route
            {
                Name = "Київ - Львів",
                Stations = new List<string> { "Київ", "Житомир", "Рівне", "Львів" },
                DepartureTime = DateTime.Now.AddDays(1),
                ArrivalTime = DateTime.Now.AddDays(1).AddHours(5)
            };

            var route2 = new Route
            {
                Name = "Одеса - Харків",
                Stations = new List<string> { "Одеса", "Київ", "Полтава", "Харків" },
                DepartureTime = DateTime.Now.AddDays(2),
                ArrivalTime = DateTime.Now.AddDays(2).AddHours(8)
            };

            routes.Add(route1);
            routes.Add(route2);

            // Додаємо поїзди
            var train1 = new PassengerTrain
            {
                Number = 123,
                Capacity = 200,
                Route = route1
            };

            train1.Carriages.Add(new Carriage(1, "Плацкарт", 36));
            train1.Carriages.Add(new Carriage(2, "Купе", 18));

            var train2 = new PassengerTrain
            {
                Number = 456,
                Capacity = 150,
                Route = route2
            };

            train2.Carriages.Add(new Carriage(1, "Люкс", 12));
            train2.Carriages.Add(new Carriage(2, "Купе", 18));

            trains.Add(train1);
            trains.Add(train2);

            // Додаємо тестові квитки
            passengers.Add(new Passenger
            {
                FullName = "Іванов Іван Іванович",
                Ticket = new Ticket
                {
                    Train = train1,
                    Carriage = train1.Carriages[0],
                    Seat = train1.Carriages[0].Seats[0],
                    Price = 500,
                    PurchaseDate = DateTime.Now
                }
            });
            train1.Carriages[0].Seats[0].IsOccupied = true;

            UpdateDataGridViews();
            UpdateReportsGridView();
        }

        private void UpdateDataGridViews()
        {
            // Оновлення таблиці поїздів
            var trainTable = new DataTable();
            trainTable.Columns.Add("Номер");
            trainTable.Columns.Add("Тип");
            trainTable.Columns.Add("Місткість");
            trainTable.Columns.Add("Маршрут");

            foreach (var train in trains)
            {
                trainTable.Rows.Add(train.Number, train.Type, train.Capacity, train.Route?.Name);
            }

            trainsGridView.DataSource = trainTable;

            // Оновлення таблиці маршрутів
            var routeTable = new DataTable();
            routeTable.Columns.Add("Назва");
            routeTable.Columns.Add("Станції");
            routeTable.Columns.Add("Відправлення");
            routeTable.Columns.Add("Прибуття");

            foreach (var route in routes)
            {
                routeTable.Rows.Add(
                    route.Name,
                    string.Join(", ", route.Stations),
                    route.DepartureTime.ToString("g"),
                    route.ArrivalTime.ToString("g"));
            }

            routesGridView.DataSource = routeTable;

            UpdateTicketsGridView();
        }

        private void UpdateTicketsGridView()
        {
            var ticketTable = new DataTable();
            ticketTable.Columns.Add("Пасажир");
            ticketTable.Columns.Add("Поїзд");
            ticketTable.Columns.Add("Вагон");
            ticketTable.Columns.Add("Місце");
            ticketTable.Columns.Add("Ціна");
            ticketTable.Columns.Add("Дата покупки");

            foreach (var passenger in passengers)
            {
                if (passenger.Ticket != null)
                {
                    ticketTable.Rows.Add(
                        passenger.FullName,
                        passenger.Ticket.Train.Number,
                        passenger.Ticket.Carriage.Number,
                        passenger.Ticket.Seat.Number,
                        passenger.Ticket.Price.ToString("C"),
                        passenger.Ticket.PurchaseDate.ToString("g"));
                }
            }

            ticketsGridView.DataSource = ticketTable;
        }

        private void UpdateReportsGridView()
        {
            var reportTable = new DataTable();
            reportTable.Columns.Add("Поїзд");
            reportTable.Columns.Add("Маршрут");
            reportTable.Columns.Add("Кількість вагонів");
            reportTable.Columns.Add("Всього місць");
            reportTable.Columns.Add("Заброньовано");
            reportTable.Columns.Add("Вільних");
            reportTable.Columns.Add("Заповненість (%)");

            foreach (var train in trains)
            {
                int totalSeats = 0;
                int occupiedSeats = 0;

                foreach (var carriage in train.Carriages)
                {
                    totalSeats += carriage.Seats.Count;
                    occupiedSeats += carriage.Seats.Count(s => s.IsOccupied);
                }

                int freeSeats = totalSeats - occupiedSeats;
                double occupancyRate = totalSeats > 0 ? Math.Round((double)occupiedSeats / totalSeats * 100, 2) : 0;

                reportTable.Rows.Add(
                    train.Number,
                    train.Route?.Name,
                    train.Carriages.Count,
                    totalSeats,
                    occupiedSeats,
                    freeSeats,
                    $"{occupancyRate}%"
                );
            }

            reportsGridView.DataSource = reportTable;
        }

        private void AddTrainBtn_Click(object sender, EventArgs e)
        {
            var form = new AddTrainForm(routes);
            if (form.ShowDialog() == DialogResult.OK)
            {
                trains.Add(form.CreatedTrain);
                UpdateDataGridViews();
                UpdateReportsGridView();
            }
        }

        private void EditTrainBtn_Click(object sender, EventArgs e)
        {
            if (trainsGridView.SelectedRows.Count == 0) return;

            int selectedIndex = trainsGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < trains.Count)
            {
                var form = new EditTrainForm(trains[selectedIndex], routes);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    UpdateDataGridViews();
                    UpdateReportsGridView();
                }
            }
        }

        private void DeleteTrainBtn_Click(object sender, EventArgs e)
        {
            if (trainsGridView.SelectedRows.Count == 0) return;

            int selectedIndex = trainsGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < trains.Count)
            {
                trains.RemoveAt(selectedIndex);
                UpdateDataGridViews();
                UpdateReportsGridView();
            }
        }

        private void AddRouteBtn_Click(object sender, EventArgs e)
        {
            var form = new AddRouteForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                routes.Add(form.CreatedRoute);
                UpdateDataGridViews();
            }
        }

        private void SellTicketBtn_Click(object sender, EventArgs e)
        {
            if (trains.Count == 0)
            {
                MessageBox.Show("Немає доступних поїздів", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form = new SellTicketForm(trains);
            if (form.ShowDialog() == DialogResult.OK)
            {
                passengers.Add(form.CreatedPassenger);
                UpdateTicketsGridView();
                UpdateReportsGridView();
            }
        }

        private void ReturnTicketBtn_Click(object sender, EventArgs e)
        {
            if (ticketsGridView.SelectedRows.Count == 0) return;

            int selectedIndex = ticketsGridView.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < passengers.Count)
            {
                var ticket = passengers[selectedIndex].Ticket;
                if (ticket != null)
                {
                    ticket.Seat.IsOccupied = false;
                }
                passengers.RemoveAt(selectedIndex);
                UpdateTicketsGridView();
                UpdateReportsGridView();
            }
        }
    }
}
