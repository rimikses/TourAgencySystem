using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class ClientMainForm : Form
    {
        private TabControl tabControl;
        private DataManager dataManager;
        private ToolStrip toolStrip;

        private DataGridView dgvAvailableTours;
        private TextBox txtSearchTour;
        private DataGridView dgvMyReservations;

        public ClientMainForm()
        {
            InitializeComponents();
            dataManager = new DataManager();
            LoadAllData();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(1100, 650);
            this.Text = $"Туристическое агентство - Клиент ({Session.CurrentUser.FullName})";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += ClientMainForm_FormClosing;
            this.Paint += ClientMainForm_Paint;

            // Создаем верхнюю панель
            Panel panelTop = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1100, 70),
                BackColor = Color.Transparent
            };

            panelTop.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    panelTop.ClientRectangle,
                    Color.FromArgb(155, 89, 182),
                    Color.FromArgb(175, 109, 202),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelTop.ClientRectangle);
                }

                e.Graphics.DrawLine(new Pen(Color.FromArgb(100, 100, 100), 1),
                    0, panelTop.Height - 1, panelTop.Width, panelTop.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = "КЛИЕНТСКИЙ ПОРТАЛ",
                Location = new Point(20, 20),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Label lblWelcome = new Label
            {
                Text = $"Добро пожаловать, {Session.CurrentUser.FullName}!",
                Location = new Point(450, 20),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Button btnLogout = CreateStyledButton("ВЫХОД", 1000, 20, 80, 30, AppColors.DangerColor);
            btnLogout.Click += (s, e) => Logout();

            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblWelcome);
            panelTop.Controls.Add(btnLogout);

            // Создаем ToolStrip
            toolStrip = new ToolStrip
            {
                Location = new Point(0, 70),
                Size = new Size(1100, 40),
                BackColor = Color.White,
                GripStyle = ToolStripGripStyle.Hidden
            };

            // Создаем кнопки без иконок
            ToolStripButton btnDashboard = new ToolStripButton("Главная");
            ToolStripButton btnTours = new ToolStripButton("Доступные туры");
            ToolStripButton btnReservations = new ToolStripButton("Мои бронирования");
            ToolStripButton btnProfile = new ToolStripButton("Мой профиль");
            ToolStripButton btnHelp = new ToolStripButton("Помощь");

            toolStrip.Items.Add(btnDashboard);
            toolStrip.Items.Add(btnTours);
            toolStrip.Items.Add(btnReservations);
            toolStrip.Items.Add(btnProfile);
            toolStrip.Items.Add(btnHelp);

            // Создаем TabControl
            tabControl = new TabControl
            {
                Location = new Point(10, 115),
                Size = new Size(1080, 525),
                Font = new Font("Segoe UI", 10),
                ItemSize = new Size(120, 30),
                Appearance = TabAppearance.FlatButtons,
                SelectedIndex = 0
            };

            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += TabControl_DrawItem;

            // Вкладки
            TabPage tabDashboard = new TabPage("Главная");
            InitializeDashboardTab(tabDashboard);

            TabPage tabTours = new TabPage("Доступные туры");
            InitializeToursTab(tabTours);

            TabPage tabReservations = new TabPage("Мои бронирования");
            InitializeReservationsTab(tabReservations);

            TabPage tabProfile = new TabPage("Мой профиль");
            InitializeProfileTab(tabProfile);

            TabPage tabHelp = new TabPage("Помощь");
            InitializeHelpTab(tabHelp);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabTours);
            tabControl.TabPages.Add(tabReservations);
            tabControl.TabPages.Add(tabProfile);
            tabControl.TabPages.Add(tabHelp);

            btnDashboard.Click += (s, e) => tabControl.SelectedIndex = 0;
            btnTours.Click += (s, e) => tabControl.SelectedIndex = 1;
            btnReservations.Click += (s, e) => tabControl.SelectedIndex = 2;
            btnProfile.Click += (s, e) => tabControl.SelectedIndex = 3;
            btnHelp.Click += (s, e) => tabControl.SelectedIndex = 4;

            this.Controls.Add(panelTop);
            this.Controls.Add(toolStrip);
            this.Controls.Add(tabControl);
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tab = sender as TabControl;
            TabPage page = tab.TabPages[e.Index];

            if (e.Index == tab.SelectedIndex)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    e.Bounds,
                    Color.FromArgb(155, 89, 182),
                    Color.FromArgb(135, 69, 162),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(135, 69, 162), 2), e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(Brushes.White, e.Bounds);
            }

            TextRenderer.DrawText(e.Graphics, page.Text, e.Font, e.Bounds,
                e.Index == tab.SelectedIndex ? Color.White : AppColors.DarkColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private ToolStripButton CreateToolStripButton(string text, Image image)
        {
            return new ToolStripButton
            {
                Text = text,
                Image = image,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.DarkColor,
                Margin = new Padding(10, 5, 10, 5)
            };
        }

        private void InitializeDashboardTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "ДОБРО ПОЖАЛОВАТЬ В ТУРИСТИЧЕСКОЕ АГЕНТСТВО!",
                Location = new Point(20, 20),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.SecondaryColor,
                BackColor = Color.Transparent
            };

            var panelWelcome = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1040, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Приветственное сообщение
            var lblWelcome = new Label
            {
                Text = $"Уважаемый(ая) {Session.CurrentUser.FullName}!\n\n" +
                      "Мы рады приветствовать вас в нашем туристическом агентстве. " +
                      "Здесь вы можете:\n" +
                      "• Просматривать доступные туры\n" +
                      "• Бронировать понравившиеся путешествия\n" +
                      "• Управлять своими бронированиями\n" +
                      "• Просматривать историю заказов\n\n" +
                      "Для начала работы выберите раздел в меню выше.",
                Location = new Point(20, 20),
                Size = new Size(1000, 110),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor
            };

            panelWelcome.Controls.Add(lblWelcome);

            // Моя статистика
            var panelStats = new Panel
            {
                Location = new Point(20, 250),
                Size = new Size(1040, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadClientStats(panelStats);

            // Рекомендуемые туры
            var panelRecommended = new Panel
            {
                Location = new Point(20, 390),
                Size = new Size(1040, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadRecommendedTours(panelRecommended);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelWelcome);
            tab.Controls.Add(panelStats);
            tab.Controls.Add(panelRecommended);
        }

        private void LoadClientStats(Panel panel)
        {
            var reservations = dataManager.LoadReservations()
                .Where(r => r.ClientId == Session.CurrentUser.Id)
                .ToList();

            int xPos = 20;
            int cardWidth = 240;
            int cardHeight = 80;
            int spacing = 20;

            // Карточка 1: Всего бронирований
            CreateClientStatCard(panel, "Всего бронирований", reservations.Count.ToString(),
                "За все время", AppColors.PrimaryColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 2: Активные
            var activeCount = reservations.Count(r =>
                r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed);
            CreateClientStatCard(panel, "Активные", activeCount.ToString(),
                "Требуют внимания", AppColors.SuccessColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 3: Завершенные
            var completedCount = reservations.Count(r => r.Status == ReservationStatus.Completed);
            CreateClientStatCard(panel, "Завершенные", completedCount.ToString(),
                "Успешные поездки", AppColors.SecondaryColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 4: Общая сумма
            decimal totalSpent = reservations
                .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed)
                .Sum(r => r.TotalPrice);
            CreateClientStatCard(panel, "Всего потрачено", $"{totalSpent:N0} руб.",
                "За все время", AppColors.WarningColor, xPos, 20, cardWidth, cardHeight);
        }

        private void CreateClientStatCard(Panel parent, string title, string value, string subTitle, Color color,
                                         int x, int y, int width, int height)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White
            };

            // Фон с градиентом
            card.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    card.ClientRectangle,
                    Color.FromArgb(color.R, color.G, color.B),
                    Color.FromArgb(color.R - 30, color.G - 30, color.B - 30),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, card.ClientRectangle);
                }

                using (Pen pen = new Pen(Color.FromArgb(color.R - 50, color.G - 50, color.B - 50), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(10, 10),
                Size = new Size(width - 20, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(10, 30),
                Size = new Size(width - 20, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            var lblSubTitle = new Label
            {
                Text = subTitle,
                Location = new Point(10, 60),
                Size = new Size(width - 20, 15),
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(220, 220, 220),
                BackColor = Color.Transparent
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblSubTitle);
            parent.Controls.Add(card);
        }

        private void LoadRecommendedTours(Panel panel)
        {
            var lblTitle = new Label
            {
                Text = "РЕКОМЕНДУЕМЫЕ ТУРЫ",
                Location = new Point(15, 15),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.DarkColor
            };

            var tours = dataManager.LoadTours()
                .Where(t => t.IsActive && t.AvailablePlaces > 0 && t.StartDate > DateTime.Now)
                .OrderByDescending(t => t.AvailablePlaces)
                .Take(3)
                .ToList();

            int xPos = 20;
            int tourCardWidth = 320;
            int tourCardHeight = 60;
            int spacing = 20;

            foreach (var tour in tours)
            {
                CreateTourCard(panel, tour, xPos, 45, tourCardWidth, tourCardHeight);
                xPos += tourCardWidth + spacing;
            }

            var btnViewAll = CreateStyledButton("Смотреть все туры →", 850, 70, 180, 30, AppColors.PrimaryColor);
            btnViewAll.Click += (s, e) => tabControl.SelectedIndex = 1;

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(btnViewAll);
        }

        private void CreateTourCard(Panel parent, Tour tour, int x, int y, int width, int height)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            card.Click += (s, e) => ShowTourDetails(tour);

            var lblName = new Label
            {
                Text = tour.Name,
                Location = new Point(10, 10),
                Size = new Size(width - 100, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent
            };

            var lblInfo = new Label
            {
                Text = $"{tour.Country}, {tour.City} | {tour.StartDate:dd.MM.yyyy}-{tour.EndDate:dd.MM.yyyy}",
                Location = new Point(10, 30),
                Size = new Size(width - 100, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                BackColor = Color.Transparent
            };

            var lblPrice = new Label
            {
                Text = $"{tour.Price:N0} руб.",
                Location = new Point(width - 80, 20),
                Size = new Size(70, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = AppColors.SuccessColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblInfo);
            card.Controls.Add(lblPrice);
            parent.Controls.Add(card);
        }

        private void ShowTourDetails(Tour tour)
        {
            var details = $"🏨 {tour.Name}\n\n" +
                         $"🌍 Страна: {tour.Country}\n" +
                         $"🏙️ Город: {tour.City}\n" +
                         $"📅 Даты: {tour.StartDate:dd.MM.yyyy} - {tour.EndDate:dd.MM.yyyy}\n" +
                         $"⏱️ Длительность: {(tour.EndDate - tour.StartDate).Days} дней\n" +
                         $"💰 Цена: {tour.Price:N0} руб. за человека\n" +
                         $"🎫 Доступно мест: {tour.AvailablePlaces}\n\n" +
                         $"📝 Описание:\n{tour.Description}\n\n" +
                         $"Хотите забронировать этот тур?";

            if (MessageBox.Show(details, "Подробности тура",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tabControl.SelectedIndex = 1;
                // Можно добавить автоматический выбор этого тура в таблице
            }
        }

        private void InitializeToursTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1060, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblSearch = new Label
            {
                Text = "Поиск тура:",
                Location = new Point(20, 15),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchTour = new TextBox
            {
                Location = new Point(110, 12),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 10),
               
            };
            txtSearchTour.TextChanged += TxtSearchTour_TextChanged;

            var btnBook = CreateStyledButton("🗸 Забронировать выбранный", 530, 10, 250, 30, AppColors.SuccessColor);
            btnBook.Click += BtnMakeReservation_Click;

            var btnDetails = CreateStyledButton("🔍 Подробнее", 790, 10, 150, 30, AppColors.PrimaryColor);
            btnDetails.Click += BtnViewTourDetails_Click;

            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchTour);
            panelToolbar.Controls.Add(btnBook);
            panelToolbar.Controls.Add(btnDetails);

            dgvAvailableTours = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(1060, 435),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };

            dgvAvailableTours.EnableHeadersVisualStyles = false;
            dgvAvailableTours.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            dgvAvailableTours.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAvailableTours.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvAvailableTours.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            new DataGridViewSorter(dgvAvailableTours);

            // Раскрашивание строк по дате
            dgvAvailableTours.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 3) // Столбец "Начало"
                {
                    var cell = dgvAvailableTours.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (DateTime.TryParse(cell.Value?.ToString(), out DateTime startDate))
                    {
                        var daysUntil = (startDate - DateTime.Now).Days;
                        if (daysUntil < 7)
                            cell.Style.ForeColor = Color.Red;
                        else if (daysUntil < 14)
                            cell.Style.ForeColor = Color.Orange;
                    }
                }

                if (e.RowIndex >= 0 && e.ColumnIndex == 7) // Столбец "Доступно мест"
                {
                    var cell = dgvAvailableTours.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (int.TryParse(cell.Value?.ToString(), out int places))
                    {
                        if (places < 3)
                            cell.Style.ForeColor = Color.Red;
                        else if (places < 10)
                            cell.Style.ForeColor = Color.Orange;
                        else
                            cell.Style.ForeColor = Color.Green;
                    }
                }
            };

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvAvailableTours);
        }

        private void InitializeReservationsTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1060, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = "МОИ БРОНИРОВАНИЯ",
                Location = new Point(20, 15),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.DarkColor
            };

            var btnCancel = CreateStyledButton("✕ Отменить бронирование", 700, 10, 220, 30, AppColors.DangerColor);
            btnCancel.Click += BtnCancelReservation_Click;

            var btnExport = CreateStyledButton("📥 Экспорт в CSV", 930, 10, 120, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvMyReservations,
                $"my_bookings_{Session.CurrentUser.Username}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            panelToolbar.Controls.Add(lblTitle);
            panelToolbar.Controls.Add(btnCancel);
            panelToolbar.Controls.Add(btnExport);

            dgvMyReservations = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(1060, 435),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };

            dgvMyReservations.EnableHeadersVisualStyles = false;
            dgvMyReservations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            dgvMyReservations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMyReservations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            new DataGridViewSorter(dgvMyReservations);

            // Раскрашивание строк по статусу
            dgvMyReservations.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 5) // Столбец статуса
                {
                    var cell = dgvMyReservations.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    var statusText = cell.Value?.ToString();

                    if (statusText == "Ожидание")
                        cell.Style.BackColor = Color.FromArgb(255, 243, 205);
                    else if (statusText == "Подтверждено")
                        cell.Style.BackColor = Color.FromArgb(212, 237, 218);
                    else if (statusText == "Отменено")
                        cell.Style.BackColor = Color.FromArgb(248, 215, 218);
                    else if (statusText == "Завершено")
                        cell.Style.BackColor = Color.FromArgb(209, 231, 255);
                }
            };

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvMyReservations);
        }

        private void InitializeProfileTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "МОЙ ПРОФИЛЬ",
                Location = new Point(20, 20),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.SecondaryColor,
                BackColor = Color.Transparent
            };

            var panelProfile = new Panel
            {
                Location = new Point(50, 80),
                Size = new Size(980, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Делаем закругленные углы
            panelProfile.Paint += (s, e) =>
            {
                using (GraphicsPath path = GetRoundedRectangle(panelProfile.ClientRectangle, 15))
                using (SolidBrush brush = new SolidBrush(panelProfile.BackColor))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
            };

            var user = Session.CurrentUser;

            // Аватар
            var pictureBoxAvatar = new PictureBox
            {
                Location = new Point(50, 50),
                Size = new Size(120, 120),
                BackColor = Color.Transparent,
                Image = CreateUserAvatar(user.FullName),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // Информация о пользователе
            int infoX = 200;
            int infoY = 50;
            int labelWidth = 150;
            int valueWidth = 300;

            AddProfileField(panelProfile, "ФИО:", user.FullName, infoX, infoY, labelWidth, valueWidth);
            infoY += 40;

            AddProfileField(panelProfile, "Логин:", user.Username, infoX, infoY, labelWidth, valueWidth);
            infoY += 40;

            AddProfileField(panelProfile, "Email:", user.Email, infoX, infoY, labelWidth, valueWidth);
            infoY += 40;

            AddProfileField(panelProfile, "Телефон:", user.Phone, infoX, infoY, labelWidth, valueWidth);
            infoY += 40;

            AddProfileField(panelProfile, "Дата регистрации:", user.CreatedDate.ToString("dd.MM.yyyy"), infoX, infoY, labelWidth, valueWidth);
            infoY += 40;

            AddProfileField(panelProfile, "Статус:", "Клиент", infoX, infoY, labelWidth, valueWidth);
            infoY += 60;

            // Кнопки действий
            var btnChangePassword = CreateStyledButton("Сменить пароль", infoX, infoY, 180, 35, AppColors.WarningColor);
            btnChangePassword.Click += (s, e) => ChangePassword();

            var btnEditProfile = CreateStyledButton("Редактировать профиль", infoX + 190, infoY, 180, 35, AppColors.PrimaryColor);
            btnEditProfile.Click += (s, e) => EditProfile();

            panelProfile.Controls.Add(pictureBoxAvatar);
            panelProfile.Controls.Add(btnChangePassword);
            panelProfile.Controls.Add(btnEditProfile);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelProfile);
        }

        private Image CreateUserAvatar(string fullName)
        {
            Bitmap bmp = new Bitmap(120, 120);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Фон с градиентом
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 120, 120),
                    AppColors.SecondaryColor,
                    AppColors.PrimaryColor,
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(brush, 0, 0, 120, 120);
                }

                // Инициалы
                var initials = GetInitials(fullName);
                using (Font font = new Font("Segoe UI", 36, FontStyle.Bold))
                {
                    var size = g.MeasureString(initials, font);
                    g.DrawString(initials, font, Brushes.White,
                        (120 - size.Width) / 2,
                        (120 - size.Height) / 2);
                }
            }
            return bmp;
        }

        private string GetInitials(string fullName)
        {
            var parts = fullName.Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}";
            else if (parts.Length == 1)
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            else
                return "??";
        }

        private void AddProfileField(Panel parent, string label, string value, int x, int y, int labelWidth, int valueWidth)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new Point(x, y),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = AppColors.DarkColor,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            var txt = new Label
            {
                Text = value,
                Location = new Point(x + labelWidth + 10, y),
                Size = new Size(valueWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(80, 80, 80),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                BorderStyle = BorderStyle.FixedSingle
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
        }

        private void InitializeHelpTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "ПОМОЩЬ И ПОДДЕРЖКА",
                Location = new Point(20, 20),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.SecondaryColor,
                BackColor = Color.Transparent
            };

            var panelHelp = new Panel
            {
                Location = new Point(50, 80),
                Size = new Size(980, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var helpText = @"📞 КОНТАКТЫ СЛУЖБЫ ПОДДЕРЖКИ

Телефон: +7 (800) 123-45-67
Email: support@travelagency.ru
Часы работы: Пн-Пт с 9:00 до 18:00

❓ ЧАСТО ЗАДАВАЕМЫЕ ВОПРОСЫ

1. Как забронировать тур?
   - Выберите вкладку 'Доступные туры'
   - Найдите подходящий тур
   - Нажмите кнопку 'Забронировать'

2. Как отменить бронирование?
   - Перейдите в 'Мои бронирования'
   - Выберите бронирование
   - Нажмите 'Отменить бронирование'

3. Когда придет подтверждение?
   - Обычно в течение 24 часов
   - С вами свяжется наш менеджер

4. Как оплатить тур?
   - После подтверждения бронирования
   - Наш менеджер отправит реквизиты

⚠️ ВАЖНАЯ ИНФОРМАЦИЯ

• Отмена бронирования возможна за 7 дней до начала тура
• При отмене позже возможны штрафные санкции
• Все цены указаны в рублях
• Для групповых заявок предусмотрены скидки

Спасибо, что выбрали наше туристическое агентство!";

            var txtHelp = new TextBox
            {
                Text = helpText,
                Location = new Point(20, 20),
                Size = new Size(940, 360),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ScrollBars = ScrollBars.Vertical
            };

            panelHelp.Controls.Add(txtHelp);
            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelHelp);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(bounds.Right - radius * 2, bounds.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(bounds.Right - radius * 2, bounds.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void LoadAllData()
        {
            LoadAvailableTours();
            LoadMyReservations();
        }

        private void LoadAvailableTours()
        {
            var tours = dataManager.LoadTours()
                .Where(t => t.IsActive && t.AvailablePlaces > 0 && t.StartDate > DateTime.Now)
                .ToList();

            dgvAvailableTours.DataSource = tours.Select(t => new
            {
                t.Id,
                Название = t.Name,
                Страна = t.Country,
                Город = t.City,
                Начало = t.StartDate.ToString("dd.MM.yyyy"),
                Окончание = t.EndDate.ToString("dd.MM.yyyy"),
                Цена = t.Price,
                Доступно_мест = t.AvailablePlaces,
                Длительность = (t.EndDate - t.StartDate).Days + " дней",
                Описание = t.Description.Length > 60 ? t.Description.Substring(0, 60) + "..." : t.Description
            }).ToList();

            dgvAvailableTours.Columns["Id"].Visible = false;
            dgvAvailableTours.Columns["Название"].HeaderText = "Название тура";
            dgvAvailableTours.Columns["Страна"].HeaderText = "Страна";
            dgvAvailableTours.Columns["Город"].HeaderText = "Город";
            dgvAvailableTours.Columns["Начало"].HeaderText = "Начало";
            dgvAvailableTours.Columns["Окончание"].HeaderText = "Окончание";
            dgvAvailableTours.Columns["Цена"].HeaderText = "Цена (руб)";
            dgvAvailableTours.Columns["Доступно_мест"].HeaderText = "Доступно мест";
            dgvAvailableTours.Columns["Длительность"].HeaderText = "Длительность";
            dgvAvailableTours.Columns["Описание"].HeaderText = "Описание";
        }

        private void LoadMyReservations()
        {
            var reservations = dataManager.LoadReservations()
                .Where(r => r.ClientId == Session.CurrentUser.Id)
                .ToList();

            var tours = dataManager.LoadTours();

            dgvMyReservations.DataSource = reservations.Select(r => new
            {
                r.Id,
                Тур = tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Не найден",
                Страна = tours.FirstOrDefault(t => t.Id == r.TourId)?.Country ?? "",
                Дата_начала = tours.FirstOrDefault(t => t.Id == r.TourId)?.StartDate.ToString("dd.MM.yyyy") ?? "",
                Дата_бронирования = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                Количество_человек = r.PersonsCount,
                Сумма = r.TotalPrice,
                Статус = GetStatusName(r.Status),
                Менеджер = r.WorkerId.HasValue ? "Сотрудник" : "Самостоятельно",
                Примечания = r.Notes
            }).ToList();

            dgvMyReservations.Columns["Id"].Visible = false;
            dgvMyReservations.Columns["Тур"].HeaderText = "Тур";
            dgvMyReservations.Columns["Страна"].HeaderText = "Страна";
            dgvMyReservations.Columns["Дата_начала"].HeaderText = "Дата начала";
            dgvMyReservations.Columns["Дата_бронирования"].HeaderText = "Дата бронирования";
            dgvMyReservations.Columns["Количество_человек"].HeaderText = "Кол-во чел.";
            dgvMyReservations.Columns["Сумма"].HeaderText = "Сумма (руб)";
            dgvMyReservations.Columns["Статус"].HeaderText = "Статус";
            dgvMyReservations.Columns["Менеджер"].HeaderText = "Кто оформил";
            dgvMyReservations.Columns["Примечания"].HeaderText = "Примечания";
        }

        private string GetStatusName(ReservationStatus status)
        {
            switch (status)
            {
                case ReservationStatus.Pending:
                    return "Ожидание";
                case ReservationStatus.Confirmed:
                    return "Подтверждено";
                case ReservationStatus.Cancelled:
                    return "Отменено";
                case ReservationStatus.Completed:
                    return "Завершено";
                default:
                    return "Неизвестно";
            }
        }

        private Button CreateStyledButton(string text, int x, int y, int width, int height, Color color)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(color.R - 20, color.G - 20, color.B - 20);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(color.R - 40, color.G - 40, color.B - 40);

            return button;
        }

        private void ClientMainForm_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(250, 245, 255),
                Color.FromArgb(240, 235, 250),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void ClientMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void Logout()
        {
            Session.Clear();
            this.Hide();
            new LoginForm().Show();
            this.Close();
        }

        // Методы обработчиков событий (аналогичные предыдущей версии)
        private void TxtSearchTour_TextChanged(object sender, EventArgs e) { /* Поиск туров */ }
        private void BtnViewTourDetails_Click(object sender, EventArgs e) { /* Просмотр деталей */ }
        private void BtnMakeReservation_Click(object sender, EventArgs e) { /* Бронирование */ }
        private void BtnCancelReservation_Click(object sender, EventArgs e) { /* Отмена бронирования */ }
        private void ChangePassword() { /* Смена пароля */ }
        private void EditProfile() { /* Редактирование профиля */ }
    }
}