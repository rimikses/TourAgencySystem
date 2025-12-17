using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class WorkerMainForm : Form
    {
        private TabControl tabControl;
        private DataManager dataManager;
        private ToolStrip toolStrip;

        private DataGridView dgvReservations;
        private TextBox txtSearchReservation;
        private ComboBox cmbReservationStatus;
        private DataGridView dgvTours;
        private TextBox txtSearchTour;
        private DataGridView dgvClients;
        private TextBox txtSearchClient;

        public WorkerMainForm()
        {
            InitializeComponents();
            dataManager = new DataManager();
            LoadAllData();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(1200, 700);
            this.Text = $"Туристическое агентство - Сотрудник ({Session.CurrentUser.FullName})";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += WorkerMainForm_FormClosing;
            this.Paint += WorkerMainForm_Paint;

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
                    Color.FromArgb(72, 151, 208),
                    Color.FromArgb(132, 190, 230),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelTop.ClientRectangle);
                }

                e.Graphics.DrawLine(new Pen(Color.FromArgb(100, 100, 100), 1),
                    0, panelTop.Height - 1, panelTop.Width, panelTop.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = "ПАНЕЛЬ СОТРУДНИКА",
                Location = new Point(20, 20),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Label lblUserInfo = new Label
            {
                Text = $"Сотрудник: {Session.CurrentUser.FullName}",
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
            ToolStripButton btnReservations = new ToolStripButton("Бронирования");
            ToolStripButton btnTours = new ToolStripButton("Туры");
            ToolStripButton btnClients = new ToolStripButton("Клиенты");
            ToolStripButton btnNewBooking = new ToolStripButton("Новое бронирование");
            ToolStripButton btnStats = new ToolStripButton("Моя статистика");

            toolStrip.Items.Add(btnDashboard);
            toolStrip.Items.Add(btnReservations);
            toolStrip.Items.Add(btnTours);
            toolStrip.Items.Add(btnClients);
            toolStrip.Items.Add(btnNewBooking);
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

            TabPage tabReservations = new TabPage("Бронирования");
            InitializeReservationsTab(tabReservations);

            TabPage tabTours = new TabPage("Туры");
            InitializeToursTab(tabTours);

            TabPage tabClients = new TabPage("Клиенты");
            InitializeClientsTab(tabClients);

            TabPage tabNewReservation = new TabPage("Новое бронирование");
            InitializeNewReservationTab(tabNewReservation);

            TabPage tabStats = new TabPage("Статистика");
            InitializeStatsTab(tabStats);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabReservations);
            tabControl.TabPages.Add(tabTours);
            tabControl.TabPages.Add(tabClients);
            tabControl.TabPages.Add(tabNewReservation);
            tabControl.TabPages.Add(tabStats);

            btnDashboard.Click += (s, e) => tabControl.SelectedIndex = 0;
            btnReservations.Click += (s, e) => tabControl.SelectedIndex = 1;
            btnTours.Click += (s, e) => tabControl.SelectedIndex = 2;
            btnClients.Click += (s, e) => tabControl.SelectedIndex = 3;
            btnNewBooking.Click += (s, e) => tabControl.SelectedIndex = 4;
            btnStats.Click += (s, e) => tabControl.SelectedIndex = 5;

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
                    Color.FromArgb(72, 151, 208),
                    Color.FromArgb(52, 131, 188),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(52, 131, 188), 2), e.Bounds);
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
                Text = "РАБОЧИЙ СТОЛ",
                Location = new Point(20, 20),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent
            };

            // Панель статистики
            var panelStats = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1130, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadDashboardStats(panelStats);

            // Панель быстрых действий
            var panelQuickActions = new Panel
            {
                Location = new Point(20, 250),
                Size = new Size(1130, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            InitializeQuickActions(panelQuickActions);

            // Мои последние бронирования
            var panelMyReservations = new Panel
            {
                Location = new Point(20, 370),
                Size = new Size(1130, 180),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            LoadMyRecentReservations(panelMyReservations);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelStats);
            tab.Controls.Add(panelQuickActions);
            tab.Controls.Add(panelMyReservations);
        }

        private void LoadDashboardStats(Panel panel)
        {
            var reservations = dataManager.LoadReservations();
            var myReservations = reservations.Where(r => r.WorkerId == Session.CurrentUser.Id).ToList();

            int xPos = 20;
            int cardWidth = 250;
            int cardHeight = 110;
            int spacing = 20;

            // Карточка 1: Мои бронирования
            CreateStatCard(panel, "Мои бронирования", myReservations.Count.ToString(),
                $"Активные: {myReservations.Count(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed)}",
                AppColors.PrimaryColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 2: На подтверждении
            var pendingCount = myReservations.Count(r => r.Status == ReservationStatus.Pending);
            CreateStatCard(panel, "На подтверждении", pendingCount.ToString(),
                "Требуют внимания",
                AppColors.WarningColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 3: Завершено
            var completedCount = myReservations.Count(r => r.Status == ReservationStatus.Completed);
            CreateStatCard(panel, "Завершено", completedCount.ToString(),
                "Успешно выполнено",
                AppColors.SuccessColor, xPos, 20, cardWidth, cardHeight);
            xPos += cardWidth + spacing;

            // Карточка 4: Моя выручка
            decimal myRevenue = myReservations
                .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed)
                .Sum(r => r.TotalPrice);
            CreateStatCard(panel, "Моя выручка", $"{myRevenue:N0} руб.",
                "За все время",
                AppColors.SecondaryColor, xPos, 20, cardWidth, cardHeight);
        }

        private void CreateStatCard(Panel parent, string title, string value, string subTitle, Color color,
                                   int x, int y, int width, int height)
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
            parent.Controls.Add(card);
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
            int buttonWidth = 200;
            int buttonHeight = 40;
            int spacing = 15;

            var btnNewReservation = CreateStyledButton("➕ Новое бронирование", xPos, 50, buttonWidth, buttonHeight, AppColors.SuccessColor);
            btnNewReservation.Click += (s, e) => tabControl.SelectedIndex = 4;
            xPos += buttonWidth + spacing;

            var btnPendingReservations = CreateStyledButton("⏳ Бронирования на подтверждении", xPos, 50, buttonWidth, buttonHeight, AppColors.WarningColor);
            btnPendingReservations.Click += (s, e) =>
            {
                tabControl.SelectedIndex = 1;
                cmbReservationStatus.SelectedIndex = 1;
            };
            xPos += buttonWidth + spacing;

            var btnExportData = CreateStyledButton("📥 Экспорт моих бронирований", xPos, 50, buttonWidth, buttonHeight, AppColors.PrimaryColor);
            btnExportData.Click += (s, e) => ExportMyReservations();

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(btnNewReservation);
            panel.Controls.Add(btnPendingReservations);
            panel.Controls.Add(btnExportData);
        }

        private void LoadMyRecentReservations(Panel panel)
        {
            var lblTitle = new Label
            {
                Text = "МОИ ПОСЛЕДНИЕ БРОНИРОВАНИЯ",
                Location = new Point(15, 15),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.DarkColor
            };

            var reservations = dataManager.LoadReservations()
                .Where(r => r.WorkerId == Session.CurrentUser.Id)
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
            dgv.Columns.Add("Client", "Клиент");
            dgv.Columns.Add("Tour", "Тур");
            dgv.Columns.Add("Date", "Дата");
            dgv.Columns.Add("Persons", "Чел.");
            dgv.Columns.Add("Status", "Статус");
            dgv.Columns.Add("Amount", "Сумма");

            foreach (var r in reservations)
            {
                var tour = tours.FirstOrDefault(t => t.Id == r.TourId);
                var client = users.FirstOrDefault(u => u.Id == r.ClientId);
                var status = GetStatusName(r.Status);
                var statusColor = GetStatusColor(r.Status);

                dgv.Rows.Add(r.Id,
                    client?.FullName ?? "Не найден",
                    tour?.Name ?? "Не найден",
                    r.ReservationDate.ToString("dd.MM.yyyy"),
                    r.PersonsCount,
                    status,
                    $"{r.TotalPrice} руб.");

                // Раскрашиваем строку по статусу
                var row = dgv.Rows[dgv.Rows.Count - 2];
                row.DefaultCellStyle.BackColor = statusColor;
                row.DefaultCellStyle.ForeColor = Color.Black;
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

        private Color GetStatusColor(ReservationStatus status)
        {
            switch (status)
            {
                case ReservationStatus.Pending:
                    return Color.FromArgb(255, 243, 205); // Светло-желтый
                case ReservationStatus.Confirmed:
                    return Color.FromArgb(212, 237, 218); // Светло-зеленый
                case ReservationStatus.Cancelled:
                    return Color.FromArgb(248, 215, 218); // Светло-красный
                case ReservationStatus.Completed:
                    return Color.FromArgb(209, 231, 255); // Светло-синий
                default:
                    return Color.White;
            }
        }

        private void InitializeReservationsTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var panelToolbar = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1160, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            int yPos = 15;
            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, yPos),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchReservation = new TextBox
            {
                Location = new Point(80, yPos - 3),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10),
               
            };
            txtSearchReservation.TextChanged += TxtSearchReservation_TextChanged;

            var lblStatus = new Label
            {
                Text = "Статус:",
                Location = new Point(350, yPos),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            cmbReservationStatus = new ComboBox
            {
                Location = new Point(410, yPos - 3),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbReservationStatus.Items.AddRange(new object[] { "Все", "Ожидание", "Подтверждено", "Отменено", "Завершено" });
            cmbReservationStatus.SelectedIndex = 0;
            cmbReservationStatus.SelectedIndexChanged += CmbReservationStatus_SelectedIndexChanged;

            yPos = 50;
            var btnChangeStatus = CreateStyledButton("✎ Изменить статус", 20, yPos, 150, 30, AppColors.WarningColor);
            btnChangeStatus.Click += BtnEditReservation_Click;

            var btnCancel = CreateStyledButton("× Отменить", 180, yPos, 120, 30, AppColors.DangerColor);
            btnCancel.Click += BtnCancelReservation_Click;

            var btnComplete = CreateStyledButton("✓ Завершить", 310, yPos, 120, 30, AppColors.SuccessColor);
            btnComplete.Click += BtnCompleteReservation_Click;

            var btnExport = CreateStyledButton("📥 Экспорт CSV", 440, yPos, 150, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvReservations, $"my_reservations_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchReservation);
            panelToolbar.Controls.Add(lblStatus);
            panelToolbar.Controls.Add(cmbReservationStatus);
            panelToolbar.Controls.Add(btnChangeStatus);
            panelToolbar.Controls.Add(btnCancel);
            panelToolbar.Controls.Add(btnComplete);
            panelToolbar.Controls.Add(btnExport);

            dgvReservations = new DataGridView
            {
                Location = new Point(10, 100),
                Size = new Size(1160, 450),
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
            dgvReservations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(72, 151, 208);
            dgvReservations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReservations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvReservations.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            new DataGridViewSorter(dgvReservations);

            // Раскрашивание строк по статусу
            dgvReservations.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 5) // Столбец статуса
                {
                    var cell = dgvReservations.Rows[e.RowIndex].Cells[e.ColumnIndex];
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
            tab.Controls.Add(dgvReservations);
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

            var btnExport = CreateStyledButton("📥 Экспорт CSV", 950, 10, 150, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvTours, $"tours_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchTour);
            panelToolbar.Controls.Add(btnExport);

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
            dgvTours.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            dgvTours.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTours.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            new DataGridViewSorter(dgvTours);

            // Раскрашивание строк по доступности мест
            dgvTours.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 7) // Столбец "Доступно мест"
                {
                    var cell = dgvTours.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (int.TryParse(cell.Value?.ToString(), out int places))
                    {
                        if (places < 5)
                            cell.Style.ForeColor = Color.Red;
                        else if (places < 10)
                            cell.Style.ForeColor = Color.Orange;
                        else
                            cell.Style.ForeColor = Color.Green;
                    }
                }
            };

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvTours);
        }

        private void InitializeClientsTab(TabPage tab)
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
                Text = "Поиск клиента:",
                Location = new Point(20, 15),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearchClient = new TextBox
            {
                Location = new Point(130, 12),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 10),
               
            };
            txtSearchClient.TextChanged += TxtSearchClient_TextChanged;

            var btnExport = CreateStyledButton("📥 Экспорт CSV", 950, 10, 150, 30, AppColors.PrimaryColor);
            btnExport.Click += (s, e) => ExportHelper.ExportToCsv(dgvClients, $"clients_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearchClient);
            panelToolbar.Controls.Add(btnExport);

            dgvClients = new DataGridView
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

            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            new DataGridViewSorter(dgvClients);

            tab.Controls.Add(panelToolbar);
            tab.Controls.Add(dgvClients);
        }

        private void InitializeNewReservationTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "НОВОЕ БРОНИРОВАНИЕ",
                Location = new Point(20, 20),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent
            };

            var panelForm = new Panel
            {
                Location = new Point(50, 80),
                Size = new Size(1080, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Делаем закругленные углы для панели
            panelForm.Paint += (s, e) =>
            {
                using (GraphicsPath path = GetRoundedRectangle(panelForm.ClientRectangle, 10))
                using (SolidBrush brush = new SolidBrush(panelForm.BackColor))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }

                // Рисуем рамку
                using (GraphicsPath path = GetRoundedRectangle(panelForm.ClientRectangle, 10))
                using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            int yPos = 40;
            int labelWidth = 180;
            int controlX = 200;
            int controlWidth = 350;

            // Выбор клиента
            var lblClient = new Label
            {
                Text = "Клиент:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var cmbClient = new ComboBox
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            yPos += 45;

            // Выбор тура
            var lblTour = new Label
            {
                Text = "Тур:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var cmbTour = new ComboBox
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            yPos += 45;

            // Количество человек
            var lblPersons = new Label
            {
                Text = "Количество человек:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var nudPersons = new NumericUpDown
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 35),
                Font = new Font("Segoe UI", 10),
                Minimum = 1,
                Maximum = 20,
                Value = 1,
                BorderStyle = BorderStyle.FixedSingle
            };

            yPos += 45;

            // Информация о цене
            var lblPriceInfo = new Label
            {
                Text = "Цена за человека:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblPriceValue = new Label
            {
                Text = "0 руб.",
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = AppColors.PrimaryColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            yPos += 45;

            // Общая стоимость
            var lblTotal = new Label
            {
                Text = "Общая стоимость:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblTotalValue = new Label
            {
                Text = "0 руб.",
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = AppColors.SuccessColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            yPos += 50;

            // Примечания
            var lblNotes = new Label
            {
                Text = "Примечания:",
                Location = new Point(50, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            var txtNotes = new TextBox
            {
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 80),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            yPos += 100;

            // Кнопка создания
            var btnCreate = new Button
            {
                Text = "СОЗДАТЬ БРОНИРОВАНИЕ",
                Location = new Point(controlX, yPos),
                Size = new Size(controlWidth, 45),
                BackColor = AppColors.SuccessColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 154, 76);
            btnCreate.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 134, 66);
            btnCreate.Click += (s, e) => CreateNewReservation(cmbClient, cmbTour, nudPersons, txtNotes, lblPriceValue, lblTotalValue);

            // Заполняем комбобоксы
            LoadClientsToComboBox(cmbClient);
            LoadToursToComboBox(cmbTour);

            // Обновляем цену при выборе тура
            cmbTour.SelectedIndexChanged += (s, e) => UpdatePriceInfo(cmbTour, nudPersons, lblPriceValue, lblTotalValue);
            nudPersons.ValueChanged += (s, e) => UpdatePriceInfo(cmbTour, nudPersons, lblPriceValue, lblTotalValue);

            panelForm.Controls.Add(lblClient);
            panelForm.Controls.Add(cmbClient);
            panelForm.Controls.Add(lblTour);
            panelForm.Controls.Add(cmbTour);
            panelForm.Controls.Add(lblPersons);
            panelForm.Controls.Add(nudPersons);
            panelForm.Controls.Add(lblPriceInfo);
            panelForm.Controls.Add(lblPriceValue);
            panelForm.Controls.Add(lblTotal);
            panelForm.Controls.Add(lblTotalValue);
            panelForm.Controls.Add(lblNotes);
            panelForm.Controls.Add(txtNotes);
            panelForm.Controls.Add(btnCreate);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelForm);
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

        private void UpdatePriceInfo(ComboBox cmbTour, NumericUpDown nudPersons, Label lblPrice, Label lblTotal)
        {
            if (cmbTour.SelectedItem != null && cmbTour.SelectedValue is int tourId)
            {
                var tours = dataManager.LoadTours();
                var tour = tours.FirstOrDefault(t => t.Id == tourId);

                if (tour != null)
                {
                    decimal pricePerPerson = tour.Price;
                    decimal total = pricePerPerson * nudPersons.Value;

                    lblPrice.Text = $"{pricePerPerson:N0} руб.";
                    lblTotal.Text = $"{total:N0} руб.";
                }
            }
        }

        private void InitializeStatsTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(245, 245, 245);

            var lblTitle = new Label
            {
                Text = "МОЯ СТАТИСТИКА",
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

            LoadWorkerStatistics(panelContainer);

            tab.Controls.Add(lblTitle);
            tab.Controls.Add(panelContainer);
        }

        private void LoadAllData()
        {
            LoadReservations();
            LoadTours();
            LoadClients();
        }

        private void LoadReservations()
        {
            var reservations = dataManager.LoadReservations()
                .Where(r => r.WorkerId == Session.CurrentUser.Id)
                .ToList();

            var users = dataManager.LoadUsers();
            var tours = dataManager.LoadTours();

            var result = reservations.Select(r => new
            {
                r.Id,
                Тур = tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Не найден",
                Клиент = users.FirstOrDefault(u => u.Id == r.ClientId)?.FullName ?? "Не найден",
                Телефон = users.FirstOrDefault(u => u.Id == r.ClientId)?.Phone ?? "",
                Дата_бронирования = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                Количество_человек = r.PersonsCount,
                Сумма = r.TotalPrice,
                Статус = GetStatusName(r.Status),
                Примечания = r.Notes
            }).ToList();

            dgvReservations.DataSource = result;

            dgvReservations.Columns["Id"].Visible = false;
            dgvReservations.Columns["Тур"].HeaderText = "Тур";
            dgvReservations.Columns["Клиент"].HeaderText = "Клиент";
            dgvReservations.Columns["Телефон"].HeaderText = "Телефон";
            dgvReservations.Columns["Дата_бронирования"].HeaderText = "Дата бронирования";
            dgvReservations.Columns["Количество_человек"].HeaderText = "Кол-во чел.";
            dgvReservations.Columns["Сумма"].HeaderText = "Сумма (руб)";
            dgvReservations.Columns["Статус"].HeaderText = "Статус";
            dgvReservations.Columns["Примечания"].HeaderText = "Примечания";
        }

        private void LoadTours()
        {
            var tours = dataManager.LoadTours().Where(t => t.IsActive).ToList();

            dgvTours.DataSource = tours.Select(t => new
            {
                t.Id,
                Название = t.Name,
                Страна = t.Country,
                Город = t.City,
                Начало = t.StartDate.ToString("dd.MM.yyyy"),
                Окончание = t.EndDate.ToString("dd.MM.yyyy"),
                Цена = t.Price,
                Доступно_мест = t.AvailablePlaces,
                Статус = t.IsActive ? "Активен" : "Неактивен",
                Описание = t.Description.Length > 50 ? t.Description.Substring(0, 50) + "..." : t.Description
            }).ToList();

            dgvTours.Columns["Id"].Visible = false;
            dgvTours.Columns["Название"].HeaderText = "Название тура";
            dgvTours.Columns["Страна"].HeaderText = "Страна";
            dgvTours.Columns["Город"].HeaderText = "Город";
            dgvTours.Columns["Начало"].HeaderText = "Начало";
            dgvTours.Columns["Окончание"].HeaderText = "Окончание";
            dgvTours.Columns["Цена"].HeaderText = "Цена (руб)";
            dgvTours.Columns["Доступно_мест"].HeaderText = "Доступно мест";
            dgvTours.Columns["Статус"].HeaderText = "Статус";
            dgvTours.Columns["Описание"].HeaderText = "Описание";
        }

        private void LoadClients()
        {
            var clients = dataManager.LoadUsers()
                .Where(u => u.Role == UserRole.Client)
                .ToList();

            dgvClients.DataSource = clients.Select(c => new
            {
                c.Id,
                ФИО = c.FullName,
                Email = c.Email,
                Телефон = c.Phone,
                Дата_регистрации = c.CreatedDate.ToString("dd.MM.yyyy")
            }).ToList();

            dgvClients.Columns["Id"].Visible = false;
            dgvClients.Columns["ФИО"].HeaderText = "ФИО";
            dgvClients.Columns["Email"].HeaderText = "Email";
            dgvClients.Columns["Телефон"].HeaderText = "Телефон";
            dgvClients.Columns["Дата_регистрации"].HeaderText = "Дата регистрации";
        }

        private void LoadClientsToComboBox(ComboBox comboBox)
        {
            var clients = dataManager.LoadUsers()
                .Where(u => u.Role == UserRole.Client)
                .OrderBy(u => u.FullName)
                .Select(c => new { Display = $"{c.FullName} | {c.Phone} | {c.Email}", Id = c.Id })
                .ToList();

            comboBox.DisplayMember = "Display";
            comboBox.ValueMember = "Id";
            comboBox.DataSource = clients;

            if (comboBox.Items.Count > 0)
                comboBox.SelectedIndex = 0;
        }

        private void LoadToursToComboBox(ComboBox comboBox)
        {
            var tours = dataManager.LoadTours()
                .Where(t => t.IsActive && t.AvailablePlaces > 0 && t.StartDate > DateTime.Now)
                .OrderBy(t => t.Name)
                .Select(t => new {
                    Display = $"{t.Name} | {t.StartDate:dd.MM.yyyy}-{t.EndDate:dd.MM.yyyy} | {t.Price:N0} руб. | {t.AvailablePlaces} мест",
                    Id = t.Id,
                    Price = t.Price
                })
                .ToList();

            comboBox.DisplayMember = "Display";
            comboBox.ValueMember = "Id";
            comboBox.DataSource = tours;

            if (comboBox.Items.Count > 0)
                comboBox.SelectedIndex = 0;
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

        // Остальные методы (обработчики событий, фильтрация, создание бронирований и т.д.)
        // аналогичны предыдущей версии, но с обновленным стилем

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

        private void WorkerMainForm_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(240, 248, 255),
                Color.FromArgb(230, 240, 250),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void WorkerMainForm_FormClosing(object sender, FormClosingEventArgs e)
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

        // Дополнительные методы для экспорта и фильтрации
        private void ExportMyReservations()
        {
            var fileName = $"my_reservations_{Session.CurrentUser.Username}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            ExportHelper.ExportToCsv(dgvReservations, fileName);
        }

        private void TxtSearchReservation_TextChanged(object sender, EventArgs e)
        {
            // Реализация фильтрации
        }

        private void CmbReservationStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Реализация фильтрации по статусу
        }

        private void TxtSearchTour_TextChanged(object sender, EventArgs e)
        {
            // Реализация поиска туров
        }

        private void TxtSearchClient_TextChanged(object sender, EventArgs e)
        {
            // Реализация поиска клиентов
        }

        private void BtnEditReservation_Click(object sender, EventArgs e)
        {
            // Изменение статуса бронирования
        }

        private void BtnCancelReservation_Click(object sender, EventArgs e)
        {
            // Отмена бронирования
        }

        private void BtnCompleteReservation_Click(object sender, EventArgs e)
        {
            // Завершение бронирования
        }

        private void CreateNewReservation(ComboBox cmbClient, ComboBox cmbTour, NumericUpDown nudPersons,
                                         TextBox txtNotes, Label lblPrice, Label lblTotal)
        {
            // Создание нового бронирования
        }

        private void LoadWorkerStatistics(Panel panel)
        {
            // Загрузка статистики сотрудника
        }
    }
}