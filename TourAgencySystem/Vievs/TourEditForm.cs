using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class TourEditForm : Form
    {
        private Tour tour;
        private DataManager dataManager;
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtCountry;
        private TextBox txtCity;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private NumericUpDown nudPrice;
        private NumericUpDown nudPlaces;
        private CheckBox chkActive;
        private Button btnSave;
        private Button btnCancel;

        public TourEditForm(Tour tour, DataManager dataManager)
        {
            this.tour = tour;
            this.dataManager = dataManager;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(450, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = tour == null ? "Добавление тура" : "Редактирование тура";

            var lblTitle = new Label
            {
                Text = this.Text,
                Location = new Point(20, 20),
                Size = new Size(410, 30),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppColors.PrimaryColor
            };

            int yPos = 70;
            int labelWidth = 120;
            int controlX = 150;
            int controlWidth = 250;

            // Название тура
            AddLabel("Название тура:", 20, yPos, labelWidth);
            txtName = AddTextBox(controlX, yPos, controlWidth);
            yPos += 35;

            // Описание
            AddLabel("Описание:", 20, yPos, labelWidth);
            txtDescription = AddTextBox(controlX, yPos, controlWidth);
            txtDescription.Multiline = true;
            txtDescription.Height = 60;
            yPos += 70;

            // Страна
            AddLabel("Страна:", 20, yPos, labelWidth);
            txtCountry = AddTextBox(controlX, yPos, controlWidth);
            yPos += 35;

            // Город
            AddLabel("Город:", 20, yPos, labelWidth);
            txtCity = AddTextBox(controlX, yPos, controlWidth);
            yPos += 35;

            // Дата начала
            AddLabel("Дата начала:", 20, yPos, labelWidth);
            dtpStartDate = new DateTimePicker
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 25),
                Font = new Font("Arial", 10),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dtpStartDate);
            yPos += 35;

            // Дата окончания
            AddLabel("Дата окончания:", 20, yPos, labelWidth);
            dtpEndDate = new DateTimePicker
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 25),
                Font = new Font("Arial", 10),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dtpEndDate);
            yPos += 35;

            // Цена
            AddLabel("Цена (руб):", 20, yPos, labelWidth);
            nudPrice = new NumericUpDown
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 25),
                Font = new Font("Arial", 10),
                Minimum = 0,
                Maximum = 1000000,
                DecimalPlaces = 2,
                Value = 10000
            };
            this.Controls.Add(nudPrice);
            yPos += 35;

            // Количество мест
            AddLabel("Количество мест:", 20, yPos, labelWidth);
            nudPlaces = new NumericUpDown
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 25),
                Font = new Font("Arial", 10),
                Minimum = 1,
                Maximum = 100,
                Value = 10
            };
            this.Controls.Add(nudPlaces);
            yPos += 35;

            // Активен
            chkActive = new CheckBox
            {
                Text = "Активен",
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 25),
                Font = new Font("Arial", 10),
                Checked = true
            };
            this.Controls.Add(chkActive);
            yPos += 40;

            // Кнопки
            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(170, yPos),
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
                Location = new Point(280, yPos),
                Size = new Size(100, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Заполняем данные если редактируем
            if (tour != null)
            {
                txtName.Text = tour.Name;
                txtDescription.Text = tour.Description;
                txtCountry.Text = tour.Country;
                txtCity.Text = tour.City;
                dtpStartDate.Value = tour.StartDate;
                dtpEndDate.Value = tour.EndDate;
                nudPrice.Value = tour.Price;
                nudPlaces.Value = tour.AvailablePlaces;
                chkActive.Checked = tour.IsActive;
            }
            else
            {
                dtpStartDate.Value = DateTime.Now.AddDays(7);
                dtpEndDate.Value = DateTime.Now.AddDays(14);
            }

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, int y, int width)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 25),
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(label);
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var textBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 25),
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(textBox);
            return textBox;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCountry.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Название, Страна, Город)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtpEndDate.Value <= dtpStartDate.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var tours = dataManager.LoadTours();

            if (tour == null)
            {
                // Добавление нового тура
                var newTour = new Tour
                {
                    Id = tours.Count > 0 ? tours.Max(t => t.Id) + 1 : 1,
                    Name = txtName.Text,
                    Description = txtDescription.Text,
                    Country = txtCountry.Text,
                    City = txtCity.Text,
                    StartDate = dtpStartDate.Value,
                    EndDate = dtpEndDate.Value,
                    Price = nudPrice.Value,
                    AvailablePlaces = (int)nudPlaces.Value,
                    IsActive = chkActive.Checked
                };
                tours.Add(newTour);
            }
            else
            {
                // Обновление существующего
                tour.Name = txtName.Text;
                tour.Description = txtDescription.Text;
                tour.Country = txtCountry.Text;
                tour.City = txtCity.Text;
                tour.StartDate = dtpStartDate.Value;
                tour.EndDate = dtpEndDate.Value;
                tour.Price = nudPrice.Value;
                tour.AvailablePlaces = (int)nudPlaces.Value;
                tour.IsActive = chkActive.Checked;
            }

            dataManager.SaveTours(tours);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}