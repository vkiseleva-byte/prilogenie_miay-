using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

namespace RestaurantMyau
{
    public partial class Form1 : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RestaurantMyau;Integrated Security=True;Connect Timeout=30;Encrypt=False;";

        public Form1()
        {
            InitializeComponent();
        }

        private void ShowPanel(Panel panel)
        {
            foreach (Panel p in new[] { panelLogin, panelMain, panelMenu, panelTables, panelSouvenirs, panelPayment })
                p.Visible = false;
            panel.Visible = true;
        }

        // ===== ВХОД =====
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) { MessageBox.Show("Введите логин и пароль."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Login=@l AND Password=@p", conn);
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", password);
                    if ((int)cmd.ExecuteScalar() > 0) ShowPanel(panelMain);
                    else MessageBox.Show("Неверный логин или пароль.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка подключения к БД: " + ex.Message); }
        }

        private void btnLogout_Click(object sender, EventArgs e) { txtLogin.Clear(); txtPassword.Clear(); ShowPanel(panelLogin); }

        // ===== ГЛАВНОЕ МЕНЮ =====
        private void btnMenu_Click(object sender, EventArgs e) { ShowPanel(panelMenu); LoadMenu(); }
        private void btnTables_Click(object sender, EventArgs e) { ShowPanel(panelTables); LoadTables(); }
        private void btnSouvenirs_Click(object sender, EventArgs e) { ShowPanel(panelSouvenirs); LoadSouvenirs(); }
        private void btnPayment_Click(object sender, EventArgs e) { ShowPanel(panelPayment); LoadPayment(); }
        private void btnBackMenu_Click(object sender, EventArgs e) { ShowPanel(panelMain); }
        private void btnBackTables_Click(object sender, EventArgs e) { ShowPanel(panelMain); }
        private void btnBackSouvenirs_Click(object sender, EventArgs e) { ShowPanel(panelMain); }
        private void btnBackPayment_Click(object sender, EventArgs e) { ShowPanel(panelMain); }

        // ===== МЕНЮ БЛЮД =====
        private void LoadMenu()
        {
            string cat = cmbCategory.SelectedItem?.ToString() ?? "Все";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string q = cat == "Все"
                        ? "SELECT Id, Name, Category, Price FROM MenuItems ORDER BY Category"
                        : "SELECT Id, Name, Category, Price FROM MenuItems WHERE Category=@cat ORDER BY Category";
                    SqlCommand cmd = new SqlCommand(q, conn);
                    if (cat != "Все") cmd.Parameters.AddWithValue("@cat", cat);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMenu.DataSource = dt;
                    dgvMenu.Columns["Id"].Visible = false;
                    dgvMenu.Columns["Name"].HeaderText = "Название";
                    dgvMenu.Columns["Category"].HeaderText = "Категория";
                    dgvMenu.Columns["Price"].HeaderText = "Цена (₽)";
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) { LoadMenu(); }

        private void btnAddMenu_Click(object sender, EventArgs e)
        {
            string name = txtMenuName.Text.Trim();
            string cat = cmbMenuCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(cat) || !decimal.TryParse(txtMenuPrice.Text, out decimal price))
            { MessageBox.Show("Заполните все поля корректно."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO MenuItems (Name, Category, Price) VALUES (@n, @c, @p)", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", cat);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.ExecuteNonQuery();
                }
                txtMenuName.Clear(); txtMenuPrice.Clear();
                LoadMenu();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEditMenu_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) { MessageBox.Show("Выберите блюдо."); return; }
            int id = (int)dgvMenu.CurrentRow.Cells["Id"].Value;
            string name = txtMenuName.Text.Trim();
            string cat = cmbMenuCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(cat) || !decimal.TryParse(txtMenuPrice.Text, out decimal price))
            { MessageBox.Show("Заполните все поля корректно."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE MenuItems SET Name=@n, Category=@c, Price=@p WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", cat);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                txtMenuName.Clear(); txtMenuPrice.Clear();
                LoadMenu();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDeleteMenu_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) { MessageBox.Show("Выберите блюдо."); return; }
            int id = (int)dgvMenu.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить блюдо?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM MenuItems WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadMenu();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;
            txtMenuName.Text = dgvMenu.CurrentRow.Cells["Name"].Value?.ToString();
            cmbMenuCategory.SelectedItem = dgvMenu.CurrentRow.Cells["Category"].Value?.ToString();
            txtMenuPrice.Text = dgvMenu.CurrentRow.Cells["Price"].Value?.ToString();
        }

        // ===== СТОЛИКИ =====
        private void LoadTables()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, TableNumber AS [Стол №], Seats AS [Мест], IsBooked AS [Занят] FROM Tables ORDER BY TableNumber", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTables.DataSource = dt;
                    dgvTables.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTableNumber.Text, out int num) || !int.TryParse(txtTableSeats.Text, out int seats))
            { MessageBox.Show("Введите корректные данные."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Tables (TableNumber, Seats, IsBooked) VALUES (@n, @s, 0)", conn);
                    cmd.Parameters.AddWithValue("@n", num);
                    cmd.Parameters.AddWithValue("@s", seats);
                    cmd.ExecuteNonQuery();
                }
                txtTableNumber.Clear(); txtTableSeats.Clear();
                LoadTables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEditTable_Click(object sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null) { MessageBox.Show("Выберите стол."); return; }
            int id = (int)dgvTables.CurrentRow.Cells["Id"].Value;
            if (!int.TryParse(txtTableNumber.Text, out int num) || !int.TryParse(txtTableSeats.Text, out int seats))
            { MessageBox.Show("Введите корректные данные."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Tables SET TableNumber=@n, Seats=@s WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", num);
                    cmd.Parameters.AddWithValue("@s", seats);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                txtTableNumber.Clear(); txtTableSeats.Clear();
                LoadTables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDeleteTable_Click(object sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null) { MessageBox.Show("Выберите стол."); return; }
            int id = (int)dgvTables.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить стол?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Tables WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadTables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnBookTable_Click(object sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null) { MessageBox.Show("Выберите стол."); return; }
            int id = (int)dgvTables.CurrentRow.Cells["Id"].Value;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Tables SET IsBooked=1 WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show($"Стол забронирован на {dtpTable.Value:dd.MM.yyyy HH:mm}");
                LoadTables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void dgvTables_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null) return;
            txtTableNumber.Text = dgvTables.CurrentRow.Cells["Стол №"].Value?.ToString();
            txtTableSeats.Text = dgvTables.CurrentRow.Cells["Мест"].Value?.ToString();
        }

        // ===== СУВЕНИРЫ =====
        private void LoadSouvenirs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name AS [Название], Price AS [Цена (₽)] FROM Souvenirs", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSouvenirs.DataSource = dt;
                    dgvSouvenirs.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnAddSouvenir_Click(object sender, EventArgs e)
        {
            string name = txtSouvenirName.Text.Trim();
            if (string.IsNullOrEmpty(name) || !decimal.TryParse(txtSouvenirPrice.Text, out decimal price))
            { MessageBox.Show("Заполните все поля."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Souvenirs (Name, Price) VALUES (@n, @p)", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.ExecuteNonQuery();
                }
                txtSouvenirName.Clear(); txtSouvenirPrice.Clear();
                LoadSouvenirs();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEditSouvenir_Click(object sender, EventArgs e)
        {
            if (dgvSouvenirs.CurrentRow == null) { MessageBox.Show("Выберите сувенир."); return; }
            int id = (int)dgvSouvenirs.CurrentRow.Cells["Id"].Value;
            string name = txtSouvenirName.Text.Trim();
            if (string.IsNullOrEmpty(name) || !decimal.TryParse(txtSouvenirPrice.Text, out decimal price))
            { MessageBox.Show("Заполните все поля."); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Souvenirs SET Name=@n, Price=@p WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                txtSouvenirName.Clear(); txtSouvenirPrice.Clear();
                LoadSouvenirs();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDeleteSouvenir_Click(object sender, EventArgs e)
        {
            if (dgvSouvenirs.CurrentRow == null) { MessageBox.Show("Выберите сувенир."); return; }
            int id = (int)dgvSouvenirs.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить сувенир?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Souvenirs WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadSouvenirs();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void dgvSouvenirs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSouvenirs.CurrentRow == null) return;
            txtSouvenirName.Text = dgvSouvenirs.CurrentRow.Cells["Название"].Value?.ToString();
            txtSouvenirPrice.Text = dgvSouvenirs.CurrentRow.Cells["Цена (₽)"].Value?.ToString();
        }

        // ===== ОПЛАТА =====
        private void LoadPayment()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name AS [Название], Category AS [Категория], Price AS [Цена (₽)] FROM MenuItems", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPayment.DataSource = dt;
                    dgvPayment.Columns["Id"].Visible = false;
                    UpdateTotal();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvPayment.SelectedRows)
            {
                if (decimal.TryParse(row.Cells["Цена (₽)"].Value?.ToString(), out decimal price))
                    total += price;
            }
            lblTotal.Text = $"Итого: {total} ₽";
        }

        private void dgvPayment_SelectionChanged(object sender, EventArgs e) { UpdateTotal(); }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvPayment.SelectedRows.Count == 0) { MessageBox.Show("Выберите блюда для оплаты."); return; }
            string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "не выбран";
            MessageBox.Show($"Оплата прошла успешно!\nСпособ: {method}\n{lblTotal.Text}");
        }
    }
}