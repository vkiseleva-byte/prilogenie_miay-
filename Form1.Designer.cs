using System.Drawing;
using System.Windows.Forms;

namespace RestaurantMyau
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelLogin, panelMain, panelMenu, panelTables, panelSouvenirs, panelPayment;
        private System.Windows.Forms.TextBox txtLogin, txtPassword;
        private System.Windows.Forms.Button btnLogin, btnLogout;
        private System.Windows.Forms.Button btnMenu, btnTables, btnSouvenirs, btnPayment;
        private System.Windows.Forms.Button btnBackMenu, btnBackTables, btnBackSouvenirs, btnBackPayment;
        private System.Windows.Forms.DataGridView dgvMenu, dgvTables, dgvSouvenirs, dgvPayment;
        private System.Windows.Forms.ComboBox cmbCategory, cmbMenuCategory, cmbPaymentMethod;
        private System.Windows.Forms.TextBox txtMenuName, txtMenuPrice;
        private System.Windows.Forms.TextBox txtTableNumber, txtTableSeats;
        private System.Windows.Forms.TextBox txtSouvenirName, txtSouvenirPrice;
        private System.Windows.Forms.Button btnAddMenu, btnEditMenu, btnDeleteMenu;
        private System.Windows.Forms.Button btnAddTable, btnEditTable, btnDeleteTable, btnBookTable;
        private System.Windows.Forms.Button btnAddSouvenir, btnEditSouvenir, btnDeleteSouvenir;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.DateTimePicker dtpTable;
        private System.Windows.Forms.Label lblTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            Color headerColor = Color.FromArgb(149, 88, 88);
            Color bgColor = Color.FromArgb(245, 235, 230);
            Color btnColor = Color.FromArgb(149, 88, 88);
            Color gridColor = Color.FromArgb(220, 190, 185);
            Color white = Color.White;
            Font headerFont = new Font("Segoe UI", 20, FontStyle.Bold);
            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI", 11);
            Font btnFont = new Font("Segoe UI", 10);

            // ==============================
            // PANEL LOGIN
            // ==============================
            panelLogin = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor };

            var loginHeader = new Panel { Size = new Size(900, 90), Location = new Point(0, 0), BackColor = headerColor };
            loginHeader.Controls.Add(new Label { Text = "Ресторан \"Мяу\"", Font = headerFont, ForeColor = white, AutoSize = true, Location = new Point(270, 10) });
            loginHeader.Controls.Add(new Label { Text = "Вход", Font = normalFont, ForeColor = white, AutoSize = true, Location = new Point(410, 62) });

            var lblL = new Label { Text = "Логин", Font = normalFont, AutoSize = true, Location = new Point(240, 165) };
            txtLogin = new TextBox { Location = new Point(330, 162), Size = new Size(240, 28), Font = normalFont };
            var lblP = new Label { Text = "Пароль", Font = normalFont, AutoSize = true, Location = new Point(233, 205) };
            txtPassword = new TextBox { Location = new Point(330, 202), Size = new Size(240, 28), Font = normalFont, PasswordChar = '*' };

            btnLogin = MakeBtn("Войти", new Point(365, 250), new Size(130, 38), btnColor, white, btnFont);
            btnLogin.Click += btnLogin_Click;

            panelLogin.Controls.AddRange(new Control[] { loginHeader, lblL, txtLogin, lblP, txtPassword, btnLogin });

            // ==============================
            // PANEL MAIN
            // ==============================
            panelMain = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor, Visible = false };

            var mainHeader = new Panel { Size = new Size(900, 90), Location = new Point(0, 0), BackColor = headerColor };
            mainHeader.Controls.Add(new Label { Text = "Ресторан \"Мяу\"", Font = headerFont, ForeColor = white, AutoSize = true, Location = new Point(270, 10) });
            mainHeader.Controls.Add(new Label { Text = "Добро пожаловать!", Font = normalFont, ForeColor = white, AutoSize = true, Location = new Point(330, 62) });

            btnMenu = MakeBtn("Меню", new Point(160, 160), new Size(180, 60), btnColor, white, normalFont);
            btnMenu.Click += btnMenu_Click;
            btnTables = MakeBtn("Столики", new Point(370, 160), new Size(180, 60), btnColor, white, normalFont);
            btnTables.Click += btnTables_Click;
            btnSouvenirs = MakeBtn("Сувениры", new Point(160, 250), new Size(180, 60), btnColor, white, normalFont);
            btnSouvenirs.Click += btnSouvenirs_Click;
            btnPayment = MakeBtn("Оплата", new Point(370, 250), new Size(180, 60), btnColor, white, normalFont);
            btnPayment.Click += btnPayment_Click;
            btnLogout = MakeBtn("Выход", new Point(160, 360), new Size(120, 40), btnColor, white, btnFont);
            btnLogout.Click += btnLogout_Click;

            panelMain.Controls.AddRange(new Control[] { mainHeader, btnMenu, btnTables, btnSouvenirs, btnPayment, btnLogout });

            // ==============================
            // PANEL MENU
            // ==============================
            panelMenu = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor, Visible = false };

            var menuHeader = new Panel { Size = new Size(900, 60), Location = new Point(0, 0), BackColor = headerColor };
            btnBackMenu = MakeBtn("◀", new Point(5, 10), new Size(40, 40), white, headerColor, btnFont);
            btnBackMenu.Click += btnBackMenu_Click;
            menuHeader.Controls.Add(btnBackMenu);
            menuHeader.Controls.Add(new Label { Text = "Меню блюд", Font = titleFont, ForeColor = white, AutoSize = true, Location = new Point(350, 15) });

            var lblCat = new Label { Text = "Категории:", Font = normalFont, AutoSize = true, Location = new Point(10, 75) };
            cmbCategory = new ComboBox { Location = new Point(10, 100), Size = new Size(150, 28), Font = normalFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new object[] { "Все", "Горячее", "Салаты", "Напитки" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            dgvMenu = MakeGrid(new Point(170, 65), new Size(720, 350), gridColor);
            dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;

            // Поля для добавления/редактирования
            var lblMName = new Label { Text = "Название:", Font = btnFont, AutoSize = true, Location = new Point(170, 430) };
            txtMenuName = new TextBox { Location = new Point(255, 427), Size = new Size(160, 26), Font = btnFont };
            var lblMCat = new Label { Text = "Категория:", Font = btnFont, AutoSize = true, Location = new Point(425, 430) };
            cmbMenuCategory = new ComboBox { Location = new Point(510, 427), Size = new Size(110, 26), Font = btnFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMenuCategory.Items.AddRange(new object[] { "Горячее", "Салаты", "Напитки" });
            cmbMenuCategory.SelectedIndex = 0;
            var lblMPrice = new Label { Text = "Цена:", Font = btnFont, AutoSize = true, Location = new Point(630, 430) };
            txtMenuPrice = new TextBox { Location = new Point(675, 427), Size = new Size(80, 26), Font = btnFont };

            btnAddMenu = MakeBtn("Добавить", new Point(170, 470), new Size(110, 34), btnColor, white, btnFont);
            btnAddMenu.Click += btnAddMenu_Click;
            btnEditMenu = MakeBtn("Редактировать", new Point(290, 470), new Size(130, 34), btnColor, white, btnFont);
            btnEditMenu.Click += btnEditMenu_Click;
            btnDeleteMenu = MakeBtn("Удалить", new Point(430, 470), new Size(100, 34), Color.FromArgb(180, 60, 60), white, btnFont);
            btnDeleteMenu.Click += btnDeleteMenu_Click;

            panelMenu.Controls.AddRange(new Control[] { menuHeader, lblCat, cmbCategory, dgvMenu, lblMName, txtMenuName, lblMCat, cmbMenuCategory, lblMPrice, txtMenuPrice, btnAddMenu, btnEditMenu, btnDeleteMenu });

            // ==============================
            // PANEL TABLES
            // ==============================
            panelTables = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor, Visible = false };

            var tablesHeader = new Panel { Size = new Size(900, 60), Location = new Point(0, 0), BackColor = headerColor };
            btnBackTables = MakeBtn("◀", new Point(5, 10), new Size(40, 40), white, headerColor, btnFont);
            btnBackTables.Click += btnBackTables_Click;
            tablesHeader.Controls.Add(btnBackTables);
            tablesHeader.Controls.Add(new Label { Text = "Столики", Font = titleFont, ForeColor = white, AutoSize = true, Location = new Point(380, 15) });

            var lblDate = new Label { Text = "Дата и время:", Font = btnFont, AutoSize = true, Location = new Point(10, 75) };
            dtpTable = new DateTimePicker { Location = new Point(120, 72), Size = new Size(220, 26), Font = normalFont, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };

            dgvTables = MakeGrid(new Point(10, 110), new Size(870, 330), gridColor);
            dgvTables.SelectionChanged += dgvTables_SelectionChanged;

            var lblTNum = new Label { Text = "Стол №:", Font = btnFont, AutoSize = true, Location = new Point(10, 460) };
            txtTableNumber = new TextBox { Location = new Point(80, 457), Size = new Size(80, 26), Font = btnFont };
            var lblTSeats = new Label { Text = "Мест:", Font = btnFont, AutoSize = true, Location = new Point(175, 460) };
            txtTableSeats = new TextBox { Location = new Point(220, 457), Size = new Size(80, 26), Font = btnFont };

            btnAddTable = MakeBtn("Добавить", new Point(10, 500), new Size(110, 34), btnColor, white, btnFont);
            btnAddTable.Click += btnAddTable_Click;
            btnEditTable = MakeBtn("Редактировать", new Point(130, 500), new Size(130, 34), btnColor, white, btnFont);
            btnEditTable.Click += btnEditTable_Click;
            btnDeleteTable = MakeBtn("Удалить", new Point(270, 500), new Size(100, 34), Color.FromArgb(180, 60, 60), white, btnFont);
            btnDeleteTable.Click += btnDeleteTable_Click;
            btnBookTable = MakeBtn("Забронировать", new Point(380, 500), new Size(140, 34), Color.FromArgb(80, 130, 80), white, btnFont);
            btnBookTable.Click += btnBookTable_Click;

            panelTables.Controls.AddRange(new Control[] { tablesHeader, lblDate, dtpTable, dgvTables, lblTNum, txtTableNumber, lblTSeats, txtTableSeats, btnAddTable, btnEditTable, btnDeleteTable, btnBookTable });

            // ==============================
            // PANEL SOUVENIRS
            // ==============================
            panelSouvenirs = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor, Visible = false };

            var souvHeader = new Panel { Size = new Size(900, 60), Location = new Point(0, 0), BackColor = headerColor };
            btnBackSouvenirs = MakeBtn("◀", new Point(5, 10), new Size(40, 40), white, headerColor, btnFont);
            btnBackSouvenirs.Click += btnBackSouvenirs_Click;
            souvHeader.Controls.Add(btnBackSouvenirs);
            souvHeader.Controls.Add(new Label { Text = "Сувениры", Font = titleFont, ForeColor = white, AutoSize = true, Location = new Point(370, 15) });

            dgvSouvenirs = MakeGrid(new Point(10, 70), new Size(870, 360), gridColor);
            dgvSouvenirs.SelectionChanged += dgvSouvenirs_SelectionChanged;

            var lblSName = new Label { Text = "Название:", Font = btnFont, AutoSize = true, Location = new Point(10, 450) };
            txtSouvenirName = new TextBox { Location = new Point(95, 447), Size = new Size(200, 26), Font = btnFont };
            var lblSPrice = new Label { Text = "Цена:", Font = btnFont, AutoSize = true, Location = new Point(310, 450) };
            txtSouvenirPrice = new TextBox { Location = new Point(355, 447), Size = new Size(100, 26), Font = btnFont };

            btnAddSouvenir = MakeBtn("Добавить", new Point(10, 490), new Size(110, 34), btnColor, white, btnFont);
            btnAddSouvenir.Click += btnAddSouvenir_Click;
            btnEditSouvenir = MakeBtn("Редактировать", new Point(130, 490), new Size(130, 34), btnColor, white, btnFont);
            btnEditSouvenir.Click += btnEditSouvenir_Click;
            btnDeleteSouvenir = MakeBtn("Удалить", new Point(270, 490), new Size(100, 34), Color.FromArgb(180, 60, 60), white, btnFont);
            btnDeleteSouvenir.Click += btnDeleteSouvenir_Click;

            panelSouvenirs.Controls.AddRange(new Control[] { souvHeader, dgvSouvenirs, lblSName, txtSouvenirName, lblSPrice, txtSouvenirPrice, btnAddSouvenir, btnEditSouvenir, btnDeleteSouvenir });

            // ==============================
            // PANEL PAYMENT
            // ==============================
            panelPayment = new System.Windows.Forms.Panel { Size = new Size(900, 600), Location = new Point(0, 0), BackColor = bgColor, Visible = false };

            var payHeader = new Panel { Size = new Size(900, 60), Location = new Point(0, 0), BackColor = headerColor };
            btnBackPayment = MakeBtn("◀", new Point(5, 10), new Size(40, 40), white, headerColor, btnFont);
            btnBackPayment.Click += btnBackPayment_Click;
            payHeader.Controls.Add(btnBackPayment);
            payHeader.Controls.Add(new Label { Text = "Оплата", Font = titleFont, ForeColor = white, AutoSize = true, Location = new Point(390, 15) });

            var lblPayInfo = new Label { Text = "Выберите блюда для оплаты (Ctrl+Click для нескольких):", Font = btnFont, AutoSize = true, Location = new Point(10, 75) };

            dgvPayment = MakeGrid(new Point(10, 100), new Size(870, 320), gridColor);
            dgvPayment.MultiSelect = true;
            dgvPayment.SelectionChanged += dgvPayment_SelectionChanged;

            lblTotal = new Label { Text = "Итого: 0 ₽", Font = new Font("Segoe UI", 13, FontStyle.Bold), AutoSize = true, Location = new Point(10, 435) };

            var lblPayMethod = new Label { Text = "Способ оплаты:", Font = normalFont, AutoSize = true, Location = new Point(10, 475) };
            cmbPaymentMethod = new ComboBox { Location = new Point(160, 472), Size = new Size(180, 28), Font = normalFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPaymentMethod.Items.AddRange(new object[] { "Наличные", "Карта", "СБП" });
            cmbPaymentMethod.SelectedIndex = 0;

            btnPay = MakeBtn("Оплатить", new Point(10, 520), new Size(150, 42), Color.FromArgb(80, 130, 80), white, normalFont);
            btnPay.Click += btnPay_Click;

            panelPayment.Controls.AddRange(new Control[] { payHeader, lblPayInfo, dgvPayment, lblTotal, lblPayMethod, cmbPaymentMethod, btnPay });

            // ==============================
            // FORM
            // ==============================
            this.Controls.AddRange(new Control[] { panelLogin, panelMain, panelMenu, panelTables, panelSouvenirs, panelPayment });
            this.Text = "Ресторан \"Мяу\"";
            this.Size = new Size(916, 638);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgColor;

            this.ResumeLayout(false);
        }

        private Button MakeBtn(string text, Point loc, Size size, Color back, Color fore, Font font)
        {
            var btn = new Button { Text = text, Location = loc, Size = size, BackColor = back, ForeColor = fore, Font = font, FlatStyle = FlatStyle.Flat };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private DataGridView MakeGrid(Point loc, Size size, Color backColor)
        {
            var dgv = new DataGridView
            {
                Location = loc,
                Size = size,
                BackgroundColor = backColor,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 10)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(149, 88, 88);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 120, 120);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            return dgv;
        }
    }
}