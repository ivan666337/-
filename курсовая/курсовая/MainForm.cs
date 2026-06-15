using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;

namespace курсовая
{
    public partial class MainForm : Form
    {
        private bool isResetting = false;

        private TextBox txtTransactionDate;
        private ComboBox cmbUserRole;
        private ComboBox cmbAccCurrency;

        private Button btnEditTransaction;
        private Button btnEditUser;
        private Button btnEditAccount;
        private Button btnEditCategory;
        private Button btnEditBudget;

        private readonly Color ColorBgDark = Color.FromArgb(10, 10, 10);
        private readonly Color ColorPanelDark = Color.FromArgb(20, 20, 20);
        private readonly Color ColorGridDark = Color.FromArgb(15, 15, 15);
        private readonly Color ColorNeonGreen = Color.FromArgb(57, 255, 20);
        private readonly Color ColorBtnHover = Color.FromArgb(30, 150, 10);
        private readonly Color ColorSelectedRow = Color.FromArgb(25, 45, 25);

        private readonly Color ColorDeleteBg = Color.FromArgb(30, 10, 10);
        private readonly Color ColorDeleteNeon = Color.FromArgb(255, 60, 60);
        private readonly Color ColorDeleteHover = Color.FromArgb(90, 20, 20);

        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        public static extern void DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref RECT lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetDlgItem(IntPtr hDlg, int nIDDlgItem);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool SetWindowText(IntPtr hWnd, string lpString);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int EM_SETRECT = 0xB3;

        private const int IDYES = 6;
        private const int IDNO = 7;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private void CenterTextBoxText(TextBox textBox, int paddingTop)
        {
            if (textBox == null || !textBox.IsHandleCreated) return;
            RECT rect = new RECT
            {
                Left = 4,
                Top = paddingTop,
                Right = textBox.ClientSize.Width - 4,
                Bottom = textBox.ClientSize.Height
            };
            SendMessage(textBox.Handle, EM_SETRECT, IntPtr.Zero, ref rect);
        }

        private void EnableImmersiveDarkMode()
        {
            try
            {
                int useDarkMode = 1;
                DwmSetWindowAttribute(this.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
            }
            catch { }
        }

        private DialogResult ShowUkConfirm(string text, string caption)
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 10;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                IntPtr hDlg = FindWindow("#32770", caption);
                if (hDlg != IntPtr.Zero)
                {
                    IntPtr hYes = (IntPtr)GetDlgItem(hDlg, IDYES);
                    IntPtr hNo = (IntPtr)GetDlgItem(hDlg, IDNO);
                    if (hYes != IntPtr.Zero) SetWindowText(hYes, "Так");
                    if (hNo != IntPtr.Zero) SetWindowText(hNo, "Ні");
                }
                timer.Dispose();
            };
            timer.Start();

            return MessageBox.Show(text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        public MainForm()
        {
            InitializeComponent();

            foreach (Control control in this.Controls)
            {
                if (control is TabControl tc)
                {
                    tc.DrawMode = TabDrawMode.OwnerDrawFixed;
                    tc.DrawItem -= TabControl_DrawItem;
                    tc.DrawItem += TabControl_DrawItem;

                    tc.SizeMode = TabSizeMode.Fixed;
                    tc.ItemSize = new Size(120, 25);

                    tc.Paint -= TabControl_Paint;
                    tc.Paint += TabControl_Paint;

                    for (int i = tc.TabPages.Count - 1; i >= 0; i--)
                    {
                        TabPage page = tc.TabPages[i];
                        if (page.Text.Trim().ToLower() == "звіти" || page.Name == "tabReports" || page.Name.ToLower().Contains("report"))
                        {
                            tc.TabPages.Remove(page);
                        }
                    }
                }
            }

            if (cmbBudgetPeriod != null)
            {
                cmbBudgetPeriod.Items.Clear();
                cmbBudgetPeriod.Items.AddRange(new object[] { "День", "Тиждень", "Місяць", "Рік" });
            }

            txtAmount.TextChanged += MoneyTextBox_TextChanged;
            txtAccBalance.TextChanged += MoneyTextBox_TextChanged;
            txtLimitAmount.TextChanged += MoneyTextBox_TextChanged;

            if (this.txtUserRole != null)
            {
                Control parentContainer = this.txtUserRole.Parent;
                if (parentContainer != null)
                {
                    this.txtUserRole.Visible = false;
                    cmbUserRole = new ComboBox
                    {
                        Location = this.txtUserRole.Location,
                        Size = this.txtUserRole.Size,
                        Font = this.txtUserRole.Font,
                        Name = "cmbUserRole"
                    };
                    cmbUserRole.Items.AddRange(new object[] {
                        "Мама", "Тато", "Син", "Донька", "Дружина", "Чоловік", "Бабуся", "Дідусь", "Брат", "Сестра", "Інше"
                    });
                    parentContainer.Controls.Add(cmbUserRole);
                    cmbUserRole.BringToFront();
                }
            }

            if (this.txtAccCurrency != null)
            {
                Control parentContainer = this.txtAccCurrency.Parent;
                if (parentContainer != null)
                {
                    this.txtAccCurrency.Visible = false;
                    cmbAccCurrency = new ComboBox
                    {
                        Location = this.txtAccCurrency.Location,
                        Size = this.txtAccCurrency.Size,
                        Font = this.txtAccCurrency.Font,
                        Name = "cmbAccCurrency"
                    };
                    cmbAccCurrency.Items.AddRange(new object[] { "UAH", "USD", "EUR", "PLN", "GBP" });
                    parentContainer.Controls.Add(cmbAccCurrency);
                    cmbAccCurrency.BringToFront();
                }
            }

            dtpTransactionDate.Visible = false;
            txtTransactionDate = new TextBox
            {
                Location = new Point(dtpTransactionDate.Location.X, dtpTransactionDate.Location.Y + 2),
                Size = new Size(dtpTransactionDate.Width, dtpTransactionDate.Height - 2),
                Font = new Font(dtpTransactionDate.Font.FontFamily, 9.5F, FontStyle.Regular),
                BackColor = ColorBgDark,
                ForeColor = ColorNeonGreen,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };

            txtTransactionDate.GotFocus += (s, e) => { this.ActiveControl = null; };
            txtTransactionDate.Cursor = Cursors.Default;
            dtpTransactionDate.Parent.Controls.Add(txtTransactionDate);

            CreateEditButtons();

            SetupComboBoxVisuals(cmbCatType);
            SetupComboBoxVisuals(cmbBudgetCategory);
            SetupComboBoxVisuals(cmbUser);
            SetupComboBoxVisuals(cmbAccount);
            SetupComboBoxVisuals(cmbCategory);
            SetupComboBoxVisuals(cmbBudgetPeriod);
            SetupComboBoxVisuals(cmbUserRole);
            SetupComboBoxVisuals(cmbAccCurrency);

            ConfigureGridVisuals(dgvTransactions);
            ConfigureGridVisuals(dgvUsers);
            ConfigureGridVisuals(dgvAccounts);
            ConfigureGridVisuals(dgvCategories);
            ConfigureGridVisuals(dgvBudgets);

            EnableSmartSelection(dgvTransactions);
            EnableSmartSelection(dgvUsers);
            EnableSmartSelection(dgvAccounts);
            EnableSmartSelection(dgvCategories);
            EnableSmartSelection(dgvBudgets);

            BindSelectionToInputs();

            this.HandleCreated += (s, e) => ApplyTextBoxTextCentering();
        }

        private void CreateEditButtons()
        {
            if (btnSaveTransaction != null)
            {
                btnSaveTransaction.Text = "Додати транзакцію";
                btnEditTransaction = new Button { Text = "Редагувати", Size = btnSaveTransaction.Size, Font = btnSaveTransaction.Font, Name = "btnEditTransaction" };
                btnEditTransaction.Location = new Point(btnSaveTransaction.Location.X, btnSaveTransaction.Location.Y + btnSaveTransaction.Height + 6);
                btnEditTransaction.Click += btnEditTransaction_Click;
                btnSaveTransaction.Parent.Controls.Add(btnEditTransaction);
                if (btnDeleteTransaction != null) btnDeleteTransaction.Location = new Point(btnEditTransaction.Location.X, btnEditTransaction.Location.Y + btnEditTransaction.Height + 6);
            }

            if (btnSaveUser != null)
            {
                btnSaveUser.Text = "Додати користувача";
                btnEditUser = new Button { Text = "Редагувати", Size = btnSaveUser.Size, Font = btnSaveUser.Font, Name = "btnEditUser" };
                btnEditUser.Location = new Point(btnSaveUser.Location.X, btnSaveUser.Location.Y + btnSaveUser.Height + 6);
                btnEditUser.Click += btnEditUser_Click;
                btnSaveUser.Parent.Controls.Add(btnEditUser);
                if (btnDeleteUser != null) btnDeleteUser.Location = new Point(btnEditUser.Location.X, btnEditUser.Location.Y + btnEditUser.Height + 6);
            }

            if (btnSaveAccount != null)
            {
                btnSaveAccount.Text = "Додати рахунок";
                btnEditAccount = new Button { Text = "Редагувати", Size = btnSaveAccount.Size, Font = btnSaveAccount.Font, Name = "btnEditAccount" };
                btnEditAccount.Location = new Point(btnSaveAccount.Location.X, btnSaveAccount.Location.Y + btnSaveAccount.Height + 6);
                btnEditAccount.Click += btnEditAccount_Click;
                btnSaveAccount.Parent.Controls.Add(btnEditAccount);
                if (btnDeleteAccount != null) btnDeleteAccount.Location = new Point(btnEditAccount.Location.X, btnEditAccount.Location.Y + btnEditAccount.Height + 6);
            }

            if (btnSaveCategory != null)
            {
                btnSaveCategory.Text = "Додати категорію";
                btnEditCategory = new Button { Text = "Редагувати", Size = btnSaveCategory.Size, Font = btnSaveCategory.Font, Name = "btnEditCategory" };
                btnEditCategory.Location = new Point(btnSaveCategory.Location.X, btnSaveCategory.Location.Y + btnSaveCategory.Height + 6);
                btnEditCategory.Click += btnEditCategory_Click;
                btnSaveCategory.Parent.Controls.Add(btnEditCategory);
                if (btnDeleteCategory != null) btnDeleteCategory.Location = new Point(btnEditCategory.Location.X, btnEditCategory.Location.Y + btnEditCategory.Height + 6);
            }

            if (btnSaveBudget != null)
            {
                btnSaveBudget.Text = "Додати бюджет";
                btnEditBudget = new Button { Text = "Редагувати", Size = btnSaveBudget.Size, Font = btnSaveBudget.Font, Name = "btnEditBudget" };
                btnEditBudget.Location = new Point(btnSaveBudget.Location.X, btnSaveBudget.Location.Y + btnSaveBudget.Height + 6);
                btnEditBudget.Click += btnEditBudget_Click;
                btnSaveBudget.Parent.Controls.Add(btnEditBudget);
                if (btnDeleteBudget != null) btnDeleteBudget.Location = new Point(btnEditBudget.Location.X, btnEditBudget.Location.Y + btnEditBudget.Height + 6);
            }
        }

        private void SetupComboBoxVisuals(ComboBox cmb)
        {
            if (cmb == null) return;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.DrawMode = DrawMode.OwnerDrawFixed;

            cmb.DrawItem -= ComboBox_DrawItem;
            cmb.DrawItem += ComboBox_DrawItem;

            cmb.Paint -= ComboBox_Paint;
            cmb.Paint += ComboBox_Paint;
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || e.Index < 0) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bgSelectedColor = isSelected ? ColorSelectedRow : ColorGridDark;

            using (SolidBrush bgBrush = new SolidBrush(bgSelectedColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            string text = cmb.GetItemText(cmb.Items[e.Index]);

            TextRenderer.DrawText(e.Graphics, text, cmb.Font, e.Bounds, ColorNeonGreen,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void ComboBox_Paint(object sender, PaintEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null) return;

            using (Pen p = new Pen(ColorNeonGreen, 1))
            {
                Rectangle r = cmb.ClientRectangle;
                e.Graphics.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
            }
        }

        private void ApplyTextBoxTextCentering()
        {
            TextBox[] textBoxes = {
                txtAmount, txtAccBalance, txtLimitAmount, txtUserPib,
                txtUserEmail, txtAccTitle, txtCatName, txtCatDesc, txtTransactionDate
            };

            foreach (var txt in textBoxes)
            {
                if (txt != null) CenterTextBoxText(txt, 3);
            }
        }

        private void TabControl_Paint(object sender, PaintEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null) return;

            using (SolidBrush fillBrush = new SolidBrush(ColorBgDark))
            {
                e.Graphics.FillRectangle(fillBrush, tc.ClientRectangle);
            }
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabCount) return;

            Graphics g = e.Graphics;
            TabPage page = tc.TabPages[e.Index];
            Rectangle tabBounds = tc.GetTabRect(e.Index);
            bool isSelected = (tc.SelectedIndex == e.Index);

            using (SolidBrush bgBrush = new SolidBrush(isSelected ? ColorPanelDark : ColorBgDark))
            {
                g.FillRectangle(bgBrush, tabBounds);
            }

            using (Pen borderPen = new Pen(ColorNeonGreen, 1))
            {
                g.DrawRectangle(borderPen, tabBounds);
            }

            TextRenderer.DrawText(g, page.Text, tc.Font, tabBounds, ColorNeonGreen,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void MoneyTextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null || isResetting || string.IsNullOrEmpty(tb.Text)) return;

            isResetting = true;
            try
            {
                string raw = tb.Text.Replace(" ", "");
                int selectionStart = tb.SelectionStart;
                int oldLength = tb.Text.Length;

                if (decimal.TryParse(raw, out decimal number))
                {
                    tb.Text = string.Format(new CultureInfo("ru-RU"), "{0:#,##0}", Math.Round(number));
                    int newLength = tb.Text.Length;
                    tb.SelectionStart = Math.Max(0, selectionStart + (newLength - oldLength));
                }
            }
            catch { }
            isResetting = false;
        }

        private decimal ParseMoney(string text)
        {
            string clean = text.Replace(" ", "").Replace(".", ",");
            if (decimal.TryParse(clean, out decimal result)) return result;
            return 0;
        }

        private string FormatDateWithDay(DateTime dt)
        {
            CultureInfo ukCulture = new CultureInfo("uk-UA");
            string dayOfWeek = dt.ToString("dddd", ukCulture);
            if (!string.IsNullOrEmpty(dayOfWeek)) dayOfWeek = char.ToUpper(dayOfWeek[0]) + dayOfWeek.Substring(1);
            return $"{dt.ToString("dd.MM.yyyy HH:mm", ukCulture)} {dayOfWeek}";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "Система обліку сімейного бюджету";

            EnableImmersiveDarkMode();
            ApplyDarkTheme(this);

            LoadAllData();
            LoadComboboxes();
            RegisterGlobalClickHandlers(this);

            isResetting = true;
            ClearAllGridsSelection();
            ResetSelection();
            isResetting = false;
        }

        private void ApplyDarkTheme(Control root)
        {
            this.BackColor = ColorBgDark;

            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is MenuStrip ms)
                {
                    ms.BackColor = ColorBgDark;
                    ms.ForeColor = ColorNeonGreen;
                    foreach (ToolStripItem item in ms.Items)
                    {
                        item.BackColor = ColorBgDark;
                        item.ForeColor = ColorNeonGreen;
                    }
                }

                if (ctrl is TabControl tc)
                {
                    tc.BackColor = ColorBgDark;
                    foreach (TabPage page in tc.TabPages)
                    {
                        page.BackColor = ColorBgDark;
                        page.ForeColor = ColorNeonGreen;
                        ApplyDarkTheme(page);
                    }
                }
                else if (ctrl is Panel || ctrl is GroupBox)
                {
                    ctrl.BackColor = ColorPanelDark;
                    ctrl.ForeColor = ColorNeonGreen;
                    ApplyDarkTheme(ctrl);
                }
                else if (ctrl is Label)
                {
                    ctrl.ForeColor = ColorNeonGreen;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = ColorGridDark;
                    txt.ForeColor = ColorNeonGreen;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = ColorGridDark;
                    cmb.ForeColor = ColorNeonGreen;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);

                    if (btn.Name.ToLower().Contains("delete") || btn.Text.ToLower().Contains("видалити") || btn.Name.ToLower().Contains("remove"))
                    {
                        btn.BackColor = ColorDeleteBg;
                        btn.ForeColor = ColorDeleteNeon;
                        btn.FlatAppearance.BorderColor = ColorDeleteNeon;
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.MouseOverBackColor = ColorDeleteHover;
                        btn.FlatAppearance.MouseDownBackColor = ColorDeleteNeon;

                        btn.MouseEnter -= Button_MouseEnter_Red;
                        btn.MouseLeave -= Button_MouseLeave_Red;
                        btn.MouseEnter += Button_MouseEnter_Red;
                        btn.MouseLeave += Button_MouseLeave_Red;
                    }
                    else
                    {
                        btn.BackColor = ColorBgDark;
                        btn.ForeColor = ColorNeonGreen;
                        btn.FlatAppearance.BorderColor = ColorNeonGreen;
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.MouseOverBackColor = ColorSelectedRow;
                        btn.FlatAppearance.MouseDownBackColor = ColorNeonGreen;

                        btn.MouseEnter -= Button_MouseEnter_Green;
                        btn.MouseLeave -= Button_MouseLeave_Green;
                        btn.MouseEnter += Button_MouseEnter_Green;
                        btn.MouseLeave += Button_MouseLeave_Green;
                    }
                }

                if (ctrl.Controls.Count > 0 && !(ctrl is TabControl))
                {
                    ApplyDarkTheme(ctrl);
                }
            }
        }

        private void Button_MouseEnter_Red(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = ColorDeleteHover;
                btn.ForeColor = Color.White;
            }
        }

        private void Button_MouseLeave_Red(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = ColorDeleteBg;
                btn.ForeColor = ColorDeleteNeon;
            }
        }

        private void Button_MouseEnter_Green(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = ColorSelectedRow;
                btn.ForeColor = ColorNeonGreen;
            }
        }

        private void Button_MouseLeave_Green(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = ColorBgDark;
                btn.ForeColor = ColorNeonGreen;
            }
        }

        private void ConfigureGridVisuals(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.BackgroundColor = ColorBgDark;
            dgv.GridColor = Color.FromArgb(30, 60, 30);
            dgv.BorderStyle = BorderStyle.None;

            dgv.RowHeadersVisible = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            dgv.DefaultCellStyle.BackColor = ColorGridDark;
            dgv.DefaultCellStyle.ForeColor = ColorNeonGreen;
            dgv.DefaultCellStyle.SelectionBackColor = ColorSelectedRow;
            dgv.DefaultCellStyle.SelectionForeColor = ColorNeonGreen;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorPanelDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorNeonGreen;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorPanelDark;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorNeonGreen;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv.RowHeadersDefaultCellStyle.BackColor = ColorPanelDark;
            dgv.RowHeadersDefaultCellStyle.ForeColor = ColorNeonGreen;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = ColorPanelDark;
            dgv.RowHeadersDefaultCellStyle.SelectionForeColor = ColorNeonGreen;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv.DataError += (s, e) => { e.ThrowException = false; };

            dgv.RowPostPaint += (s, e) =>
            {
                var grid = s as DataGridView;
                if (grid == null) return;

                if (grid.Rows[e.RowIndex].Selected)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    int sizeGlow = 12;
                    int sizeDot = 6;

                    int xGlow = e.RowBounds.Left + (grid.RowHeadersWidth / 2) - (sizeGlow / 2);
                    int yGlow = e.RowBounds.Top + (e.RowBounds.Height / 2) - (sizeGlow / 2);

                    int xDot = e.RowBounds.Left + (grid.RowHeadersWidth / 2) - (sizeDot / 2);
                    int yDot = e.RowBounds.Top + (e.RowBounds.Height / 2) - (sizeDot / 2);

                    using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(70, 57, 255, 20)))
                    {
                        e.Graphics.FillRectangle(glowBrush, xGlow, yGlow, sizeGlow, sizeGlow);
                    }

                    using (SolidBrush dotBrush = new SolidBrush(ColorNeonGreen))
                    {
                        e.Graphics.FillRectangle(dotBrush, xDot, yDot, sizeDot, sizeDot);
                    }
                }
            };

            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.Value == null) return;

                if (dgv == dgvAccounts && dgv.Columns[e.ColumnIndex].Name == "Баланс")
                {
                    if (decimal.TryParse(e.Value.ToString(), out decimal rawBalance))
                    {
                        string curr = dgv.Rows[e.RowIndex].Cells["Валюта"].Value?.ToString() ?? "UAH";
                        e.Value = string.Format(new CultureInfo("ru-RU"), "{0:#,##0} {1}", Math.Round(rawBalance), curr);
                        e.FormattingApplied = true;
                    }
                }

                if (dgv == dgvBudgets)
                {
                    if (dgv.Columns[e.ColumnIndex].Name == "%% ліміту")
                    {
                        if (double.TryParse(e.Value.ToString(), out double pct))
                        {
                            e.Value = string.Format(new CultureInfo("ru-RU"), "{0:#,##0.##}%", pct);
                            e.FormattingApplied = true;
                        }
                    }

                    try
                    {
                        var limitCell = dgv.Rows[e.RowIndex].Cells["Ліміт"].Value;
                        var spentCell = dgv.Rows[e.RowIndex].Cells["Витрачено"].Value;

                        if (limitCell != null && spentCell != null &&
                            decimal.TryParse(limitCell.ToString(), out decimal limit) &&
                            decimal.TryParse(spentCell.ToString(), out decimal spent))
                        {
                            if (spent > limit && limit > 0)
                            {
                                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(70, 15, 15);
                                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(255, 150, 150);
                                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 20, 20);
                                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.White;
                            }
                            else
                            {
                                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = dgv.DefaultCellStyle.BackColor;
                                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = dgv.DefaultCellStyle.ForeColor;
                            }
                        }
                    }
                    catch { }
                }
            };

            dgv.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;

                if (dgv.Columns.Contains("id")) dgv.Columns["id"].Visible = false;

                string[] moneyCols = { "Сума", "Ліміт", "Витрачено", "Загальна sum" };
                foreach (var name in moneyCols)
                {
                    if (dgv.Columns.Contains(name))
                    {
                        dgv.Columns[name].DefaultCellStyle.Format = "#,##0";
                        dgv.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                if (dgv == dgvAccounts && dgv.Columns.Contains("Баланс") && dgv.Columns.Contains("Валюта"))
                {
                    dgv.Columns["Валюта"].Visible = false;
                    dgv.Columns["Баланс"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (dgv == dgvBudgets && dgv.Columns.Contains("%% ліміту"))
                {
                    dgv.Columns["%% ліміту"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (!dgv.Columns.Contains("No_pp"))
                {
                    DataGridViewTextBoxColumn rowNumberCol = new DataGridViewTextBoxColumn();
                    rowNumberCol.Name = "No_pp";
                    rowNumberCol.HeaderText = "№";
                    rowNumberCol.Width = 40;
                    dgv.Columns.Insert(0, rowNumberCol);
                }

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    dgv.Rows[i].Cells["No_pp"].Value = (i + 1).ToString();
                }

                dgv.ClearSelection();
            };
        }

        private void EnableSmartSelection(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                bool isAlreadySelected = dgv.Rows[e.RowIndex].Tag != null && (bool)dgv.Rows[e.RowIndex].Tag;

                if (isAlreadySelected)
                {
                    isResetting = true;
                    dgv.ClearSelection(); dgv.CurrentCell = null; dgv.Rows[e.RowIndex].Tag = false;
                    ResetSelection();
                    isResetting = false;
                }
                else
                {
                    isResetting = true; ClearAllGridsSelection(); isResetting = false;
                    foreach (DataGridViewRow row in dgv.Rows) row.Tag = false;
                    dgv.Rows[e.RowIndex].Tag = true; dgv.Rows[e.RowIndex].Selected = true;

                    isResetting = true;
                    dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
                    isResetting = false;
                    TriggerManualBinding(dgv);
                }
            };

            dgv.RowHeaderMouseClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                bool isAlreadySelected = dgv.Rows[e.RowIndex].Tag != null && (bool)dgv.Rows[e.RowIndex].Tag;

                if (isAlreadySelected)
                {
                    isResetting = true; dgv.ClearSelection(); dgv.CurrentCell = null; dgv.Rows[e.RowIndex].Tag = false;
                    ResetSelection();
                    isResetting = false;
                }
                else
                {
                    isResetting = true; ClearAllGridsSelection(); isResetting = false;
                    foreach (DataGridViewRow row in dgv.Rows) row.Tag = false;
                    dgv.Rows[e.RowIndex].Tag = true; dgv.Rows[e.RowIndex].Selected = true;
                    TriggerManualBinding(dgv);
                }
            };

            dgv.MouseDown += (s, e) =>
            {
                var hit = dgv.HitTest(e.X, e.Y);
                if (hit.Type == DataGridViewHitTestType.None || hit.Type == DataGridViewHitTestType.ColumnHeader)
                {
                    isResetting = true; ClearAllGridsSelection(); ResetSelection(); isResetting = false;
                }
            };
        }

        private void ClearAllGridsSelection()
        {
            DataGridView[] grids = { dgvTransactions, dgvUsers, dgvAccounts, dgvCategories, dgvBudgets };
            foreach (var dgv in grids)
            {
                if (dgv != null)
                {
                    dgv.ClearSelection(); dgv.CurrentCell = null;
                    foreach (DataGridViewRow row in dgv.Rows) row.Tag = false;
                }
            }
        }

        private void RegisterGlobalClickHandlers(Control parent)
        {
            if (parent == null) return;

            if (parent is Form || parent is TabControl || parent is TabPage ||
                parent is Panel || parent is GroupBox || parent is Label)
            {
                parent.MouseDown += (s, e) =>
                {
                    isResetting = true; ClearAllGridsSelection(); ResetSelection(); isResetting = false;
                };
            }

            foreach (Control child in parent.Controls)
            {
                if (child != txtTransactionDate && child != cmbUserRole && child != cmbAccCurrency &&
                    child != btnEditTransaction && child != btnEditUser && child != btnEditAccount &&
                    child != btnEditCategory && child != btnEditBudget)
                    RegisterGlobalClickHandlers(child);
            }
        }

        private void SetComboBoxValueByText(ComboBox cmb, string text)
        {
            if (cmb == null || string.IsNullOrEmpty(text)) { cmb.SelectedIndex = -1; return; }

            for (int i = 0; i < cmb.Items.Count; i++)
            {
                if (cmb.GetItemText(cmb.Items[i]).Trim().ToLower() == text.Trim().ToLower())
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
            cmb.SelectedIndex = -1;
        }

        private void TriggerManualBinding(DataGridView dgv)
        {
            if (dgv == null || dgv.CurrentRow == null || !dgv.CurrentRow.Selected) return;

            isResetting = true;
            try
            {
                if (dgv == dgvUsers)
                {
                    txtUserPib.Text = dgv.CurrentRow.Cells["ПІБ"].Value?.ToString();
                    txtUserEmail.Text = dgv.CurrentRow.Cells["Email"].Value?.ToString();
                    if (cmbUserRole != null)
                    {
                        string roleValue = dgv.CurrentRow.Cells["Роль"].Value?.ToString();
                        SetComboBoxValueByText(cmbUserRole, roleValue);
                    }
                }
                else if (dgv == dgvAccounts)
                {
                    txtAccTitle.Text = dgv.CurrentRow.Cells["Назва"].Value?.ToString();

                    if (cmbAccCurrency != null)
                    {
                        string currValue = dgv.CurrentRow.Cells["Валюта"].Value?.ToString().ToUpper().Trim();
                        SetComboBoxValueByText(cmbAccCurrency, currValue);
                    }

                    if (dgv.CurrentRow.Cells["Баланс"].Value != null)
                    {
                        if (decimal.TryParse(dgv.CurrentRow.Cells["Баланс"].Value.ToString(), out decimal bal))
                            txtAccBalance.Text = string.Format(new CultureInfo("ru-RU"), "{0:#,##0}", Math.Round(bal));
                    }
                }
                else if (dgv == dgvCategories)
                {
                    txtCatName.Text = dgv.CurrentRow.Cells["Назва"].Value?.ToString();
                    cmbCatType.Text = dgv.CurrentRow.Cells["Тип"].Value?.ToString();
                    txtCatDesc.Text = dgv.CurrentRow.Cells["Опис"].Value?.ToString();
                }
                else if (dgv == dgvTransactions)
                {
                    if (decimal.TryParse(dgv.CurrentRow.Cells["Сума"].Value?.ToString(), out decimal am))
                        txtAmount.Text = string.Format(new CultureInfo("ru-RU"), "{0:#,##0}", Math.Round(am));

                    SetComboBoxValueByText(cmbUser, dgv.CurrentRow.Cells["Користувач"].Value?.ToString());
                    SetComboBoxValueByText(cmbAccount, dgv.CurrentRow.Cells["Рахунок"].Value?.ToString());
                    SetComboBoxValueByText(cmbCategory, dgv.CurrentRow.Cells["Категорія"].Value?.ToString());

                    if (dgv.CurrentRow.Cells["Дата"].Value != null && DateTime.TryParse(dgv.CurrentRow.Cells["Дата"].Value.ToString(), out DateTime loadedDate))
                    {
                        dtpTransactionDate.Value = loadedDate;
                        txtTransactionDate.Text = FormatDateWithDay(loadedDate);
                    }
                }
                else if (dgv == dgvBudgets)
                {
                    SetComboBoxValueByText(cmbBudgetCategory, dgv.CurrentRow.Cells["Категорія"].Value?.ToString());
                    if (decimal.TryParse(dgv.CurrentRow.Cells["Ліміт"].Value?.ToString(), out decimal lim))
                        txtLimitAmount.Text = string.Format(new CultureInfo("ru-RU"), "{0:#,##0}", Math.Round(lim));
                    cmbBudgetPeriod.Text = dgv.CurrentRow.Cells["Період"].Value?.ToString();
                }
            }
            catch { }
            isResetting = false;
        }

        private void BindSelectionToInputs()
        {
            if (dgvUsers != null) dgvUsers.SelectionChanged += (s, e) => { if (!isResetting) TriggerManualBinding(dgvUsers); };
            if (dgvAccounts != null) dgvAccounts.SelectionChanged += (s, e) => { if (!isResetting) TriggerManualBinding(dgvAccounts); };
            if (dgvCategories != null) dgvCategories.SelectionChanged += (s, e) => { if (!isResetting) TriggerManualBinding(dgvCategories); };
            if (dgvTransactions != null) dgvTransactions.SelectionChanged += (s, e) => { if (!isResetting) TriggerManualBinding(dgvTransactions); };
            if (dgvBudgets != null) dgvBudgets.SelectionChanged += (s, e) => { if (!isResetting) TriggerManualBinding(dgvBudgets); };
        }

        private void LoadAllData()
        {
            try
            {
                if (dgvTransactions != null)
                    dgvTransactions.DataSource = DatabaseHelper.ExecuteQuery(@"
                        SELECT t.id, u.pib AS ""Користувач"", a.title AS ""Рахунок"", c.name AS ""Категорія"",
                               c.type AS ""Тип"", t.amount AS ""Сума"", t.date AS ""Дата""
                        FROM transaction_ t LEFT JOIN user_ u ON t.id_user = u.id
                        JOIN account a ON t.id_account = a.id JOIN category c ON t.id_category = c.id
                        ORDER BY t.date DESC;");

                if (dgvUsers != null)
                    dgvUsers.DataSource = DatabaseHelper.ExecuteQuery(
                        @"SELECT id, pib AS ""ПІБ"", role AS ""Роль"", email AS ""Email"" FROM user_;");

                if (dgvAccounts != null)
                    dgvAccounts.DataSource = DatabaseHelper.ExecuteQuery(
                        @"SELECT id, title AS ""Назва"", currency AS ""Валюта"", balance AS ""Баланс"" FROM account;");

                if (dgvCategories != null)
                    dgvCategories.DataSource = DatabaseHelper.ExecuteQuery(
                        @"SELECT id, name AS ""Назва"", type AS ""Тип"", description AS ""Опис"" FROM category;");

                if (dgvBudgets != null)
                    dgvBudgets.DataSource = DatabaseHelper.ExecuteQuery(@"
                        SELECT b.id, c.name AS ""Категорія"", b.limit_amount AS ""Ліміт"", b.period AS ""Період"",
                               COALESCE((SELECT SUM(t.amount) FROM transaction_ t WHERE t.id_category = b.id_category), 0) AS ""Витрачено"",
                               CASE WHEN b.limit_amount > 0 THEN ROUND(COALESCE((SELECT SUM(t.amount) FROM transaction_ t WHERE t.id_category = b.id_category), 0) / b.limit_amount * 100, 1) ELSE 0 END AS ""%% ліміту""
                        FROM budget b JOIN category c ON b.id_category = c.id ORDER BY c.name;");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження даних: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboboxes()
        {
            try
            {
                cmbUser.DataSource = null;
                DataTable usersDt = DatabaseHelper.ExecuteQuery("SELECT id, pib FROM user_;");
                cmbUser.DisplayMember = "pib";
                cmbUser.ValueMember = "id";
                cmbUser.DataSource = usersDt;
                cmbUser.SelectedIndex = -1;

                cmbAccount.DataSource = null;
                DataTable accountsDt = DatabaseHelper.ExecuteQuery("SELECT id, title FROM account;");
                cmbAccount.DisplayMember = "title";
                cmbAccount.ValueMember = "id";
                cmbAccount.DataSource = accountsDt;
                cmbAccount.SelectedIndex = -1;

                cmbCategory.DataSource = null;
                DataTable catDt = DatabaseHelper.ExecuteQuery("SELECT id, name FROM category;");
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "id";
                cmbCategory.DataSource = catDt;
                cmbCategory.SelectedIndex = -1;

                cmbBudgetCategory.DataSource = null;
                cmbBudgetCategory.DisplayMember = "name";
                cmbBudgetCategory.ValueMember = "id";
                cmbBudgetCategory.DataSource = catDt.Copy();
                cmbBudgetCategory.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show($"Помилка заповнення списков: {ex.Message}"); }
        }

        private void ResetSelection()
        {
            isResetting = true;
            try
            {
                cmbUser.SelectedIndex = -1; cmbAccount.SelectedIndex = -1; cmbCategory.SelectedIndex = -1;
                txtAmount.Clear();

                DateTime now = DateTime.Now;
                dtpTransactionDate.Value = now;
                if (txtTransactionDate != null) txtTransactionDate.Text = FormatDateWithDay(now);

                txtUserPib.Clear();
                if (cmbUserRole != null) cmbUserRole.SelectedIndex = -1;
                txtUserEmail.Clear();

                txtAccTitle.Clear();
                if (cmbAccCurrency != null) cmbAccCurrency.SelectedItem = "UAH";
                txtAccBalance.Text = "0";

                txtCatName.Clear(); cmbCatType.Text = "Розхід"; txtCatDesc.Clear();
                cmbBudgetCategory.SelectedIndex = -1; txtLimitAmount.Clear();

                if (cmbBudgetPeriod.Items.Count > 0) cmbBudgetPeriod.SelectedIndex = 0;

                this.ActiveControl = null;
            }
            catch { }
            isResetting = false;
        }

        private bool IsIncomeCategory(int categoryId)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT type FROM category WHERE id = @id", new NpgsqlParameter[] { new NpgsqlParameter("@id", categoryId) });
            if (dt.Rows.Count == 0) return false;
            string t = dt.Rows[0]["type"].ToString().ToLower().Trim();
            return t == "дохід" || t == "доход" || t == "income";
        }

        private void btnSaveTransaction_Click(object sender, EventArgs e)
        {
            decimal amount = ParseMoney(txtAmount.Text);
            if (amount <= 0 || cmbUser.SelectedValue == null || cmbAccount.SelectedValue == null || cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Заповніть усі поля для створення нової транзакції!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(cmbUser.SelectedValue);
            int accountId = Convert.ToInt32(cmbAccount.SelectedValue);
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            DateTime txDate = DateTime.Now;

            try
            {
                bool isIncome = IsIncomeCategory(categoryId);
                decimal balanceChange = isIncome ? amount : -amount;

                DataTable accDt = DatabaseHelper.ExecuteQuery("SELECT balance FROM account WHERE id = @id", new NpgsqlParameter[] { new NpgsqlParameter("@id", accountId) });
                decimal currentBalance = accDt.Rows.Count > 0 ? Convert.ToDecimal(accDt.Rows[0]["balance"]) : 0;

                if (!isIncome && (currentBalance + balanceChange) < 0)
                {
                    MessageBox.Show($"Недостатньо коштів на рахунку!\nПоточний баланс: {currentBalance:N0}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery("INSERT INTO transaction_ (id_user, id_account, id_category, amount, date) VALUES (@u,@a,@c,@am,@d);", new NpgsqlParameter[] { new NpgsqlParameter("@u", userId), new NpgsqlParameter("@a", accountId), new NpgsqlParameter("@c", categoryId), new NpgsqlParameter("@am", amount), new NpgsqlParameter("@d", txDate) });
                DatabaseHelper.ExecuteNonQuery("UPDATE account SET balance = balance + @change WHERE id = @id_account;", new NpgsqlParameter[] { new NpgsqlParameter("@change", balanceChange), new NpgsqlParameter("@id_account", accountId) });

                MessageBox.Show("Транзакцію додано успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка створення: {ex.Message}"); }
        }

        private void btnEditTransaction_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.CurrentRow == null || !dgvTransactions.CurrentRow.Selected)
            {
                MessageBox.Show("Оберіть транзакцію у списку для її редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount = ParseMoney(txtAmount.Text);
            if (amount <= 0 || cmbUser.SelectedValue == null || cmbAccount.SelectedValue == null || cmbCategory.SelectedValue == null) return;

            int transId = Convert.ToInt32(dgvTransactions.CurrentRow.Cells["id"].Value);
            int userId = Convert.ToInt32(cmbUser.SelectedValue);
            int accountId = Convert.ToInt32(cmbAccount.SelectedValue);
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            DateTime txDate = dtpTransactionDate.Value;

            try
            {
                DataTable oldDt = DatabaseHelper.ExecuteQuery("SELECT amount, id_account, id_category FROM transaction_ WHERE id = @id", new NpgsqlParameter[] { new NpgsqlParameter("@id", transId) });
                if (oldDt.Rows.Count > 0)
                {
                    decimal oldAmount = Convert.ToDecimal(oldDt.Rows[0]["amount"]);
                    int oldAccId = Convert.ToInt32(oldDt.Rows[0]["id_account"]);
                    int oldCatId = Convert.ToInt32(oldDt.Rows[0]["id_category"]);
                    bool oldIsIncome = IsIncomeCategory(oldCatId);
                    decimal oldChange = oldIsIncome ? oldAmount : -oldAmount;
                    DatabaseHelper.ExecuteNonQuery("UPDATE account SET balance = balance - @change WHERE id = @id_account;", new NpgsqlParameter[] { new NpgsqlParameter("@change", oldChange), new NpgsqlParameter("@id_account", oldAccId) });
                }

                bool isIncome = IsIncomeCategory(categoryId);
                decimal balanceChange = isIncome ? amount : -amount;

                DatabaseHelper.ExecuteNonQuery("UPDATE transaction_ SET id_user=@u, id_account=@a, id_category=@c, amount=@am, date=@d WHERE id=@id;", new NpgsqlParameter[] { new NpgsqlParameter("@u", userId), new NpgsqlParameter("@a", accountId), new NpgsqlParameter("@c", categoryId), new NpgsqlParameter("@am", amount), new NpgsqlParameter("@d", txDate), new NpgsqlParameter("@id", transId) });
                DatabaseHelper.ExecuteNonQuery("UPDATE account SET balance = balance + @change WHERE id = @id_account;", new NpgsqlParameter[] { new NpgsqlParameter("@change", balanceChange), new NpgsqlParameter("@id_account", accountId) });

                MessageBox.Show("Зміни транзакції успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка редагування: {ex.Message}"); }
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.CurrentRow == null || !dgvTransactions.CurrentRow.Selected) return;
            int id = Convert.ToInt32(dgvTransactions.CurrentRow.Cells["id"].Value);

            if (ShowUkConfirm("Видалити вибрану транзакцію?", "Підтвердження") != DialogResult.Yes) return;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT amount, id_account, id_category FROM transaction_ WHERE id = @id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                if (dt.Rows.Count > 0)
                {
                    decimal amount = Convert.ToDecimal(dt.Rows[0]["amount"]);
                    int accId = Convert.ToInt32(dt.Rows[0]["id_account"]);
                    int catId = Convert.ToInt32(dt.Rows[0]["id_category"]);
                    bool isIncome = IsIncomeCategory(catId);
                    decimal change = isIncome ? amount : -amount;
                    DatabaseHelper.ExecuteNonQuery("UPDATE account SET balance = balance - @change WHERE id = @id_account;", new NpgsqlParameter[] { new NpgsqlParameter("@change", change), new NpgsqlParameter("@id_account", accId) });
                }
                DatabaseHelper.ExecuteNonQuery("DELETE FROM transaction_ WHERE id = @id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка видалення: {ex.Message}"); }
        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserPib.Text)) return;
            string selectedRole = cmbUserRole?.SelectedItem?.ToString() ?? cmbUserRole?.Text ?? "";
            object emailVal = string.IsNullOrEmpty(txtUserEmail.Text) ? (object)DBNull.Value : txtUserEmail.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO user_ (pib, role, email) VALUES (@pib,@role,@email);", new NpgsqlParameter[] { new NpgsqlParameter("@pib", txtUserPib.Text), new NpgsqlParameter("@role", selectedRole), new NpgsqlParameter("@email", emailVal) });
                MessageBox.Show("Користувача додано успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка додавання: {ex.Message}"); }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || !dgvUsers.CurrentRow.Selected)
            {
                MessageBox.Show("Оберіть користувача у списку для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);
            string selectedRole = cmbUserRole?.SelectedItem?.ToString() ?? cmbUserRole?.Text ?? "";
            object emailVal = string.IsNullOrEmpty(txtUserEmail.Text) ? (object)DBNull.Value : txtUserEmail.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE user_ SET pib=@pib, role=@role, email=@email WHERE id=@id;", new NpgsqlParameter[] { new NpgsqlParameter("@pib", txtUserPib.Text), new NpgsqlParameter("@role", selectedRole), new NpgsqlParameter("@email", emailVal), new NpgsqlParameter("@id", id) });
                MessageBox.Show("Зміни користувача успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка редагування: {ex.Message}"); }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || !dgvUsers.CurrentRow.Selected) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);

            if (ShowUkConfirm("Видалити користувача?", "Підтвердження") != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM user_ WHERE id=@id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка видалення: {ex.Message}"); }
        }

        private void btnSaveAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccTitle.Text)) return;
            string currency = cmbAccCurrency?.SelectedItem?.ToString() ?? "UAH";
            decimal balance = ParseMoney(txtAccBalance.Text);

            try
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO account (title, currency, balance) VALUES (@title, @currency, @balance);", new NpgsqlParameter[] { new NpgsqlParameter("@title", txtAccTitle.Text), new NpgsqlParameter("@currency", currency), new NpgsqlParameter("@balance", balance) });
                MessageBox.Show("Рахунок додано успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка збереження рахунку: {ex.Message}"); }
        }

        private void btnEditAccount_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.CurrentRow == null || !dgvAccounts.CurrentRow.Selected)
            {
                MessageBox.Show("Оберіть рахунок у списку для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvAccounts.CurrentRow.Cells["id"].Value);
            string currency = cmbAccCurrency?.SelectedItem?.ToString() ?? "UAH";
            decimal balance = ParseMoney(txtAccBalance.Text);

            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE account SET title=@title, currency=@currency, balance=@balance WHERE id=@id;", new NpgsqlParameter[] { new NpgsqlParameter("@title", txtAccTitle.Text), new NpgsqlParameter("@currency", currency), new NpgsqlParameter("@balance", balance), new NpgsqlParameter("@id", id) });
                MessageBox.Show("Зміни рахунку збережено успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка редагування рахунку: {ex.Message}"); }
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.CurrentRow == null || !dgvAccounts.CurrentRow.Selected) return;
            int id = Convert.ToInt32(dgvAccounts.CurrentRow.Cells["id"].Value);

            if (ShowUkConfirm("Видалити рахунок?", "Підтвердження") != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM account WHERE id=@id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка видалення рахунку: {ex.Message}"); }
        }

        private void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCatName.Text)) return;
            string type = cmbCatType.Text;
            string desc = txtCatDesc.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO category (name, type, description) VALUES (@name, @type, @desc);", new NpgsqlParameter[] { new NpgsqlParameter("@name", txtCatName.Text), new NpgsqlParameter("@type", type), new NpgsqlParameter("@desc", desc) });
                MessageBox.Show("Категорію додано успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка збереження категорії: {ex.Message}"); }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null || !dgvCategories.CurrentRow.Selected)
            {
                MessageBox.Show("Оберіть категорію у списку для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["id"].Value);
            string type = cmbCatType.Text;
            string desc = txtCatDesc.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE category SET name=@name, type=@type, description=@desc WHERE id=@id;", new NpgsqlParameter[] { new NpgsqlParameter("@name", txtCatName.Text), new NpgsqlParameter("@type", type), new NpgsqlParameter("@desc", desc), new NpgsqlParameter("@id", id) });
                MessageBox.Show("Зміни категорії збережено успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка редагування категорії: {ex.Message}"); }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null || !dgvCategories.CurrentRow.Selected) return;
            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["id"].Value);

            if (ShowUkConfirm("Видалити категорію?", "Підтвердження") != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM category WHERE id=@id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                LoadAllData(); LoadComboboxes(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка видалення категорії: {ex.Message}"); }
        }

        private void btnSaveBudget_Click(object sender, EventArgs e)
        {
            if (cmbBudgetCategory.SelectedValue == null) return;
            int catId = Convert.ToInt32(cmbBudgetCategory.SelectedValue);
            decimal limit = ParseMoney(txtLimitAmount.Text);
            string period = cmbBudgetPeriod.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO budget (id_category, limit_amount, period) VALUES (@cat, @limit, @period);", new NpgsqlParameter[] { new NpgsqlParameter("@cat", catId), new NpgsqlParameter("@limit", limit), new NpgsqlParameter("@period", period) });
                MessageBox.Show("Бюджетний ліміт створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка збереження budget: {ex.Message}"); }
        }

        private void btnEditBudget_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.CurrentRow == null || !dgvBudgets.CurrentRow.Selected)
            {
                MessageBox.Show("Оберіть бюджетне обмеження у списку для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvBudgets.CurrentRow.Cells["id"].Value);
            int catId = Convert.ToInt32(cmbBudgetCategory.SelectedValue);
            decimal limit = ParseMoney(txtLimitAmount.Text);
            string period = cmbBudgetPeriod.Text;

            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE budget SET id_category=@cat, limit_amount=@limit, period=@period WHERE id=@id;", new NpgsqlParameter[] { new NpgsqlParameter("@cat", catId), new NpgsqlParameter("@limit", limit), new NpgsqlParameter("@period", period), new NpgsqlParameter("@id", id) });
                MessageBox.Show("Зміни ліміту бюджету успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка редагування бюджету: {ex.Message}"); }
        }

        private void btnDeleteBudget_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.CurrentRow == null || !dgvBudgets.CurrentRow.Selected) return;
            int id = Convert.ToInt32(dgvBudgets.CurrentRow.Cells["id"].Value);

            if (ShowUkConfirm("Видалити ліміт бюджету?", "Підтвердження") != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM budget WHERE id=@id", new NpgsqlParameter[] { new NpgsqlParameter("@id", id) });
                LoadAllData(); ResetSelection();
            }
            catch (Exception ex) { MessageBox.Show($"Помилка видалення бюджету: {ex.Message}"); }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Звітність вимкнено.", "Інфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}