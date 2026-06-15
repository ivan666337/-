namespace курсовая
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();

            this.tabTransactions = new System.Windows.Forms.TabPage();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.tabAccounts = new System.Windows.Forms.TabPage();
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.tabBudgets = new System.Windows.Forms.TabPage();
            this.tabReports = new System.Windows.Forms.TabPage();

            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.lblUser = new System.Windows.Forms.Label();
            this.cmbUser = new System.Windows.Forms.ComboBox();
            this.lblAccount = new System.Windows.Forms.Label();
            this.cmbAccount = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpTransactionDate = new System.Windows.Forms.DateTimePicker();
            this.btnSaveTransaction = new System.Windows.Forms.Button();
            this.btnDeleteTransaction = new System.Windows.Forms.Button();

            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.lblUserPib = new System.Windows.Forms.Label();
            this.txtUserPib = new System.Windows.Forms.TextBox();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.txtUserRole = new System.Windows.Forms.TextBox();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.txtUserEmail = new System.Windows.Forms.TextBox();
            this.btnSaveUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();

            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.lblAccTitle = new System.Windows.Forms.Label();
            this.txtAccTitle = new System.Windows.Forms.TextBox();
            this.lblAccCurrency = new System.Windows.Forms.Label();
            this.txtAccCurrency = new System.Windows.Forms.TextBox();
            this.lblAccBalance = new System.Windows.Forms.Label();
            this.txtAccBalance = new System.Windows.Forms.TextBox();
            this.btnSaveAccount = new System.Windows.Forms.Button();
            this.btnDeleteAccount = new System.Windows.Forms.Button();

            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.lblCatName = new System.Windows.Forms.Label();
            this.txtCatName = new System.Windows.Forms.TextBox();
            this.lblCatType = new System.Windows.Forms.Label();
            this.cmbCatType = new System.Windows.Forms.ComboBox();
            this.lblCatDesc = new System.Windows.Forms.Label();
            this.txtCatDesc = new System.Windows.Forms.TextBox();
            this.btnSaveCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();

            this.dgvBudgets = new System.Windows.Forms.DataGridView();
            this.lblBudgetCategory = new System.Windows.Forms.Label();
            this.cmbBudgetCategory = new System.Windows.Forms.ComboBox();
            this.lblLimitAmount = new System.Windows.Forms.Label();
            this.txtLimitAmount = new System.Windows.Forms.TextBox();
            this.lblBudgetPeriod = new System.Windows.Forms.Label();
            this.cmbBudgetPeriod = new System.Windows.Forms.ComboBox();
            this.btnSaveBudget = new System.Windows.Forms.Button();
            this.btnDeleteBudget = new System.Windows.Forms.Button();

            this.lblReportFrom = new System.Windows.Forms.Label();
            this.dtpReportFrom = new System.Windows.Forms.DateTimePicker();
            this.lblReportTo = new System.Windows.Forms.Label();
            this.dtpReportTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.pnlReportSummary = new System.Windows.Forms.Panel();
            this.lblSummaryIncome = new System.Windows.Forms.Label();
            this.lblSummaryExpense = new System.Windows.Forms.Label();
            this.lblSummaryNet = new System.Windows.Forms.Label();
            this.lblReportTitle = new System.Windows.Forms.Label();

            this.tabControl1.SuspendLayout();
            this.tabTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabAccounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.tabCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabBudgets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).BeginInit();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            this.tabControl1.Controls.Add(this.tabTransactions);
            this.tabControl1.Controls.Add(this.tabUsers);
            this.tabControl1.Controls.Add(this.tabAccounts);
            this.tabControl1.Controls.Add(this.tabCategories);
            this.tabControl1.Controls.Add(this.tabBudgets);
            this.tabControl1.Controls.Add(this.tabReports);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1050, 590);
            this.tabControl1.TabIndex = 0;

            this.tabTransactions.Controls.Add(this.dgvTransactions);
            this.tabTransactions.Controls.Add(this.lblUser);
            this.tabTransactions.Controls.Add(this.cmbUser);
            this.tabTransactions.Controls.Add(this.lblAccount);
            this.tabTransactions.Controls.Add(this.cmbAccount);
            this.tabTransactions.Controls.Add(this.lblCategory);
            this.tabTransactions.Controls.Add(this.cmbCategory);
            this.tabTransactions.Controls.Add(this.lblAmount);
            this.tabTransactions.Controls.Add(this.txtAmount);
            this.tabTransactions.Controls.Add(this.lblDate);
            this.tabTransactions.Controls.Add(this.dtpTransactionDate);
            this.tabTransactions.Controls.Add(this.btnSaveTransaction);
            this.tabTransactions.Controls.Add(this.btnDeleteTransaction);
            this.tabTransactions.Location = new System.Drawing.Point(4, 22);
            this.tabTransactions.Name = "tabTransactions";
            this.tabTransactions.Padding = new System.Windows.Forms.Padding(3);
            this.tabTransactions.Size = new System.Drawing.Size(1042, 564);
            this.tabTransactions.TabIndex = 0;
            this.tabTransactions.Text = "Транзакції";
            this.tabTransactions.UseVisualStyleBackColor = true;

            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new System.Drawing.Point(6, 6);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new System.Drawing.Size(780, 552);
            this.dgvTransactions.TabIndex = 0;

            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(800, 12);
            this.lblUser.Text = "Користувач:";

            this.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUser.FormattingEnabled = true;
            this.cmbUser.Location = new System.Drawing.Point(800, 28);
            this.cmbUser.Size = new System.Drawing.Size(225, 21);

            this.lblAccount.AutoSize = true;
            this.lblAccount.Location = new System.Drawing.Point(800, 62);
            this.lblAccount.Text = "Рахунок:";

            this.cmbAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccount.FormattingEnabled = true;
            this.cmbAccount.Location = new System.Drawing.Point(800, 78);
            this.cmbAccount.Size = new System.Drawing.Size(225, 21);

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(800, 112);
            this.lblCategory.Text = "Категорія:";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(800, 128);
            this.cmbCategory.Size = new System.Drawing.Size(225, 21);

            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(800, 162);
            this.lblAmount.Text = "Сума:";

            this.txtAmount.Location = new System.Drawing.Point(800, 178);
            this.txtAmount.Size = new System.Drawing.Size(225, 20);

            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(800, 212);
            this.lblDate.Text = "Дата:";

            this.dtpTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTransactionDate.Location = new System.Drawing.Point(800, 228);
            this.dtpTransactionDate.Size = new System.Drawing.Size(225, 20);
            this.dtpTransactionDate.Value = System.DateTime.Now;

            this.btnSaveTransaction.BackColor = System.Drawing.Color.Honeydew;
            this.btnSaveTransaction.Location = new System.Drawing.Point(800, 268);
            this.btnSaveTransaction.Size = new System.Drawing.Size(225, 35);
            this.btnSaveTransaction.Text = "Зберегти транзакцію";
            this.btnSaveTransaction.UseVisualStyleBackColor = false;
            this.btnSaveTransaction.Click += new System.EventHandler(this.btnSaveTransaction_Click);

            this.btnDeleteTransaction.BackColor = System.Drawing.Color.MistyRose;
            this.btnDeleteTransaction.Location = new System.Drawing.Point(800, 312);
            this.btnDeleteTransaction.Size = new System.Drawing.Size(225, 35);
            this.btnDeleteTransaction.Text = "Видалити вибрану";
            this.btnDeleteTransaction.UseVisualStyleBackColor = false;
            this.btnDeleteTransaction.Click += new System.EventHandler(this.btnDeleteTransaction_Click);

            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Controls.Add(this.lblUserPib);
            this.tabUsers.Controls.Add(this.txtUserPib);
            this.tabUsers.Controls.Add(this.lblUserRole);
            this.tabUsers.Controls.Add(this.txtUserRole);
            this.tabUsers.Controls.Add(this.lblUserEmail);
            this.tabUsers.Controls.Add(this.txtUserEmail);
            this.tabUsers.Controls.Add(this.btnSaveUser);
            this.tabUsers.Controls.Add(this.btnDeleteUser);
            this.tabUsers.Location = new System.Drawing.Point(4, 22);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(1042, 564);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "Користувачі";
            this.tabUsers.UseVisualStyleBackColor = true;

            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(6, 6);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(780, 552);
            this.dgvUsers.TabIndex = 0;

            this.lblUserPib.AutoSize = true;
            this.lblUserPib.Location = new System.Drawing.Point(800, 12);
            this.lblUserPib.Text = "ПІБ:";

            this.txtUserPib.Location = new System.Drawing.Point(800, 28);
            this.txtUserPib.Size = new System.Drawing.Size(225, 20);

            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Location = new System.Drawing.Point(800, 62);
            this.lblUserRole.Text = "Роль:";

            this.txtUserRole.Location = new System.Drawing.Point(800, 78);
            this.txtUserRole.Size = new System.Drawing.Size(225, 20);

            this.lblUserEmail.AutoSize = true;
            this.lblUserEmail.Location = new System.Drawing.Point(800, 112);
            this.lblUserEmail.Text = "Email:";

            this.txtUserEmail.Location = new System.Drawing.Point(800, 128);
            this.txtUserEmail.Size = new System.Drawing.Size(225, 20);

            this.btnSaveUser.BackColor = System.Drawing.Color.Honeydew;
            this.btnSaveUser.Location = new System.Drawing.Point(800, 168);
            this.btnSaveUser.Size = new System.Drawing.Size(225, 35);
            this.btnSaveUser.Text = "Зберегти користувача";
            this.btnSaveUser.UseVisualStyleBackColor = false;
            this.btnSaveUser.Click += new System.EventHandler(this.btnSaveUser_Click);

            this.btnDeleteUser.BackColor = System.Drawing.Color.MistyRose;
            this.btnDeleteUser.Location = new System.Drawing.Point(800, 212);
            this.btnDeleteUser.Size = new System.Drawing.Size(225, 35);
            this.btnDeleteUser.Text = "Видалити користувача";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);

            this.tabAccounts.Controls.Add(this.dgvAccounts);
            this.tabAccounts.Controls.Add(this.lblAccTitle);
            this.tabAccounts.Controls.Add(this.txtAccTitle);
            this.tabAccounts.Controls.Add(this.lblAccCurrency);
            this.tabAccounts.Controls.Add(this.txtAccCurrency);
            this.tabAccounts.Controls.Add(this.lblAccBalance);
            this.tabAccounts.Controls.Add(this.txtAccBalance);
            this.tabAccounts.Controls.Add(this.btnSaveAccount);
            this.tabAccounts.Controls.Add(this.btnDeleteAccount);
            this.tabAccounts.Location = new System.Drawing.Point(4, 22);
            this.tabAccounts.Name = "tabAccounts";
            this.tabAccounts.Size = new System.Drawing.Size(1042, 564);
            this.tabAccounts.TabIndex = 2;
            this.tabAccounts.Text = "Рахунки";
            this.tabAccounts.UseVisualStyleBackColor = true;

            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.Location = new System.Drawing.Point(6, 6);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(780, 552);
            this.dgvAccounts.TabIndex = 0;

            this.lblAccTitle.AutoSize = true;
            this.lblAccTitle.Location = new System.Drawing.Point(800, 12);
            this.lblAccTitle.Text = "Назва рахунку:";

            this.txtAccTitle.Location = new System.Drawing.Point(800, 28);
            this.txtAccTitle.Size = new System.Drawing.Size(225, 20);

            this.lblAccCurrency.AutoSize = true;
            this.lblAccCurrency.Location = new System.Drawing.Point(800, 62);
            this.lblAccCurrency.Text = "Валюта:";

            this.txtAccCurrency.Location = new System.Drawing.Point(800, 78);
            this.txtAccCurrency.Size = new System.Drawing.Size(225, 20);
            this.txtAccCurrency.Text = "UAH";

            this.lblAccBalance.AutoSize = true;
            this.lblAccBalance.Location = new System.Drawing.Point(800, 112);
            this.lblAccBalance.Text = "Початковий баланс:";

            this.txtAccBalance.Location = new System.Drawing.Point(800, 128);
            this.txtAccBalance.Size = new System.Drawing.Size(225, 20);
            this.txtAccBalance.Text = "0,00";

            this.btnSaveAccount.BackColor = System.Drawing.Color.Honeydew;
            this.btnSaveAccount.Location = new System.Drawing.Point(800, 168);
            this.btnSaveAccount.Size = new System.Drawing.Size(225, 35);
            this.btnSaveAccount.Text = "Зберегти рахунок";
            this.btnSaveAccount.UseVisualStyleBackColor = false;
            this.btnSaveAccount.Click += new System.EventHandler(this.btnSaveAccount_Click);

            this.btnDeleteAccount.BackColor = System.Drawing.Color.MistyRose;
            this.btnDeleteAccount.Location = new System.Drawing.Point(800, 212);
            this.btnDeleteAccount.Size = new System.Drawing.Size(225, 35);
            this.btnDeleteAccount.Text = "Видалити рахунок";
            this.btnDeleteAccount.UseVisualStyleBackColor = false;
            this.btnDeleteAccount.Click += new System.EventHandler(this.btnDeleteAccount_Click);

            this.tabCategories.Controls.Add(this.dgvCategories);
            this.tabCategories.Controls.Add(this.lblCatName);
            this.tabCategories.Controls.Add(this.txtCatName);
            this.tabCategories.Controls.Add(this.lblCatType);
            this.tabCategories.Controls.Add(this.cmbCatType);
            this.tabCategories.Controls.Add(this.lblCatDesc);
            this.tabCategories.Controls.Add(this.txtCatDesc);
            this.tabCategories.Controls.Add(this.btnSaveCategory);
            this.tabCategories.Controls.Add(this.btnDeleteCategory);
            this.tabCategories.Location = new System.Drawing.Point(4, 22);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Size = new System.Drawing.Size(1042, 564);
            this.tabCategories.TabIndex = 3;
            this.tabCategories.Text = "Категорії";
            this.tabCategories.UseVisualStyleBackColor = true;

            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.Location = new System.Drawing.Point(6, 6);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Size = new System.Drawing.Size(780, 552);
            this.dgvCategories.TabIndex = 0;

            this.lblCatName.AutoSize = true;
            this.lblCatName.Location = new System.Drawing.Point(800, 12);
            this.lblCatName.Text = "Назва категорії:";

            this.txtCatName.Location = new System.Drawing.Point(800, 28);
            this.txtCatName.Size = new System.Drawing.Size(225, 20);

            this.lblCatType.AutoSize = true;
            this.lblCatType.Location = new System.Drawing.Point(800, 62);
            this.lblCatType.Text = "Тип:";

            this.cmbCatType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatType.FormattingEnabled = true;
            this.cmbCatType.Items.AddRange(new object[] { "Дохід", "Розхід" });
            this.cmbCatType.Location = new System.Drawing.Point(800, 78);
            this.cmbCatType.Size = new System.Drawing.Size(225, 21);
            this.cmbCatType.SelectedIndex = 1;

            this.lblCatDesc.AutoSize = true;
            this.lblCatDesc.Location = new System.Drawing.Point(800, 112);
            this.lblCatDesc.Text = "Опис:";

            this.txtCatDesc.Location = new System.Drawing.Point(800, 128);
            this.txtCatDesc.Size = new System.Drawing.Size(225, 20);

            this.btnSaveCategory.BackColor = System.Drawing.Color.Honeydew;
            this.btnSaveCategory.Location = new System.Drawing.Point(800, 168);
            this.btnSaveCategory.Size = new System.Drawing.Size(225, 35);
            this.btnSaveCategory.Text = "Зберегти категорію";
            this.btnSaveCategory.UseVisualStyleBackColor = false;
            this.btnSaveCategory.Click += new System.EventHandler(this.btnSaveCategory_Click);

            this.btnDeleteCategory.BackColor = System.Drawing.Color.MistyRose;
            this.btnDeleteCategory.Location = new System.Drawing.Point(800, 212);
            this.btnDeleteCategory.Size = new System.Drawing.Size(225, 35);
            this.btnDeleteCategory.Text = "Видалити категорію";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);

            this.tabBudgets.Controls.Add(this.dgvBudgets);
            this.tabBudgets.Controls.Add(this.lblBudgetCategory);
            this.tabBudgets.Controls.Add(this.cmbBudgetCategory);
            this.tabBudgets.Controls.Add(this.lblLimitAmount);
            this.tabBudgets.Controls.Add(this.txtLimitAmount);
            this.tabBudgets.Controls.Add(this.lblBudgetPeriod);
            this.tabBudgets.Controls.Add(this.cmbBudgetPeriod);
            this.tabBudgets.Controls.Add(this.btnSaveBudget);
            this.tabBudgets.Controls.Add(this.btnDeleteBudget);
            this.tabBudgets.Location = new System.Drawing.Point(4, 22);
            this.tabBudgets.Name = "tabBudgets";
            this.tabBudgets.Size = new System.Drawing.Size(1042, 564);
            this.tabBudgets.TabIndex = 4;
            this.tabBudgets.Text = "Бюджети";
            this.tabBudgets.UseVisualStyleBackColor = true;

            this.dgvBudgets.AllowUserToAddRows = false;
            this.dgvBudgets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBudgets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBudgets.Location = new System.Drawing.Point(6, 6);
            this.dgvBudgets.Name = "dgvBudgets";
            this.dgvBudgets.ReadOnly = true;
            this.dgvBudgets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBudgets.Size = new System.Drawing.Size(780, 552);
            this.dgvBudgets.TabIndex = 0;

            this.lblBudgetCategory.AutoSize = true;
            this.lblBudgetCategory.Location = new System.Drawing.Point(800, 12);
            this.lblBudgetCategory.Text = "Категорія:";

            this.cmbBudgetCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBudgetCategory.FormattingEnabled = true;
            this.cmbBudgetCategory.Location = new System.Drawing.Point(800, 28);
            this.cmbBudgetCategory.Size = new System.Drawing.Size(225, 21);

            this.lblLimitAmount.AutoSize = true;
            this.lblLimitAmount.Location = new System.Drawing.Point(800, 62);
            this.lblLimitAmount.Text = "Ліміт витрат:";

            this.txtLimitAmount.Location = new System.Drawing.Point(800, 78);
            this.txtLimitAmount.Size = new System.Drawing.Size(225, 20);

            this.lblBudgetPeriod.AutoSize = true;
            this.lblBudgetPeriod.Location = new System.Drawing.Point(800, 112);
            this.lblBudgetPeriod.Text = "Період:";

            this.cmbBudgetPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBudgetPeriod.FormattingEnabled = true;
            this.cmbBudgetPeriod.Items.AddRange(new object[] { "Місяць", "Тиждень", "Рік" });
            this.cmbBudgetPeriod.Location = new System.Drawing.Point(800, 128);
            this.cmbBudgetPeriod.Size = new System.Drawing.Size(225, 21);
            this.cmbBudgetPeriod.SelectedIndex = 0;

            this.btnSaveBudget.BackColor = System.Drawing.Color.Honeydew;
            this.btnSaveBudget.Location = new System.Drawing.Point(800, 168);
            this.btnSaveBudget.Size = new System.Drawing.Size(225, 35);
            this.btnSaveBudget.Text = "Зберегти бюджет";
            this.btnSaveBudget.UseVisualStyleBackColor = false;
            this.btnSaveBudget.Click += new System.EventHandler(this.btnSaveBudget_Click);

            this.btnDeleteBudget.BackColor = System.Drawing.Color.MistyRose;
            this.btnDeleteBudget.Location = new System.Drawing.Point(800, 212);
            this.btnDeleteBudget.Size = new System.Drawing.Size(225, 35);
            this.btnDeleteBudget.Text = "Видалити бюджет";
            this.btnDeleteBudget.UseVisualStyleBackColor = false;
            this.btnDeleteBudget.Click += new System.EventHandler(this.btnDeleteBudget_Click);

            this.tabReports.Controls.Add(this.lblReportTitle);
            this.tabReports.Controls.Add(this.lblReportFrom);
            this.tabReports.Controls.Add(this.dtpReportFrom);
            this.tabReports.Controls.Add(this.lblReportTo);
            this.tabReports.Controls.Add(this.dtpReportTo);
            this.tabReports.Controls.Add(this.btnGenerateReport);
            this.tabReports.Controls.Add(this.dgvReport);
            this.tabReports.Controls.Add(this.pnlReportSummary);
            this.tabReports.Location = new System.Drawing.Point(4, 22);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(1042, 564);
            this.tabReports.TabIndex = 5;
            this.tabReports.Text = "Звіти";
            this.tabReports.UseVisualStyleBackColor = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 590);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(1066, 629);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система обліку сімейного бюджету";
            this.Load += new System.EventHandler(this.MainForm_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabTransactions.ResumeLayout(false);
            this.tabTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabAccounts.ResumeLayout(false);
            this.tabAccounts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabBudgets.ResumeLayout(false);
            this.tabBudgets.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).EndInit();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTransactions;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabAccounts;
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.TabPage tabBudgets;
        private System.Windows.Forms.TabPage tabReports;

        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cmbUser;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.ComboBox cmbAccount;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpTransactionDate;
        private System.Windows.Forms.Button btnSaveTransaction;
        private System.Windows.Forms.Button btnDeleteTransaction;

        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label lblUserPib;
        private System.Windows.Forms.TextBox txtUserPib;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.TextBox txtUserRole;
        private System.Windows.Forms.Label lblUserEmail;
        private System.Windows.Forms.TextBox txtUserEmail;
        private System.Windows.Forms.Button btnSaveUser;
        private System.Windows.Forms.Button btnDeleteUser;

        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Label lblAccTitle;
        private System.Windows.Forms.TextBox txtAccTitle;
        private System.Windows.Forms.Label lblAccCurrency;
        private System.Windows.Forms.TextBox txtAccCurrency;
        private System.Windows.Forms.Label lblAccBalance;
        private System.Windows.Forms.TextBox txtAccBalance;
        private System.Windows.Forms.Button btnSaveAccount;
        private System.Windows.Forms.Button btnDeleteAccount;

        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Label lblCatName;
        private System.Windows.Forms.TextBox txtCatName;
        private System.Windows.Forms.Label lblCatType;
        private System.Windows.Forms.ComboBox cmbCatType;
        private System.Windows.Forms.Label lblCatDesc;
        private System.Windows.Forms.TextBox txtCatDesc;
        private System.Windows.Forms.Button btnSaveCategory;
        private System.Windows.Forms.Button btnDeleteCategory;

        private System.Windows.Forms.DataGridView dgvBudgets;
        private System.Windows.Forms.Label lblBudgetCategory;
        private System.Windows.Forms.ComboBox cmbBudgetCategory;
        private System.Windows.Forms.Label lblLimitAmount;
        private System.Windows.Forms.TextBox txtLimitAmount;
        private System.Windows.Forms.Label lblBudgetPeriod;
        private System.Windows.Forms.ComboBox cmbBudgetPeriod;
        private System.Windows.Forms.Button btnSaveBudget;
        private System.Windows.Forms.Button btnDeleteBudget;

        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.Label lblReportFrom;
        private System.Windows.Forms.DateTimePicker dtpReportFrom;
        private System.Windows.Forms.Label lblReportTo;
        private System.Windows.Forms.DateTimePicker dtpReportTo;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel pnlReportSummary;
        private System.Windows.Forms.Label lblSummaryIncome;
        private System.Windows.Forms.Label lblSummaryExpense;
        private System.Windows.Forms.Label lblSummaryNet;
    }
}