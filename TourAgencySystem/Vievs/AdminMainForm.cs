using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class AdminMainForm : Form
    {
        private TabControl tabControl;
        private DataManager dataManager;
        private ToolStrip toolStrip;

        private DataGridView dgvUsers;
        private TextBox txtSearchUser;
        private DataGridView dgvTours;
        private TextBox txtSearchTour;
        private DataGridView dgvReservations;
        private TextBox txtSearchReservation;
        private ComboBox cmbReservationStatus;

        public AdminMainForm()
        {
            // Сначала инициализируем DataManager
            dataManager = new DataManager();

            // Затем инициализируем компоненты
            InitializeComponents();

            // И только потом загружаем данные
            LoadAllData();
        }

        private void InitializeDashboardTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "ДАШБОРД",
                Location = new Point(20, 20),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent
            };

            var panelStats = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1130, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadDashboardStats(panelStats);

            var panelQuickActions = new Panel
            {
                Location = new Point(20, 250),
                Size = new Size(1130, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            InitializeQuickActions(panelQuickActions);

            var panelRecentReservations = new Panel
            {
                Location = new Point(20, 370),
                Size = new Size(1130, 180),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadRecentReservations(panelRecentReservations);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelStats);
            tab.Controls.Add(panelQuickActions);
            tab.Controls.Add(panelRecentReservations);
        }
        private bool statsLoaded = false;
        private bool recentReservationsLoaded = false;

        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            // Загружаем данные при загрузке формы
            LoadAllData();
        }
        private void InitializeComponents()
        {
            this.ClientSize = new Size(1200, 700);
            this.Text = $"Туристическое агентство - Администратор ({Session.CurrentUser.FullName})";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += AdminMainForm_FormClosing;
            this.Paint += AdminMainForm_Paint;

            // Создаем верхнюю панель
            Panel panelTop = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1200, 70),
                BackColor = Color.Transparent
            };

            panelTop.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    panelTop.ClientRectangle,
                    Color.FromArgb(60, 141, 188),
                    Color.FromArgb(120, 180, 220),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelTop.ClientRectangle);
                }

                e.Graphics.DrawLine(new Pen(Color.FromArgb(100, 100, 100), 1),
                    0, panelTop.Height - 1, panelTop.Width, panelTop.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = "ПАНЕЛЬ АДМИНИСТРАТОРА",
                Location = new Point(20, 20),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Label lblUserInfo = new Label
            {
                Text = $"Пользователь: {Session.CurrentUser.FullName}",
                Location = new Point(550, 20),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Button btnLogout = CreateStyledButton("ВЫХОД", 1080, 20, 90, 30, AppColors.DangerColor);
            btnLogout.Click += (s, e) => Logout();

            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblUserInfo);
            panelTop.Controls.Add(btnLogout);

            // Создаем ToolStrip
            toolStrip = new ToolStrip
            {
                Location = new Point(0, 70),
                Size = new Size(1200, 40),
                BackColor = Color.White,
                GripStyle = ToolStripGripStyle.Hidden
            };

            // Создаем кнопки без иконок
            ToolStripButton btnDashboard = new ToolStripButton("Дашборд");
            ToolStripButton btnUsers = new ToolStripButton("Пользователи");
            ToolStripButton btnTours = new ToolStripButton("Туры");
            ToolStripButton btnReservations = new ToolStripButton("Бронирования");
            ToolStripButton btnStats = new ToolStripButton("Статистика");

            toolStrip.Items.Add(btnDashboard);
            toolStrip.Items.Add(btnUsers);
            toolStrip.Items.Add(btnTours);
            toolStrip.Items.Add(btnReservations);
            toolStrip.Items.Add(btnStats);

            // Создаем TabControl
            tabControl = new TabControl
            {
                Location = new Point(10, 115),
                Size = new Size(1180, 575),
                Font = new Font("Segoe UI", 10),
                ItemSize = new Size(120, 30),
                Appearance = TabAppearance.FlatButtons,
                SelectedIndex = 0
            };

            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += TabControl_DrawItem;

            // Вкладки
            TabPage tabDashboard = new TabPage("Дашборд");
            InitializeDashboardTab(tabDashboard);

            TabPage tabUsers = new TabPage("Пользователи");
            InitializeUsersTab(tabUsers);

            TabPage tabTours = new TabPage("Туры");
            InitializeToursTab(tabTours);

            TabPage tabReservations = new TabPage("Бронирования");
            InitializeReservationsTab(tabReservations);

            TabPage tabStats = new TabPage("Статистика");
            InitializeStatsTab(tabStats);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabUsers);
            tabControl.TabPages.Add(tabTours);
            tabControl.TabPages.Add(tabReservations);
            tabControl.TabPages.Add(tabStats);

            btnDashboard.Click += (s, e) => tabControl.SelectedIndex = 0;
            btnUsers.Click += (s, e) => tabControl.SelectedIndex = 1;
            btnTours.Click += (s, e) => tabControl.SelectedIndex = 2;
            btnReservations.Click += (s, e) => tabControl.SelectedIndex = 3;
            btnStats.Click += (s, e) => tabControl.SelectedIndex = 4;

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
                    AppColors.PrimaryColor,
                    Color.FromArgb(31, 118, 175),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(new Pen(AppColors.PrimaryColor, 2), e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(Brushes.White, e.Bounds);
            }

            TextRenderer.DrawText(e.Graphics, page.Text, e.Font, e.Bounds,
                e.Index == tab.SelectedIndex ? Color.White : AppColors.DarkColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private ToolStripButton CreateToolStripButton(string text)
        {
            return new ToolStripButton
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.DarkColor,
                Margin = new Padding(10, 5, 10, 5)
            };
        }



        private void LoadDashboardStats(Panel panel)
        {
            try
            {
                // Загружаем данные через DataManager
                var users = dataManager.LoadUsers();
                var tours = dataManager.LoadTours();
                var reservations = dataManager.LoadReservations(); // Правильный вызов

                // Очищаем панель перед добавлением новых элементов
                panel.Controls.Clear();

                int xPos = 20;
                int cardWidth = 250;
                int cardHeight = 110;
                int spacing = 20;

                // Карточка 1: Пользователи
                CreateStatCard(panel, "Пользователи",
                    users.Count.ToString(),
                    $"Админы: {users.Count(u => u != null && u.Role == UserRole.Admin)}",
                    AppColors.PrimaryColor, xPos, 20, cardWidth, cardHeight);
                xPos += cardWidth + spacing;

                // Карточка 2: Туры
                CreateStatCard(panel, "Туры",
                    tours.Count.ToString(),
                    $"Активные: {tours.Count(t => t != null && t.IsActive)}",
                    AppColors.SuccessColor, xPos, 20, cardWidth, cardHeight);
                xPos += cardWidth + spacing;

                // Карточка 3: Бронирования
                CreateStatCard(panel, "Бронирования",
                    reservations.Count.ToString(),
                    $"Подтверждено: {reservations.Count(r => r != null && r.Status == ReservationStatus.Confirmed)}",
                    AppColors.WarningColor, xPos, 20, cardWidth, cardHeight);
                xPos += cardWidth + spacing;

                // Карточка 4: Выручка
                decimal revenue = 0;
                if (reservations != null)
                {
                    revenue = reservations
                        .Where(r => r != null && (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed))
                        .Sum(r => r?.TotalPrice ?? 0);
                }

                CreateStatCard(panel, "Выручка",
                    $"{revenue:N0} руб.",
                    "За все время",
                    AppColors.SecondaryColor, xPos, 20, cardWidth, cardHeight);
            }
            catch (Exception ex)
            {
                // Если ошибка, показываем сообщение
                var errorLabel = new Label
                {
                    Text = $"Ошибка загрузки статистики: {ex.Message}",
                    Location = new Point(20, 20),
                    Size = new Size(400, 60),
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 10)
                };
                panel.Controls.Add(errorLabel);
            }
        }

        private void CreateStatCard(Panel parent, string title, string value, string subTitle, Color color,
                            int x, int y, int width, int height)
        {
            try
            {
                var card = new Panel
                {
                    Location = new Point(x, y),
                    Size = new Size(width, height),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var colorStrip = new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size(width, 5),
                    BackColor = color
                };

                var lblTitle = new Label
                {
                    Text = title,
                    Location = new Point(15, 15),
                    Size = new Size(width - 30, 25),
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = AppColors.DarkColor
                };

                var lblValue = new Label
                {
                    Text = value,
                    Location = new Point(15, 45),
                    Size = new Size(width - 30, 30),
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = color
                };

                var lblSubTitle = new Label
                {
                    Text = subTitle,
                    Location = new Point(15, 80),
                    Size = new Size(width - 30, 20),
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.Gray
                };

                card.Controls.Add(colorStrip);
                card.Controls.Add(lblTitle);
                card.Controls.Add(lblValue);
                card.Controls.Add(lblSubTitle);

                if (parent != null)
                {
                    parent.Controls.Add(card);
                }
            }
            catch (Exception)
            {
                // Игнорируем ошибки создания карточки
            }
        }

            private void InitializeQuickActions(Panel panel)
        {
            var lblTitle = new Label
            {
                Text = "БЫСТРЫЕ ДЕЙСТВИЯ",
                Location = new Point(15, 15),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.DarkColor
            };

            int xPos = 20;
            int buttonWidth = 180;
            int buttonHeight = 40;
            int spacing = 15;

            var btnAddUser = CreateStyledButton("Добавить пользователя", xPos, 50, buttonWidth, buttonHeight, AppColors.PrimaryColor);
            btnAddUser.Click += BtnAddUser_Click;
            xPos += buttonWidth + spacing;

            var btnAddTour = CreateStyledButton("Добавить тур", xPos, 50, buttonWidth, buttonHeight, AppColors.SuccessColor);
            btnAddTour.Click += BtnAddTour_Click;
            xPos += buttonWidth + spacing;

            var btnExportData = CreateStyledButton("Экспорт данных", xPos, 50, buttonWidth, buttonHeight, AppColors.WarningColor);
            btnExportData.Click += (s, e) => ExportAllData();
            xPos += buttonWidth + spacing;

            var btnBackup = CreateStyledButton("Создать резервную копию", xPos, 50, buttonWidth, buttonHeight, AppColors.SecondaryColor);
            btnBackup.Click += (s, e) => CreateBackup();

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(btnAddUser);
            panel.Controls.Add(btnAddTour);
            panel.Controls.Add(btnExportData);
            panel.Controls.Add(btnBackup);
        }

        private void LoadRecentReservations(Panel panel)
        {
            var lblTitle = new Label
            {
                Text = "ПОСЛЕДНИЕ БРОНИРОВАНИЯ",
                Location = new Point(15, 15),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.DarkColor
            };

            var reservations = dataManager.LoadReservations()
                .OrderByDescending(r => r.ReservationDate)
                .Take(10)
                .ToList();

            var users = dataManager.LoadUsers();
            var tours = dataManager.LoadTours();

            var dgv = new DataGridView
            {
                Location = new Point(15, 50),
                Size = new Size(1100, 120),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Tour", "Тур");
            dgv.Columns.Add("Client", "Клиент");
            dgv.Columns.Add("Date", "Дата");
            dgv.Columns.Add("Status", "Статус");
            dgv.Columns.Add("Amount", "Сумма");

            foreach (var r in reservations)
            {
                var tour = tours.FirstOrDefault(t => t.Id == r.TourId);
                var client = users.FirstOrDefault(u => u.Id == r.ClientId);
                var status = GetStatusName(r.Status);

                dgv.Rows.Add(r.Id,
                    tour?.Name ?? "Не найден",
                    client?.FullName ?? "Не найден",
                    r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                    status,
                    $"{r.TotalPrice} руб.");
            }

            dgv.Columns["Id"].Visible = false;

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                column.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                column.HeaderCell.Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                column.HeaderCell.Style.BackColor = Color.FromArgb(240, 240, 240);
            }

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(dgv);
        }

        private void InitializeUsersTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1160, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var btnAdd = CreateStyledButton("+ Добавить", 20, 10, 120, 30, AppColors.SuccessColor);
            btnAdd.Click += BtnAddUser_Click;

            var btnEdit = CreateStyledButton("✎ Редактировать", 150, 10, 150, 30, AppColors.WarningColor);
            btnEdit.Click += BtnEditUser_Click;

            var btnDelete = CreateStyledButton("× Удалить", 310, 10, 120, 30, AppColors.DangerColor);
            btnDelete.Click += BtnDeleteUser_Click;

            var btnExport = CreateStyledButton("📥 Экспорт CSV", 440, 10, 150, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvUsers, $"users_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(600, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchUser = new TextBox
            {
                Location = new Point(660, 12),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtSearchUser.TextChanged += TxtSearchUser_TextChanged;

            panelToolbar.Controls.Add(btnAdd);
            panelToolbar.Controls.Add(btnEdit);
            panelToolbar.Controls.Add(btnDelete);
            panelToolbar.Controls.Add(btnExport);
            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchUser);

            dgvUsers = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(1160, 480),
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

            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = AppColors.PrimaryColor;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsers.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            new DataGridViewSorter(dgvUsers);

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvUsers);
        }

        private void LoadReservations()
        {
            var reservations = dataManager.LoadReservations();
            var users = dataManager.LoadUsers();
            var tours = dataManager.LoadTours();

            dgvReservations.DataSource = reservations.Select(r => new
            {
                r.Id,
                Тур = tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Не найден",
                Клиент = users.FirstOrDefault(u => u.Id == r.ClientId)?.FullName ?? "Не найден",
                Сотрудник = r.WorkerId.HasValue ? users.FirstOrDefault(u => u.Id == r.WorkerId)?.FullName : "Не указан",
                Дата_бронирования = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                Количество_человек = r.PersonsCount,
                Сумма = r.TotalPrice,
                Статус = GetStatusName(r.Status),
                Примечания = r.Notes
            }).ToList();

            dgvReservations.Columns["Id"].Visible = false;
            dgvReservations.Columns["Тур"].HeaderText = "Тур";
            dgvReservations.Columns["Клиент"].HeaderText = "Клиент";
            dgvReservations.Columns["Сотрудник"].HeaderText = "Сотрудник";
            dgvReservations.Columns["Дата_бронирования"].HeaderText = "Дата бронирования";
            dgvReservations.Columns["Количество_человек"].HeaderText = "Кол-во чел.";
            dgvReservations.Columns["Сумма"].HeaderText = "Сумма (руб)";
            dgvReservations.Columns["Статус"].HeaderText = "Статус";
            dgvReservations.Columns["Примечания"].HeaderText = "Примечания";
        }
        private void InitializeToursTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1160, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var btnAdd = CreateStyledButton("+ Добавить", 20, 10, 120, 30, AppColors.SuccessColor);
            btnAdd.Click += BtnAddTour_Click;

            var btnEdit = CreateStyledButton("✎ Редактировать", 150, 10, 150, 30, AppColors.WarningColor);
            btnEdit.Click += BtnEditTour_Click;

            var btnDelete = CreateStyledButton("× Удалить", 310, 10, 120, 30, AppColors.DangerColor);
            btnDelete.Click += BtnDeleteTour_Click;

            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(450, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchTour = new TextBox
            {
                Location = new Point(510, 12),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtSearchTour.TextChanged += TxtSearchTour_TextChanged;

            panelToolbar.Controls.Add(btnAdd);
            panelToolbar.Controls.Add(btnEdit);
            panelToolbar.Controls.Add(btnDelete);
            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchTour);

            dgvTours = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(1160, 480),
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

            dgvTours.EnableHeadersVisualStyles = false;
            dgvTours.ColumnHeadersDefaultCellStyle.BackColor = AppColors.SuccessColor;
            dgvTours.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTours.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            new DataGridViewSorter(dgvTours);

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvTours);
        }

        private void InitializeReservationsTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1160, 50),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchReservation = new TextBox
            {
                Location = new Point(80, 12),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtSearchReservation.TextChanged += TxtSearchReservation_TextChanged;

            var lblStatus = new Label
            {
                Text = "Статус:",
                Location = new Point(350, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            cmbReservationStatus = new ComboBox
            {
                Location = new Point(410, 12),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbReservationStatus.Items.AddRange(new object[] { "Все", "Ожидание", "Подтверждено", "Отменено", "Завершено" });
            cmbReservationStatus.SelectedIndex = 0;
            cmbReservationStatus.SelectedIndexChanged += CmbReservationStatus_SelectedIndexChanged;

            var btnExport = CreateStyledButton("📥 Экспорт CSV", 950, 10, 150, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvReservations, $"reservations_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchReservation);
            panelToolbar.Controls.Add(lblStatus);
            panelToolbar.Controls.Add(cmbReservationStatus);
            panelToolbar.Controls.Add(btnExport);

            dgvReservations = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(1160, 480),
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

            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.ColumnHeadersDefaultCellStyle.BackColor = AppColors.WarningColor;
            dgvReservations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReservations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            new DataGridViewSorter(dgvReservations);

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvReservations);
        }

        private void InitializeStatsTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "СТАТИСТИКА И АНАЛИТИКА",
                Location = new Point(20, 20),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent
            };

            var panelContainer = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1140, 465),
                BackColor = Color.Transparent
            };

            LoadStatistics(panelContainer);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelContainer);
        }

        private void LoadAllData()
        {
            LoadUsers();
            LoadTours();
            LoadReservations();
        }

        private void LoadUsers()
        {
            var users = dataManager.LoadUsers();

            dgvUsers.DataSource = users.Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                Роль = GetRoleName(u.Role),
                u.Email,
                u.Phone,
                Дата_регистрации = u.CreatedDate.ToString("dd.MM.yyyy")
            }).ToList();

            dgvUsers.Columns["Id"].Visible = false;
            dgvUsers.Columns["Username"].HeaderText = "Логин";
            dgvUsers.Columns["FullName"].HeaderText = "ФИО";
            dgvUsers.Columns["Роль"].HeaderText = "Роль";
            dgvUsers.Columns["Email"].HeaderText = "Email";
            dgvUsers.Columns["Phone"].HeaderText = "Телефон";
            dgvUsers.Columns["Дата_регистрации"].HeaderText = "Дата регистрации";
        }

        private void LoadTours()
        {
            var tours = dataManager.LoadTours();

            dgvTours.DataSource = tours.Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.City,
                Начало = t.StartDate.ToString("dd.MM.yyyy"),
                Окончание = t.EndDate.ToString("dd.MM.yyyy"),
                t.Price,
                t.AvailablePlaces,
                Статус = t.IsActive ? "Активен" : "Неактивен"
            }).ToList();

            dgvTours.Columns["Id"].Visible = false;
            dgvTours.Columns["Name"].HeaderText = "Название тура";
            dgvTours.Columns["Country"].HeaderText = "Страна";
            dgvTours.Columns["City"].HeaderText = "Город";
            dgvTours.Columns["Начало"].HeaderText = "Начало";
            dgvTours.Columns["Окончание"].HeaderText = "Окончание";
            dgvTours.Columns["Price"].HeaderText = "Цена (руб)";
            dgvTours.Columns["AvailablePlaces"].HeaderText = "Доступно мест";
            dgvTours.Columns["Статус"].HeaderText = "Статус";
        }

       

        private void LoadStatistics(Panel panel)
        {
            var users = dataManager.LoadUsers();
            var tours = dataManager.LoadTours();
            var reservations = dataManager.LoadReservations();

            int yPos = 20;

            AddStatisticLabel(panel, "ОБЩАЯ СТАТИСТИКА", yPos, true);
            yPos += 40;

            AddStatisticLabel(panel, $"Всего пользователей: {users.Count}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Администраторов: {users.Count(u => u.Role == UserRole.Admin)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Сотрудников: {users.Count(u => u.Role == UserRole.Worker)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Клиентов: {users.Count(u => u.Role == UserRole.Client)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Всего туров: {tours.Count}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Активных туров: {tours.Count(t => t.IsActive)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Всего бронирований: {reservations.Count}", yPos);
            yPos += 40;

            AddStatisticLabel(panel, "СТАТИСТИКА БРОНИРОВАНИЙ", yPos, true);
            yPos += 40;

            AddStatisticLabel(panel, $"Ожидание: {reservations.Count(r => r.Status == ReservationStatus.Pending)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Подтверждено: {reservations.Count(r => r.Status == ReservationStatus.Confirmed)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Отменено: {reservations.Count(r => r.Status == ReservationStatus.Cancelled)}", yPos);
            yPos += 30;

            AddStatisticLabel(panel, $"Завершено: {reservations.Count(r => r.Status == ReservationStatus.Completed)}", yPos);
            yPos += 30;

            decimal totalRevenue = reservations
                .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed)
                .Sum(r => r.TotalPrice);

            AddStatisticLabel(panel, $"Общая выручка: {totalRevenue:N2} руб.", yPos);
            yPos += 40;

            AddStatisticLabel(panel, "ПОПУЛЯРНОСТЬ ТУРОВ", yPos, true);
            yPos += 40;

            var popularTours = reservations
                .GroupBy(r => r.TourId)
                .Select(g => new
                {
                    TourId = g.Key,
                    Count = g.Count(),
                    Tours = tours.FirstOrDefault(t => t.Id == g.Key)
                })
                .Where(x => x.Tours != null)
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            for (int i = 0; i < popularTours.Count; i++)
            {
                var tour = popularTours[i];
                AddStatisticLabel(panel, $"{i + 1}. {tour.Tours.Name}: {tour.Count} бронирований", yPos);
                yPos += 25;
            }
        }

        private void AddStatisticLabel(Panel panel, string text, int yPos, bool isHeader = false)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(20, yPos),
                Size = new Size(400, 25),
                Font = isHeader ? new Font("Segoe UI", 12, FontStyle.Bold) : new Font("Segoe UI", 10),
                ForeColor = isHeader ? AppColors.PrimaryColor : Color.FromArgb(52, 73, 94)
            };

            panel.Controls.Add(label);
        }

        private string GetRoleName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Администратор";
                case UserRole.Worker:
                    return "Сотрудник";
                case UserRole.Client:
                    return "Клиент";
                default:
                    return "Неизвестно";
            }
        }

        private string GetStatusName(ReservationStatus status)
        {
            try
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
            catch
            {
                return "Ошибка";
            }
        }

        // Обработчики событий для пользователей
        private void TxtSearchUser_TextChanged(object sender, EventArgs e)
        {
            var users = dataManager.LoadUsers();
            var searchText = txtSearchUser.Text.ToLower();

            var filtered = users.Where(u =>
                u.Username.ToLower().Contains(searchText) ||
                u.FullName.ToLower().Contains(searchText) ||
                u.Email.ToLower().Contains(searchText) ||
                u.Phone.Contains(searchText)).ToList();

            dgvUsers.DataSource = filtered.Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                Роль = GetRoleName(u.Role),
                u.Email,
                u.Phone,
                Дата_регистрации = u.CreatedDate.ToString("dd.MM.yyyy")
            }).ToList();
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            var form = new UserEditForm(null, dataManager);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;
            var users = dataManager.LoadUsers();
            var user = users.FirstOrDefault(u => u.Id == userId);

            if (user != null)
            {
                var form = new UserEditForm(user, dataManager);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;

            if (userId == Session.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этого пользователя?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var users = dataManager.LoadUsers();
                users = users.Where(u => u.Id != userId).ToList();
                dataManager.SaveUsers(users);
                LoadUsers();
            }
        }

        // Обработчики событий для туров
        private void TxtSearchTour_TextChanged(object sender, EventArgs e)
        {
            var tours = dataManager.LoadTours();
            var searchText = txtSearchTour.Text.ToLower();

            var filtered = tours.Where(t =>
                t.Name.ToLower().Contains(searchText) ||
                t.Country.ToLower().Contains(searchText) ||
                t.City.ToLower().Contains(searchText)).ToList();

            dgvTours.DataSource = filtered.Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.City,
                Начало = t.StartDate.ToString("dd.MM.yyyy"),
                Окончание = t.EndDate.ToString("dd.MM.yyyy"),
                t.Price,
                t.AvailablePlaces,
                Статус = t.IsActive ? "Активен" : "Неактивен"
            }).ToList();
        }

        private void BtnAddTour_Click(object sender, EventArgs e)
        {
            var form = new TourEditForm(null, dataManager);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadTours();
            }
        }

        private void BtnEditTour_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tourId = (int)dgvTours.SelectedRows[0].Cells["Id"].Value;
            var tours = dataManager.LoadTours();
            var tour = tours.FirstOrDefault(t => t.Id == tourId);

            if (tour != null)
            {
                var form = new TourEditForm(tour, dataManager);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadTours();
                }
            }
        }

        private void BtnDeleteTour_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tourId = (int)dgvTours.SelectedRows[0].Cells["Id"].Value;

            var reservations = dataManager.LoadReservations();
            var hasActiveReservations = reservations.Any(r =>
                r.TourId == tourId &&
                (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed));

            if (hasActiveReservations)
            {
                MessageBox.Show("Нельзя удалить тур с активными бронированиями!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот тур?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var tours = dataManager.LoadTours();
                tours = tours.Where(t => t.Id != tourId).ToList();
                dataManager.SaveTours(tours);
                LoadTours();
            }
        }

        // Обработчики событий для бронирований
        private void TxtSearchReservation_TextChanged(object sender, EventArgs e)
        {
            FilterReservations();
        }

        private void CmbReservationStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterReservations();
        }

        private void FilterReservations()
        {
            var reservations = dataManager.LoadReservations();
            var users = dataManager.LoadUsers();
            var tours = dataManager.LoadTours();

            var searchText = txtSearchReservation.Text.ToLower();
            var statusFilter = cmbReservationStatus.SelectedIndex;

            var filtered = reservations.Where(r =>
            {
                var tour = tours.FirstOrDefault(t => t.Id == r.TourId);
                var client = users.FirstOrDefault(u => u.Id == r.ClientId);

                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                    (tour?.Name.ToLower().Contains(searchText) ?? false) ||
                    (client?.FullName.ToLower().Contains(searchText) ?? false);

                bool matchesStatus = statusFilter == 0 ||
                    (statusFilter == 1 && r.Status == ReservationStatus.Pending) ||
                    (statusFilter == 2 && r.Status == ReservationStatus.Confirmed) ||
                    (statusFilter == 3 && r.Status == ReservationStatus.Cancelled) ||
                    (statusFilter == 4 && r.Status == ReservationStatus.Completed);

                return matchesSearch && matchesStatus;
            }).ToList();

            dgvReservations.DataSource = filtered.Select(r => new
            {
                r.Id,
                Тур = tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Не найден",
                Клиент = users.FirstOrDefault(u => u.Id == r.ClientId)?.FullName ?? "Не найден",
                Сотрудник = r.WorkerId.HasValue ? users.FirstOrDefault(u => u.Id == r.WorkerId)?.FullName : "Не указан",
                Дата_бронирования = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                Количество_человек = r.PersonsCount,
                Сумма = r.TotalPrice,
                Статус = GetStatusName(r.Status)
            }).ToList();
        }

        private void ExportAllData()
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                ExportHelper.ExportToCsv(dgvUsers, $"users_{timestamp}.csv");
                ExportHelper.ExportToCsv(dgvTours, $"tours_{timestamp}.csv");
                ExportHelper.ExportToCsv(dgvReservations, $"reservations_{timestamp}.csv");

                MessageBox.Show("Все данные успешно экспортированы", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateBackup()
        {
            try
            {
                string backupDir = "Backups";
                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupPath = Path.Combine(backupDir, $"backup_{timestamp}");

                // Копируем файлы данных
                File.Copy("users.json", $"{backupPath}_users.json", true);
                File.Copy("tours.json", $"{backupPath}_tours.json", true);
                File.Copy("reservations.json", $"{backupPath}_reservations.json", true);

                MessageBox.Show($"Резервная копия создана: {backupPath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании резервной копии: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdminMainForm_FormClosing(object sender, FormClosingEventArgs e)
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

            // Исправляем цвета - ограничиваем значения 0-255
            int r = Math.Max(0, Math.Min(255, color.R - 20));
            int g = Math.Max(0, Math.Min(255, color.G - 20));
            int b = Math.Max(0, Math.Min(255, color.B - 20));
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(r, g, b);

            r = Math.Max(0, Math.Min(255, color.R - 40));
            g = Math.Max(0, Math.Min(255, color.G - 40));
            b = Math.Max(0, Math.Min(255, color.B - 40));
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(r, g, b);

            return button;
        }

        private void AdminMainForm_Paint(object sender, PaintEventArgs e)   
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(240, 245, 250),
                Color.FromArgb(220, 230, 240),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}