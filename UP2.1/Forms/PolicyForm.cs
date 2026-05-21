using System;
using System.Drawing;
using System.Windows.Forms;

namespace InsuranceApp
{
    public class PolicyForm : Form
    {
        private int? policyId;
        private DatabaseHelper db = new DatabaseHelper();

        private ComboBox cbClient, cbInsuranceType, cbCompany;
        private TextBox txtPolicyNumber;
        private DateTimePicker dtpStart, dtpEnd;
        private NumericUpDown numPremium, numInsurance, numFranchise;
        private ComboBox cbFrequency, cbStatus;
        private Button btnSave, btnCancel;

        public PolicyForm(int? id = null)
        {
            policyId = id;
            InitializeComponent();
            LoadComboBoxes();

            if (id.HasValue)
            {
                this.Text = "✏️ Редактирование статуса полиса";
                txtPolicyNumber.Enabled = false;
                cbClient.Enabled = false;
                cbInsuranceType.Enabled = false;
                cbCompany.Enabled = false;
                dtpStart.Enabled = false;
                dtpEnd.Enabled = false;
                numPremium.Enabled = false;
                numInsurance.Enabled = false;
                numFranchise.Enabled = false;
                cbFrequency.Enabled = false;
            }
            else
            {
                this.Text = "➕ Добавление полиса";
                txtPolicyNumber.Text = db.GeneratePolicyNumber();
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(550, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.Padding = new Padding(15);
            table.ColumnCount = 2;
            table.RowCount = 12;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            int row = 0;

            AddComboRow(table, row++, "Клиент:", out cbClient);
            AddRow(table, row++, "Номер полиса:", out txtPolicyNumber, true);
            AddComboRow(table, row++, "Тип страхования:", out cbInsuranceType);
            AddComboRow(table, row++, "Страховая компания:", out cbCompany);
            AddDateRow(table, row++, "Дата начала:", out dtpStart);
            AddDateRow(table, row++, "Дата окончания:", out dtpEnd);
            AddNumericRow(table, row++, "Страховая премия (₽):", out numPremium, 10000000);
            AddNumericRow(table, row++, "Страховая сумма (₽):", out numInsurance, 100000000);
            AddNumericRow(table, row++, "Франшиза (₽):", out numFranchise, 10000000);
            AddComboRow(table, row++, "Периодичность:", out cbFrequency);
            AddComboRow(table, row++, "Статус:", out cbStatus);

            // Заполнение комбобоксов
            cbFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFrequency.Items.AddRange(new[] { "single", "monthly", "quarterly", "yearly" });
            cbFrequency.SelectedIndex = 0;

            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Items.AddRange(new[] { "active", "expired", "cancelled", "suspended" });
            cbStatus.SelectedIndex = 0;

            this.Controls.Add(table);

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
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += (s, e) => this.Close();

            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCancel);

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
            datePicker.Value = DateTime.Now.AddDays(30);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(datePicker, 1, row);
        }

        private void AddNumericRow(TableLayoutPanel table, int row, string label, out NumericUpDown numeric, decimal maximum)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 10);

            numeric = new NumericUpDown();
            numeric.Dock = DockStyle.Fill;
            numeric.DecimalPlaces = 2;
            numeric.ThousandsSeparator = true;
            numeric.Maximum = maximum;
            numeric.Font = new Font("Segoe UI", 10);

            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(numeric, 1, row);
        }

        private void LoadComboBoxes()
        {
            // Клиенты
            cbClient.DataSource = db.GetClientsForComboBox();
            cbClient.DisplayMember = "full_name";
            cbClient.ValueMember = "id";
            cbClient.SelectedIndex = -1;

            // Типы страхования
            cbInsuranceType.DataSource = db.GetInsuranceTypes();
            cbInsuranceType.DisplayMember = "type_name";
            cbInsuranceType.ValueMember = "id";
            cbInsuranceType.SelectedIndex = -1;

            // Страховые компании
            cbCompany.DataSource = db.GetInsuranceCompanies();
            cbCompany.DisplayMember = "company_name";
            cbCompany.ValueMember = "id";
            cbCompany.SelectedIndex = -1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (cbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPolicyNumber.Text))
            {
                MessageBox.Show("Введите номер полиса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpEnd.Value <= dtpStart.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (policyId.HasValue)
                {
                    // Обновление статуса
                    db.UpdatePolicyStatus(policyId.Value, cbStatus.SelectedItem.ToString(), "");
                    MessageBox.Show("Статус полиса обновлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Добавление нового полиса
                    Policy policy = new Policy();
                    policy.PolicyNumber = txtPolicyNumber.Text;
                    policy.ClientId = Convert.ToInt32(cbClient.SelectedValue);

                    if (cbInsuranceType.SelectedValue != null)
                        policy.InsuranceTypeId = Convert.ToInt32(cbInsuranceType.SelectedValue);
                    if (cbCompany.SelectedValue != null)
                        policy.CompanyId = Convert.ToInt32(cbCompany.SelectedValue);

                    policy.StartDate = dtpStart.Value;
                    policy.EndDate = dtpEnd.Value;
                    policy.PremiumAmount = numPremium.Value;
                    policy.InsuranceAmount = numInsurance.Value;
                    policy.FranchiseAmount = numFranchise.Value;
                    policy.PaymentFrequency = cbFrequency.SelectedItem.ToString();
                    policy.PolicyStatus = "active";

                    db.AddPolicy(policy);
                    MessageBox.Show("Полис успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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