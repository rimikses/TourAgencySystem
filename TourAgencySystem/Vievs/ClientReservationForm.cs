using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class ClientReservationForm : Form
    {
        private int tourId;
        private int clientId;
        private DataManager dataManager;
        private Tour selectedTour;
        private NumericUpDown nudPersons;
        private Label lblTotalPrice;
        private Button btnConfirm;
        private Button btnCancel;

        public ClientReservationForm(int tourId, int clientId, DataManager dataManager)
        {
            this.tourId = tourId;
            this.clientId = clientId;
            this.dataManager = dataManager;
            this.selectedTour = dataManager.LoadTours().FirstOrDefault(t => t.Id == tourId);

            if (selectedTour == null)
            {
                MessageBox.Show("Тур не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Бронирование тура";

            var lblTitle = new Label
            {
                Text = "БРОНИРОВАНИЕ ТУРА",
                Location = new Point(20, 20),
                Size = new Size(360, 30),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppColors.PrimaryColor
            };

            // Информация о туре
            var lblTourInfo = new Label
            {
                Text = $"Тур: {selectedTour.Name}\n" +
                      $"Страна: {selectedTour.Country}, Город: {selectedTour.City}\n" +
                      $"Даты: {selectedTour.StartDate.ToString("dd.MM.yyyy")} - {selectedTour.EndDate.ToString("dd.MM.yyyy")}\n" +
                      $"Цена за человека: {selectedTour.Price} руб.",
                Location = new Point(20, 60),
                Size = new Size(360, 80),
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // Количество человек
            var lblPersons = new Label
            {
                Text = "Количество человек:",
                Location = new Point(20, 150),
                Size = new Size(150, 25),
                Font = new Font("Arial", 10)
            };

            nudPersons = new NumericUpDown
            {
                Location = new Point(180, 150),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10),
                Minimum = 1,
                Maximum = Math.Min(10, selectedTour.AvailablePlaces),
                Value = 1
            };
            nudPersons.ValueChanged += NudPersons_ValueChanged;

            // Общая стоимость
            var lblTotal = new Label
            {
                Text = "Общая стоимость:",
                Location = new Point(20, 190),
                Size = new Size(150, 25),
                Font = new Font("Arial", 10)
            };

            lblTotalPrice = new Label
            {
                Text = $"{selectedTour.Price} руб.",
                Location = new Point(180, 190),
                Size = new Size(150, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = AppColors.SecondaryColor
            };

            // Доступно мест
            var lblAvailable = new Label
            {
                Text = $"Доступно мест: {selectedTour.AvailablePlaces}",
                Location = new Point(20, 230),
                Size = new Size(200, 25),
                Font = new Font("Arial", 10),
                ForeColor = selectedTour.AvailablePlaces > 0 ? Color.Green : Color.Red
            };

            // Кнопки
            btnConfirm = new Button
            {
                Text = "ПОДТВЕРДИТЬ БРОНИРОВАНИЕ",
                Location = new Point(50, 270),
                Size = new Size(300, 40),
                BackColor = AppColors.PrimaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(250, 320),
                Size = new Size(100, 25),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblTourInfo);
            this.Controls.Add(lblPersons);
            this.Controls.Add(nudPersons);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lblTotalPrice);
            this.Controls.Add(lblAvailable);
            this.Controls.Add(btnConfirm);
            this.Controls.Add(btnCancel);
        }

        private void NudPersons_ValueChanged(object sender, EventArgs e)
        {
            decimal total = selectedTour.Price * nudPersons.Value;
            lblTotalPrice.Text = $"{total} руб.";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            int personsCount = (int)nudPersons.Value;

            if (personsCount > selectedTour.AvailablePlaces)
            {
                MessageBox.Show($"Недостаточно мест. Доступно: {selectedTour.AvailablePlaces}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var reservations = dataManager.LoadReservations();
            var newReservation = new Reservation
            {
                Id = reservations.Count > 0 ? reservations.Max(r => r.Id) + 1 : 1,
                TourId = tourId,
                ClientId = clientId,
                PersonsCount = personsCount,
                TotalPrice = selectedTour.Price * personsCount,
                Status = ReservationStatus.Pending,
                Notes = "Бронирование создано клиентом",
                WorkerId = null, // Клиент создал сам
                ReservationDate = DateTime.Now
            };

            reservations.Add(newReservation);
            dataManager.SaveReservations(reservations);

            // Обновляем количество свободных мест
            var tours = dataManager.LoadTours();
            var tour = tours.FirstOrDefault(t => t.Id == tourId);
            if (tour != null)
            {
                tour.AvailablePlaces -= personsCount;
                dataManager.SaveTours(tours);
            }

            MessageBox.Show("Бронирование успешно создано! Ожидайте подтверждения от сотрудника.", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}