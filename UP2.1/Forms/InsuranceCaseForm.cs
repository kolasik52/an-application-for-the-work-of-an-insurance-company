using System;
using System.Drawing;
using System.Windows.Forms;

namespace InsuranceApp
{
    public class InsuranceCaseForm : Form
    {
        private int? caseId;
        private DatabaseHelper db = new DatabaseHelper();

        private ComboBox cbPolicy;
        private TextBox txtCaseNumber;
        private DateTimePicker dtpEventDate;
        private TextBox txtEventLocation, txtEventDescription;
        private ComboBox cbEventType;
        private NumericUpDown numDamage, numRequested, numApproved, numPayout;
        private ComboBox cbStatus;
        private TextBox txtRejectionReason, txtNotes;
        private Button btnSave, btnCancel;

        public InsuranceCaseForm(int? id = null)
        {
            caseId = id;
            InitializeComponent();
            LoadPolicies();

            if (id.HasValue)
            {
                this.Text = "✏️ Изменение статуса страхового случая";
                txtCaseNumber.Enabled = false;
                cbPolicy.Enabled = false;
                dtpEventDate.Enabled = false;
                txtEventLocation.Enabled = false;
                txtEventDescription.Enabled = false;
                cbEventType.Enabled = false;
                numDamage.Enabled = false;
                numRequested.Enabled = false;
                LoadCase();
            }
            else
            {
                this.Text = "➕ Добавление страхового случая";
                txtCaseNumber.Text = db.GenerateCaseNumber();
                cbStatus.Visible = false;
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.Padding = new Padding(15);
            table.AutoScroll = true;
            table.ColumnCount = 2;
            table.RowCount = 12;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

            int row = 0;

            AddComboRow(table, row++, "Полис:", out cbPolicy);
            AddRow(table, row++, "Номер дела:", out txtCaseNumber, true);
            AddDateRow(table, row++, "Дата события:", out dtpEventDate);
            AddRow(table, row++, "Место события:", out txtEventLocation, false);
            AddMultilineRow(table, row++, "Описание:", out txtEventDescription);
            AddComboRow(table, row++, "Тип события:", out cbEventType);
            AddNumericRow(table, row++, "Сумма ущерба (₽):", out numDamage, 10000000);
            AddNumericRow(table, row++, "Запрошено (₽):", out numRequested, 10000000);

            if (caseId.HasValue)
            {
                AddNumericRow(table, row++, "Одобрено (₽):", out numApproved, 10000000);
                AddNumericRow(table, row++, "Выплачено (₽):", out numPayout, 10000000);
                AddComboRow(table, row++, "Статус:", out cbStatus);
                AddMultilineRow(table, row++, "Причина отказа:", out txtRejectionReason);
            }

            AddMultilineRow(table, row++, "Примечания:", out txtNotes);

            // Заполнение комбобоксов
            cbEventType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEventType.Items.AddRange(new[] { "accident", "theft", "damage", "illness", "death" });
            cbEventType.SelectedIndex = 0;

            if (caseId.HasValue)
            {
                cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                cbStatus.Items.AddRange(new[] { "registered", "under_review", "additional_docs", "approved", "paid", "rejected" });
                cbStatus.SelectedIndex = 0;
            }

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
            datePicker.Value = DateTime.Now;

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

        private void LoadPolicies()
        {
            cbPolicy.DataSource = db.GetPoliciesForComboBox();
            cbPolicy.DisplayMember = "policy_number";
            cbPolicy.ValueMember = "id";
            cbPolicy.SelectedIndex = -1;
        }

        private void LoadCase()
        {
            // Здесь можно загрузить данные дела для редактирования
            // В упрощенной версии оставляем пустым
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (cbPolicy.SelectedValue == null && !caseId.HasValue)
            {
                MessageBox.Show("Выберите полис", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCaseNumber.Text))
            {
                MessageBox.Show("Введите номер дела", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (caseId.HasValue)
                {
                    // Обновление статуса
                    decimal? approved = numApproved.Value > 0 ? numApproved.Value : (decimal?)null;
                    decimal? payout = numPayout.Value > 0 ? numPayout.Value : (decimal?)null;
                    string reason = txtRejectionReason.Text;
                    string status = cbStatus.SelectedItem.ToString();

                    db.UpdateInsuranceCaseStatus(caseId.Value, status, approved, payout, reason);
                    MessageBox.Show("Статус дела обновлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Добавление нового дела
                    InsuranceCase insuranceCase = new InsuranceCase();
                    insuranceCase.CaseNumber = txtCaseNumber.Text;
                    insuranceCase.PolicyId = Convert.ToInt32(cbPolicy.SelectedValue);
                    insuranceCase.EventDate = dtpEventDate.Value;
                    insuranceCase.EventLocation = txtEventLocation.Text;
                    insuranceCase.EventDescription = txtEventDescription.Text;
                    insuranceCase.EventType = cbEventType.SelectedItem.ToString();
                    insuranceCase.DamageAmount = numDamage.Value > 0 ? numDamage.Value : (decimal?)null;
                    insuranceCase.RequestedAmount = numRequested.Value > 0 ? numRequested.Value : (decimal?)null;
                    insuranceCase.CaseStatus = "registered";
                    insuranceCase.Notes = txtNotes.Text;

                    db.AddInsuranceCase(insuranceCase);
                    MessageBox.Show("Страховой случай успешно зарегистрирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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