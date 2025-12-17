using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class UserEditForm : Form
    {
        private User user;
        private DataManager dataManager;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private ComboBox cmbRole;
        private Button btnSave;
        private Button btnCancel;

        public UserEditForm(User user, DataManager dataManager)
        {
            this.user = user;
            this.dataManager = dataManager;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.ClientSize = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = user == null ? "Добавление пользователя" : "Редактирование пользователя";

            // Название формы
            var lblTitle = new Label
            {
                Text = this.Text,
                Location = new Point(20, 20),
                Size = new Size(360, 30),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppColors.PrimaryColor
            };

            // Логин
            var lblUsername = new Label
            {
                Text = "Логин:",
                Location = new Point(20, 70),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtUsername = new TextBox
            {
                Location = new Point(130, 70),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10)
            };

            // Пароль
            var lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(20, 105),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtPassword = new TextBox
            {
                Location = new Point(130, 105),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10),
                PasswordChar = user == null ? '*' : '\0'
            };

            // ФИО
            var lblFullName = new Label
            {
                Text = "ФИО:",
                Location = new Point(20, 140),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtFullName = new TextBox
            {
                Location = new Point(130, 140),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10)
            };

            // Email
            var lblEmail = new Label
            {
                Text = "Email:",
                Location = new Point(20, 175),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtEmail = new TextBox
            {
                Location = new Point(130, 175),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10)
            };

            // Телефон
            var lblPhone = new Label
            {
                Text = "Телефон:",
                Location = new Point(20, 210),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            txtPhone = new TextBox
            {
                Location = new Point(130, 210),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10)
            };

            // Роль
            var lblRole = new Label
            {
                Text = "Роль:",
                Location = new Point(20, 245),
                Size = new Size(100, 25),
                Font = new Font("Arial", 10)
            };

            cmbRole = new ComboBox
            {
                Location = new Point(130, 245),
                Size = new Size(230, 25),
                Font = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new object[] { "Администратор", "Сотрудник", "Клиент" });

            // Кнопки
            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(150, 290),
                Size = new Size(100, 30),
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
                Location = new Point(260, 290),
                Size = new Size(100, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Заполняем данные если редактируем
            if (user != null)
            {
                txtUsername.Text = user.Username;
                txtPassword.Text = user.Password;
                txtFullName.Text = user.FullName;
                txtEmail.Text = user.Email;
                txtPhone.Text = user.Phone;
                cmbRole.SelectedIndex = (int)user.Role - 1;
                txtPassword.PasswordChar = '\0'; // Показываем пароль при редактировании
            }
            else
            {
                cmbRole.SelectedIndex = 2; // По умолчанию клиент
            }

            // Добавляем элементы
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblFullName);
            this.Controls.Add(txtFullName);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(lblRole);
            this.Controls.Add(cmbRole);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Логин, Пароль, ФИО)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var users = dataManager.LoadUsers();

            // Проверка уникальности логина
            if (user == null || user.Username != txtUsername.Text)
            {
                if (users.Any(u => u.Username == txtUsername.Text))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (user == null)
            {
                // Добавление нового пользователя
                var newUser = new User
                {
                    Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1,
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Role = (UserRole)(cmbRole.SelectedIndex + 1),
                    CreatedDate = DateTime.Now
                };
                users.Add(newUser);
            }
            else
            {
                // Обновление существующего
                user.Username = txtUsername.Text;
                user.Password = txtPassword.Text;
                user.FullName = txtFullName.Text;
                user.Email = txtEmail.Text;
                user.Phone = txtPhone.Text;
                user.Role = (UserRole)(cmbRole.SelectedIndex + 1);
            }

            dataManager.SaveUsers(users);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}