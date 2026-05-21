using System;
using System.Drawing;
using System.Windows.Forms;

namespace InsuranceApp
{
    public class ClientForm : Form
    {
        private int? clientId;
        private DatabaseHelper db = new DatabaseHelper();
        private Client client;

        private TextBox txtLastName, txtFirstName, txtPatronymic;
        private DateTimePicker dtpBirthDate;
        private TextBox txtPassportSeries, txtPassportNumber, txtPassportIssuedBy;
        private DateTimePicker dtpPassportIssueDate;
        private TextBox txtInn, txtSnils;
        private TextBox txtPhone, txtPhoneSecondary, txtEmail;
        private TextBox txtAddressRegister, txtAddressActual;
        private ComboBox cbCategory, cbAgent;
        private CheckBox chkVerified;
        private TextBox txtNotes;
        private Button btnSave, btnCancel;

        public ClientForm(int? id = null)
        {
            clientId = id;
            InitializeComponent();
            LoadCategories();

            if (Config.IsAdmin)
            {
                LoadAgents();
            }

            if (id.HasValue)
            {
                this.Text = "✏️ Редактирование клиента";
                LoadClient();
            }
            else
            {
                this.Text = "➕ Добавление клиента";
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(850, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.AutoScroll = true;
            mainPanel.Padding = new Padding(15);

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.ColumnCount = 2;
            table.RowCount = 22;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            table.Width = 800;

            int row = 0;

            // ФИО
            AddRow(table, row++, "Фамилия:", out txtLastName, true);
            AddRow(table, row++, "Имя:", out txtFirstName, true);
            AddRow(table, row++, "Отчество:", out txtPatronymic, false);

            // Личные данные
            AddDateRow(table, row++, "Дата рождения:", out dtpBirthDate);

            // Паспортные данные
            AddRow(table, row++, "Серия паспорта:", out txtPassportSeries, false);
            AddRow(table, row++, "Номер паспорта:", out txtPassportNumber, true);
            AddRow(table, row++, "Кем выдан:", out txtPassportIssuedBy, false);
            AddDateRow(table, row++, "Дата выдачи:", out dtpPassportIssueDate);

            // ИНН, СНИЛС
            AddRow(table, row++, "ИНН:", out txtInn, false);
            AddRow(table, row++, "СНИЛС:", out txtSnils, false);

            // Контакты
            AddRow(table, row++, "Телефон:", out txtPhone, true);
            AddRow(table, row++, "Доп. телефон:", out txtPhoneSecondary, false);
            AddRow(table, row++, "Email:", out txtEmail, false);

            // Адреса
            AddMultilineRow(table, row++, "Адрес регистрации:", out txtAddressRegister);
            AddMultilineRow(table, row++, "Адрес проживания:", out txtAddressActual);

            // Категория и агент
            AddComboRow(table, row++, "Категория клиента:", out cbCategory);

            if (Config.IsAdmin)
            {
                AddComboRow(table, row++, "Агент:", out cbAgent);
            }

            // Статус
            AddCheckRow(table, row++, "Верифицирован:", out chkVerified);

            // Примечания
            AddMultilineRow(table, row++, "Примечания:", out txtNotes);

            mainPanel.Controls.Add(table);

            // Кнопки
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 60;
            buttonPanel.Padding = new Padding(10);

            btnSave = new Button();
            btnSave.Text = "💾 Сохранить";
            btnSave.Size = new Size(120, 40);
            btnSave.Location = new Point(10, 10);
            btnSave.BackColor = Color.DarkBlue;
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "❌ Отмена";
            btnCancel.Size = new Size(120, 40);
            btnCancel.Location = new Point(140, 10);
            btnCancel.BackColor = Color.LightGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += (s, e) => this.Close();

            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCancel);

            this.Controls.Add(mainPanel);
            this.Controls.Add(buttonPanel);
        }

        private void AddRow(TableLayoutPanel table, int row, string label, out TextBox textBox, bool required)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);
            if (required) lbl.ForeColor = Color.Red;

            textBox = new TextBox();
            textBox.Dock = DockStyle.Fill;
            textBox.Font = new Font("Segoe UI", 10);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(textBox, 1, row);
        }

        private void AddDateRow(TableLayoutPanel table, int row, string label, out DateTimePicker datePicker)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);

            datePicker = new DateTimePicker();
            datePicker.Dock = DockStyle.Fill;
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Font = new Font("Segoe UI", 10);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(datePicker, 1, row);
        }

        private void AddComboRow(TableLayoutPanel table, int row, string label, out ComboBox comboBox)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);

            comboBox = new ComboBox();
            comboBox.Dock = DockStyle.Fill;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.Font = new Font("Segoe UI", 10);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(comboBox, 1, row);
        }

        private void AddMultilineRow(TableLayoutPanel table, int row, string label, out TextBox textBox)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.TopRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);

            textBox = new TextBox();
            textBox.Dock = DockStyle.Fill;
            textBox.Multiline = true;
            textBox.Height = 60;
            textBox.Font = new Font("Segoe UI", 10);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(textBox, 1, row);
        }

        private void AddCheckRow(TableLayoutPanel table, int row, string label, out CheckBox checkBox)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);

            checkBox = new CheckBox();
            checkBox.Dock = DockStyle.Fill;
            checkBox.Text = "";
            checkBox.CheckAlign = ContentAlignment.MiddleLeft;

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(checkBox, 1, row);
        }

        private void LoadCategories()
        {
            cbCategory.DataSource = db.GetClientCategories();
            cbCategory.DisplayMember = "category_name";
            cbCategory.ValueMember = "id";
            cbCategory.SelectedIndex = -1;
        }

        private void LoadAgents()
        {
            cbAgent.DataSource = db.GetAgents();
            cbAgent.DisplayMember = "full_name";
            cbAgent.ValueMember = "id";
            cbAgent.SelectedIndex = -1;
        }

        private void LoadClient()
        {
            client = db.GetClientById(clientId.Value);
            if (client == null) return;

            txtLastName.Text = client.LastName;
            txtFirstName.Text = client.FirstName;
            txtPatronymic.Text = client.Patronymic;

            if (client.BirthDate.HasValue)
                dtpBirthDate.Value = client.BirthDate.Value;

            txtPassportSeries.Text = client.PassportSeries;
            txtPassportNumber.Text = client.PassportNumber;
            txtPassportIssuedBy.Text = client.PassportIssuedBy;

            if (client.PassportIssueDate.HasValue)
                dtpPassportIssueDate.Value = client.PassportIssueDate.Value;

            txtInn.Text = client.Inn;
            txtSnils.Text = client.Snils;
            txtPhone.Text = client.Phone;
            txtPhoneSecondary.Text = client.PhoneSecondary;
            txtEmail.Text = client.Email;
            txtAddressRegister.Text = client.AddressRegister;
            txtAddressActual.Text = client.AddressActual;

            if (client.CategoryId.HasValue)
                cbCategory.SelectedValue = client.CategoryId.Value;

            if (Config.IsAdmin && client.AgentId.HasValue)
                cbAgent.SelectedValue = client.AgentId.Value;

            chkVerified.Checked = client.IsVerified;
            txtNotes.Text = client.Notes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassportNumber.Text))
            {
                MessageBox.Show("Введите номер паспорта", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Client newClient = new Client();
                newClient.Id = clientId ?? 0;
                newClient.LastName = txtLastName.Text.Trim();
                newClient.FirstName = txtFirstName.Text.Trim();
                newClient.Patronymic = txtPatronymic.Text.Trim();
                newClient.BirthDate = dtpBirthDate.Value;
                newClient.PassportSeries = txtPassportSeries.Text.Trim();
                newClient.PassportNumber = txtPassportNumber.Text.Trim();
                newClient.PassportIssuedBy = txtPassportIssuedBy.Text.Trim();
                newClient.PassportIssueDate = dtpPassportIssueDate.Value;
                newClient.Inn = txtInn.Text.Trim();
                newClient.Snils = txtSnils.Text.Trim();
                newClient.Phone = txtPhone.Text.Trim();
                newClient.PhoneSecondary = txtPhoneSecondary.Text.Trim();
                newClient.Email = txtEmail.Text.Trim();
                newClient.AddressRegister = txtAddressRegister.Text.Trim();
                newClient.AddressActual = txtAddressActual.Text.Trim();

                if (cbCategory.SelectedValue != null)
                    newClient.CategoryId = Convert.ToInt32(cbCategory.SelectedValue);

                if (Config.IsAdmin && cbAgent != null && cbAgent.SelectedValue != null)
                    newClient.AgentId = Convert.ToInt32(cbAgent.SelectedValue);

                newClient.IsVerified = chkVerified.Checked;
                newClient.Notes = txtNotes.Text.Trim();

                if (clientId.HasValue)
                {
                    db.UpdateClient(newClient);
                    MessageBox.Show("Клиент успешно обновлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    db.AddClient(newClient);
                    MessageBox.Show("Клиент успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}