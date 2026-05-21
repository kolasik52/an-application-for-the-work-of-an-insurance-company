using System;
using System.Drawing;
using System.Windows.Forms;

namespace InsuranceApp
{
    public class MainForm : Form
    {
        private TabControl tabControl;
        private DataGridView dgvClients;
        private DataGridView dgvPolicies;
        private DataGridView dgvCases;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStats;
        private ToolStripStatusLabel lblUser;
        private ToolStripButton btnRefresh;
        private ToolStripButton btnLogout;
        private ToolStripButton btnAddClient;
        private ToolStripButton btnEditClient;
        private ToolStripButton btnDeleteClient;
        private ToolStripButton btnAddPolicy;
        private ToolStripButton btnEditPolicy;
        private ToolStripButton btnDeletePolicy;
        private ToolStripButton btnAddCase;
        private ToolStripButton btnEditCase;
        private DatabaseHelper db = new DatabaseHelper();

        public MainForm()
        {
            this.Text = "Страховая система - " + Config.CurrentUser.FullName + " (" + Config.CurrentUser.RoleName.ToUpper() + ")";
            this.Size = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            CreateMenuStrip();
            CreateStatusBar();
            CreateToolbars();
            CreateTabs();
            LoadData();
            UpdateStats();
        }

        private void CreateMenuStrip()
        {
            MenuStrip menuStrip = new MenuStrip();

            // Файл
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("📁 Файл");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход", null, (s, e) => {
                Config.CurrentUser = null;
                new LoginForm().Show();
                this.Close();
            });
            fileMenu.DropDownItems.Add(exitItem);

            // Данные
            ToolStripMenuItem dataMenu = new ToolStripMenuItem("📊 Данные");
            ToolStripMenuItem refreshItem = new ToolStripMenuItem("Обновить все", null, (s, e) => { LoadData(); UpdateStats(); });
            dataMenu.DropDownItems.Add(refreshItem);

            // Отчеты
            ToolStripMenuItem reportsMenu = new ToolStripMenuItem("📈 Отчеты");
            ToolStripMenuItem statsItem = new ToolStripMenuItem("Статистика", null, (s, e) => { UpdateStats(); MessageBox.Show("Статистика обновлена"); });
            reportsMenu.DropDownItems.Add(statsItem);

            // Справка
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("❓ Справка");
            ToolStripMenuItem aboutItem = new ToolStripMenuItem("О программе", null, (s, e) => {
                MessageBox.Show("Страховая система\nВерсия 1.0\nРазработано для учета договоров страхования", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            helpMenu.DropDownItems.Add(aboutItem);

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(dataMenu);
            menuStrip.Items.Add(reportsMenu);
            menuStrip.Items.Add(helpMenu);

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void CreateStatusBar()
        {
            statusStrip = new StatusStrip();
            statusStrip.Font = new Font("Segoe UI", 9);

            lblStats = new ToolStripStatusLabel("Загрузка...");
            lblStats.Spring = true;
            statusStrip.Items.Add(lblStats);

            statusStrip.Items.Add(new ToolStripStatusLabel("|"));

            lblUser = new ToolStripStatusLabel("👤 " + Config.CurrentUser.FullName + " (" + Config.CurrentUser.RoleName + ")");
            statusStrip.Items.Add(lblUser);

            this.Controls.Add(statusStrip);
        }

        private void CreateToolbars()
        {
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.Font = new Font("Segoe UI", 9);

            btnRefresh = new ToolStripButton("🔄 Обновить", null, (s, e) => { LoadData(); UpdateStats(); });
            btnLogout = new ToolStripButton("🚪 Выход", null, (s, e) => {
                Config.CurrentUser = null;
                new LoginForm().Show();
                this.Close();
            });

            toolStrip.Items.Add(btnRefresh);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnLogout);

            this.Controls.Add(toolStrip);
        }

        private void CreateTabs()
        {
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10);

            // ========== Вкладка КЛИЕНТЫ ==========
            TabPage tabClients = new TabPage("🏢 Клиенты");

            // Панель инструментов для клиентов
            ToolStrip clientToolbar = new ToolStrip();
            btnAddClient = new ToolStripButton("➕ Добавить клиента", null, (s, e) => {
                new ClientForm().ShowDialog();
                LoadData();
                UpdateStats();
            });
            btnEditClient = new ToolStripButton("✏️ Редактировать", null, (s, e) => { EditClient(); });
            btnDeleteClient = new ToolStripButton("🗑️ Удалить", null, (s, e) => { DeleteClient(); });

            clientToolbar.Items.Add(btnAddClient);
            clientToolbar.Items.Add(btnEditClient);
            clientToolbar.Items.Add(btnDeleteClient);

            dgvClients = new DataGridView();
            dgvClients.Dock = DockStyle.Fill;
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvClients.ReadOnly = true;
            dgvClients.AllowUserToAddRows = false;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.MultiSelect = false;
            dgvClients.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditClient(); };

            Panel clientPanel = new Panel();
            clientPanel.Dock = DockStyle.Fill;
            clientPanel.Controls.Add(dgvClients);
            clientPanel.Controls.Add(clientToolbar);
            clientToolbar.Dock = DockStyle.Top;
            tabClients.Controls.Add(clientPanel);

            // ========== Вкладка ПОЛИСЫ ==========
            TabPage tabPolicies = new TabPage("📄 Полисы");

            ToolStrip policyToolbar = new ToolStrip();
            btnAddPolicy = new ToolStripButton("➕ Добавить полис", null, (s, e) => {
                new PolicyForm().ShowDialog();
                LoadData();
                UpdateStats();
            });
            btnEditPolicy = new ToolStripButton("✏️ Изменить статус", null, (s, e) => { EditPolicy(); });
            btnDeletePolicy = new ToolStripButton("🗑️ Удалить полис", null, (s, e) => { DeletePolicy(); });

            policyToolbar.Items.Add(btnAddPolicy);
            policyToolbar.Items.Add(btnEditPolicy);
            policyToolbar.Items.Add(btnDeletePolicy);

            dgvPolicies = new DataGridView();
            dgvPolicies.Dock = DockStyle.Fill;
            dgvPolicies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPolicies.ReadOnly = true;
            dgvPolicies.AllowUserToAddRows = false;
            dgvPolicies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPolicies.MultiSelect = false;

            Panel policyPanel = new Panel();
            policyPanel.Dock = DockStyle.Fill;
            policyPanel.Controls.Add(dgvPolicies);
            policyPanel.Controls.Add(policyToolbar);
            policyToolbar.Dock = DockStyle.Top;
            tabPolicies.Controls.Add(policyPanel);

            // ========== Вкладка СТРАХОВЫЕ СЛУЧАИ ==========
            TabPage tabCases = new TabPage("⚠️ Страховые случаи");

            ToolStrip caseToolbar = new ToolStrip();
            btnAddCase = new ToolStripButton("➕ Добавить случай", null, (s, e) => {
                new InsuranceCaseForm().ShowDialog();
                LoadData();
                UpdateStats();
            });
            btnEditCase = new ToolStripButton("✏️ Изменить статус", null, (s, e) => { EditCase(); });

            caseToolbar.Items.Add(btnAddCase);
            caseToolbar.Items.Add(btnEditCase);

            dgvCases = new DataGridView();
            dgvCases.Dock = DockStyle.Fill;
            dgvCases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCases.ReadOnly = true;
            dgvCases.AllowUserToAddRows = false;
            dgvCases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCases.MultiSelect = false;
            dgvCases.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCase(); };

            Panel casePanel = new Panel();
            casePanel.Dock = DockStyle.Fill;
            casePanel.Controls.Add(dgvCases);
            casePanel.Controls.Add(caseToolbar);
            caseToolbar.Dock = DockStyle.Top;
            tabCases.Controls.Add(casePanel);

            tabControl.TabPages.Add(tabClients);
            tabControl.TabPages.Add(tabPolicies);
            tabControl.TabPages.Add(tabCases);

            this.Controls.Add(tabControl);
        }

        private void LoadData()
        {
            try
            {
                dgvClients.DataSource = db.GetClients();
                dgvPolicies.DataSource = db.GetPolicies();
                dgvCases.DataSource = db.GetInsuranceCases();

                // Скрываем колонку ID
                if (dgvClients.Columns.Contains("id"))
                    dgvClients.Columns["id"].Visible = false;
                if (dgvPolicies.Columns.Contains("id"))
                    dgvPolicies.Columns["id"].Visible = false;
                if (dgvCases.Columns.Contains("id"))
                    dgvCases.Columns["id"].Visible = false;

                // Настройка заголовков
                if (dgvClients.Columns.Contains("full_name"))
                    dgvClients.Columns["full_name"].HeaderText = "ФИО";
                if (dgvClients.Columns.Contains("passport_number"))
                    dgvClients.Columns["passport_number"].HeaderText = "Паспорт";
                if (dgvClients.Columns.Contains("agent_name"))
                    dgvClients.Columns["agent_name"].HeaderText = "Агент";

                if (dgvPolicies.Columns.Contains("policy_number"))
                    dgvPolicies.Columns["policy_number"].HeaderText = "Номер полиса";
                if (dgvPolicies.Columns.Contains("client_name"))
                    dgvPolicies.Columns["client_name"].HeaderText = "Клиент";
                if (dgvPolicies.Columns.Contains("premium_amount"))
                    dgvPolicies.Columns["premium_amount"].HeaderText = "Сумма премии";

                if (dgvCases.Columns.Contains("case_number"))
                    dgvCases.Columns["case_number"].HeaderText = "Номер дела";
                if (dgvCases.Columns.Contains("policy_number"))
                    dgvCases.Columns["policy_number"].HeaderText = "Полис";
                if (dgvCases.Columns.Contains("case_status"))
                    dgvCases.Columns["case_status"].HeaderText = "Статус";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStats()
        {
            try
            {
                int clients = db.GetClientsCount();
                int policies = db.GetActivePoliciesCount();
                int cases = db.GetPendingCasesCount();
                decimal premium = db.GetTotalPremium();
                decimal payouts = db.GetTotalPayouts();

                lblStats.Text = "📊 Статистика: Клиентов: " + clients +
                               " | Активных полисов: " + policies +
                               " | Заявок в работе: " + cases +
                               " | Сумма премий: " + premium.ToString("N2") + " ₽" +
                               " | Выплачено: " + payouts.ToString("N2") + " ₽";
            }
            catch (Exception ex)
            {
                lblStats.Text = "Ошибка статистики: " + ex.Message;
            }
        }

        private void EditClient()
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["id"].Value);
                ClientForm form = new ClientForm(id);
                form.ShowDialog();
                LoadData();
                UpdateStats();
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteClient()
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                string name = dgvClients.SelectedRows[0].Cells["full_name"].Value.ToString();
                if (MessageBox.Show("Удалить клиента \"" + name + "\"?\nБудут удалены все его полисы и страховые случаи!", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["id"].Value);
                    db.DeleteClient(id);
                    LoadData();
                    UpdateStats();
                    MessageBox.Show("Клиент удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditPolicy()
        {
            if (dgvPolicies.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPolicies.SelectedRows[0].Cells["id"].Value);
                PolicyForm form = new PolicyForm(id);
                form.ShowDialog();
                LoadData();
                UpdateStats();
            }
            else
            {
                MessageBox.Show("Выберите полис для изменения статуса", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeletePolicy()
        {
            if (dgvPolicies.SelectedRows.Count > 0)
            {
                string number = dgvPolicies.SelectedRows[0].Cells["policy_number"].Value.ToString();
                if (MessageBox.Show("Удалить полис \"" + number + "\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvPolicies.SelectedRows[0].Cells["id"].Value);
                    db.DeletePolicy(id);
                    LoadData();
                    UpdateStats();
                    MessageBox.Show("Полис удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите полис для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditCase()
        {
            if (dgvCases.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvCases.SelectedRows[0].Cells["id"].Value);
                InsuranceCaseForm form = new InsuranceCaseForm(id);
                form.ShowDialog();
                LoadData();
                UpdateStats();
            }
            else
            {
                MessageBox.Show("Выберите страховой случай для изменения статуса", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}