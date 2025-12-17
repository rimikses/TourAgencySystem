using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class LoginForm : Form
    {
        private DataManager dataManager;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Panel panelLogin;
        private ComboBox comboRole;
        private Label lblRole;
        private Label lblError;
        private Button btnExit;
        private PictureBox pictureBoxLogo;
        private LinkLabel linkRegister;
        private CheckBox checkRemember;

        public LoginForm()
        {
            InitializeComponents();
            dataManager = new DataManager();
            dataManager.InitializeSampleData();
        }

        private void InitializeComponents()
        {
            // Настройка формы
            this.ClientSize = new Size(500, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Туристическое агентство - Вход";
            this.BackColor = Color.White;
            this.Paint += LoginForm_Paint;

            // Логотип
            pictureBoxLogo = new PictureBox
            {
                Size = new Size(80, 80),
                Location = new Point(210, 30),
                BackColor = Color.Transparent,
                Image = CreateLogoImage(),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // Заголовок
            lblTitle = new Label
            {
                AutoSize = false,
                Size = new Size(450, 60),
                Location = new Point(25, 120),
                Text = "ТУРИСТИЧЕСКОЕ АГЕНТСТВО\r\nСистема учета путевок",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Панель для логина
            panelLogin = new Panel
            {
                Size = new Size(400, 320),
                Location = new Point(50, 200),
                BackColor = Color.FromArgb(255, 255, 255, 240),
                BorderStyle = BorderStyle.None
            };

            // Метка для имени пользователя
            lblUsername = new Label
            {
                Text = "Имя пользователя:",
                Location = new Point(50, 40),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent
            };

            // Поле для имени пользователя
            txtUsername = new TextBox
            {
                Location = new Point(50, 70),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = AppColors.DarkColor
            };
            txtUsername.Enter += (s, e) => txtUsername.BackColor = Color.FromArgb(240, 240, 240);
            txtUsername.Leave += (s, e) => txtUsername.BackColor = Color.White;

            // Метка для пароля
            lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(50, 120),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent
            };

            // Поле для пароля
            txtPassword = new TextBox
            {
                Location = new Point(50, 150),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '•',
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = AppColors.DarkColor
            };
            txtPassword.Enter += (s, e) => txtPassword.BackColor = Color.FromArgb(240, 240, 240);
            txtPassword.Leave += (s, e) => txtPassword.BackColor = Color.White;

            // CheckBox "Запомнить меня"
            checkRemember = new CheckBox
            {
                Text = "Запомнить меня",
                Location = new Point(50, 195),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent
            };

            // Метка для роли
            lblRole = new Label
            {
                Text = "Роль входа:",
                Location = new Point(50, 230),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.DarkColor,
                BackColor = Color.Transparent
            };

            // Выпадающий список для роли
            comboRole = new ComboBox
            {
                Location = new Point(50, 260),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = AppColors.DarkColor
            };
            comboRole.Items.AddRange(new object[] { "Администратор", "Сотрудник", "Клиент" });
            comboRole.SelectedIndex = 0;

            // Кнопка входа
            btnLogin = new Button
            {
                Text = "ВОЙТИ",
                Location = new Point(50, 310),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = AppColors.PrimaryColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(31, 118, 175);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = AppColors.PrimaryColor;

            // Ссылка "Регистрация"
            linkRegister = new LinkLabel
            {
                Text = "Нет аккаунта? Зарегистрироваться",
                Location = new Point(150, 520),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.White,
                ActiveLinkColor = Color.FromArgb(200, 200, 255),
                BackColor = Color.Transparent
            };
            linkRegister.Click += LinkRegister_Click;

            // Метка для ошибок
            lblError = new Label
            {
                Location = new Point(50, 560),
                Size = new Size(400, 30),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                BackColor = Color.Transparent
            };

            // Кнопка выхода
            btnExit = new Button
            {
                Text = "ВЫХОД",
                Location = new Point(200, 550),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(120, 120, 120),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(100, 100, 100);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.FromArgb(120, 120, 120);

            // Добавляем элементы на панель
            panelLogin.Controls.Add(lblUsername);
            panelLogin.Controls.Add(txtUsername);
            panelLogin.Controls.Add(lblPassword);
            panelLogin.Controls.Add(txtPassword);
            panelLogin.Controls.Add(checkRemember);
            panelLogin.Controls.Add(lblRole);
            panelLogin.Controls.Add(comboRole);
            panelLogin.Controls.Add(btnLogin);

            // Добавляем элементы на форму
            this.Controls.Add(pictureBoxLogo);
            this.Controls.Add(lblTitle);
            this.Controls.Add(panelLogin);
            this.Controls.Add(linkRegister);
            this.Controls.Add(lblError);
            this.Controls.Add(btnExit);
        }

        private Image CreateLogoImage()
        {
            Bitmap bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Фон
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 80, 80),
                    AppColors.PrimaryColor,
                    AppColors.SecondaryColor,
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(brush, 0, 0, 80, 80);
                }

                // Иконка самолета
                using (Pen pen = new Pen(Color.White, 3))
                using (Font font = new Font("Wingdings", 20))
                {
                    g.DrawString("ù", font, Brushes.White, 22, 25);
                }
            }
            return bmp;
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            // Рисуем градиентный фон
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                AppColors.GradientStart,
                AppColors.GradientEnd,
                90f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            // Рисуем тень для панели
            Rectangle shadowRect = new Rectangle(
                panelLogin.Left + 5,
                panelLogin.Top + 5,
                panelLogin.Width,
                panelLogin.Height);
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(shadowBrush, shadowRect);
            }

            // Рисуем закругленную панель
            using (GraphicsPath path = GetRoundedRectangle(panelLogin.Bounds, 15))
            using (SolidBrush brush = new SolidBrush(panelLogin.BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }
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

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            UserRole selectedRole = (UserRole)(comboRole.SelectedIndex + 1);

            // Проверка ввода
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Пожалуйста, заполните все поля");
                return;
            }

            // Загрузка пользователей
            var users = dataManager.LoadUsers();
            var user = users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password &&
                u.Role == selectedRole);

            if (user != null)
            {
                lblError.Visible = false;

                // Сохраняем текущего пользователя
                Session.CurrentUser = user;

                // Сохраняем данные если выбрано "Запомнить меня"
                if (checkRemember.Checked)
                {
                    AppSettings.LastUsername = username;
                    AppSettings.LastRole = comboRole.SelectedIndex;
                }
                else
                {
                    // Очищаем настройки
                    AppSettings.LastUsername = "";
                    AppSettings.LastRole = 0;
                }

                // Открываем главную форму в зависимости от роли
                OpenMainForm(user.Role);
            }
            else
            {
                ShowError("Неверное имя пользователя, пароль или роль");
            }
        }

        private void LinkRegister_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Для регистрации обратитесь к администратору системы.",
                "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void OpenMainForm(UserRole role)
        {
            this.Hide();

            switch (role)
            {
                case UserRole.Admin:
                    new AdminMainForm().Show();
                    break;
                case UserRole.Worker:
                    new WorkerMainForm().Show();
                    break;
                case UserRole.Client:
                    new ClientMainForm().Show();
                    break;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Загружаем сохраненные данные
            if (!string.IsNullOrEmpty(AppSettings.LastUsername))
            {
                txtUsername.Text = AppSettings.LastUsername;
                comboRole.SelectedIndex = AppSettings.LastRole;
                checkRemember.Checked = true;
                txtPassword.Focus();
            }
            else
            {
                txtUsername.Focus();
            }
        }
    }
}