using System;
using System.Drawing;
using System.Windows.Forms;

namespace InsuranceApp
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private DatabaseHelper db = new DatabaseHelper();

        public LoginForm()
        {
            this.Text = "Страховая система - Авторизация";
            this.Size = new Size(450, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "📋 Учет договоров страхования";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(50, 25);
            lblTitle.Size = new Size(350, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Подзаголовок
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Введите учетные данные";
            lblSubtitle.Font = new Font("Segoe UI", 10);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(50, 65);
            lblSubtitle.Size = new Size(350, 25);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // Логин
            Label lblUser = new Label();
            lblUser.Text = "👤 Логин:";
            lblUser.Location = new Point(50, 110);
            lblUser.Size = new Size(100, 30);
            lblUser.Font = new Font("Segoe UI", 10);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(160, 110);
            txtUsername.Size = new Size(230, 30);
            txtUsername.Font = new Font("Segoe UI", 10);

            // Пароль
            Label lblPass = new Label();
            lblPass.Text = "🔒 Пароль:";
            lblPass.Location = new Point(50, 155);
            lblPass.Size = new Size(100, 30);
            lblPass.Font = new Font("Segoe UI", 10);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(160, 155);
            txtPassword.Size = new Size(230, 30);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.PasswordChar = '*';

            // Кнопка входа
            btnLogin = new Button();
            btnLogin.Text = "Войти в систему";
            btnLogin.Location = new Point(120, 210);
            btnLogin.Size = new Size(200, 45);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.BackColor = Color.DarkBlue;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += BtnLogin_Click;

            // Информация
            Label lblInfo = new Label();
            lblInfo.Text = "Тестовые учетные записи:\nadmin / admin123\nagent / agent123";
            lblInfo.Font = new Font("Segoe UI", 8);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Location = new Point(50, 270);
            lblInfo.Size = new Size(350, 50);
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblInfo);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Вход...";

            try
            {
                User user = db.Authenticate(txtUsername.Text, txtPassword.Text);

                if (user != null && user.IsActive)
                {
                    Config.CurrentUser = user;
                    db.UpdateLastLogin(user.Id);

                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Войти в систему";
            }
        }
    }
}