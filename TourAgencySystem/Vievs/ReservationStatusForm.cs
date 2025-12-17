using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class ReservationStatusForm : Form
    {
        private Reservation reservation;
        private DataManager dataManager;
        private ComboBox cmbStatus;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;

        public ReservationStatusForm(Reservation reservation, DataManager dataManager)
        {
            this.reservation = reservation;
            this.dataManager = dataManager;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Изменение статуса бронирования";

            var lblTitle = new Label
            {
                Text = "Изменение статуса бронирования",
                Location = new Point(20, 20),
                Size = new Size(360, 30),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppColors.PrimaryColor
            };

            var lblStatus = new Label
            {
                Text = "Статус:",
                Location = new Point(20, 70),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            cmbStatus = new ComboBox
            {
                Location = new Point(130, 70),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Ожидание", "Подтверждено", "Отменено", "Завершено" });
            cmbStatus.SelectedIndex = (int)reservation.Status - 1;

            var lblNotes = new Label
            {
                Text = "Примечания:",
                Location = new Point(20, 110),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtNotes = new TextBox
            {
                Location = new Point(130, 110),
                Size = new Size(230, 80),
                Font = new Font("Arial", 10),
                Multiline = true,
                Text = reservation.Notes
            };

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(130, 220),
                Size = new Size(100, 35),
                BackColor = AppColors.PrimaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(240, 220),
                Size = new Size(100, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(lblNotes);
            this.Controls.Add(txtNotes);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var newStatus = (ReservationStatus)(cmbStatus.SelectedIndex + 1);

            // Если меняем статус с Подтверждено на Отменено, возвращаем места
            if (reservation.Status == ReservationStatus.Confirmed && newStatus == ReservationStatus.Cancelled)
            {
                var tours = dataManager.LoadTours();
                var tour = tours.FirstOrDefault(t => t.Id == reservation.TourId);
                if (tour != null)
                {
                    tour.AvailablePlaces += reservation.PersonsCount;
                    dataManager.SaveTours(tours);
                }
            }
            // Если меняем статус с Ожидания на Подтверждено, проверяем доступность мест
            else if (reservation.Status == ReservationStatus.Pending && newStatus == ReservationStatus.Confirmed)
            {
                var tours = dataManager.LoadTours();
                var tour = tours.FirstOrDefault(t => t.Id == reservation.TourId);
                if (tour != null && reservation.PersonsCount > tour.AvailablePlaces)
                {
                    MessageBox.Show($"Недостаточно мест. Доступно: {tour.AvailablePlaces}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            reservation.Status = newStatus;
            reservation.Notes = txtNotes.Text;

            var reservations = dataManager.LoadReservations();
            dataManager.SaveReservations(reservations);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}