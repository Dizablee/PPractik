using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ServiceMaterialsAccounting.Data;
using ServiceMaterialsAccounting.Forms;

namespace ServiceMaterialsAccounting
{
    public partial class MainForm : Form
    {
        public enum CurrentMode { None, Materials, Suppliers, Operations }
        public CurrentMode currentMode = CurrentMode.None;

        // Запомним оригинальные размеры для пропорционального изменения
        public Rectangle originalGridBounds;
        public Size originalFormSize;

        public MainForm()
        {
            InitializeComponent();

            // Запоминаем начальные размеры
            originalFormSize = this.ClientSize;
            originalGridBounds = panelGrid.Bounds;

            // Инициализируем заголовок
            lblTitle.Text = "Выберите раздел в меню";
            lblTitle.Visible = true;

            // Настраиваем DataGridView для авторасширения
            ConfigureDataGridView(dgvMaterials);
            ConfigureDataGridView(dgvSuppliers);
        }

        public void ConfigureDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv.Dock = DockStyle.Fill;
        }

        public void MainForm_SizeChanged(object sender, EventArgs e)
        {
            // При изменении размера формы обновляем шрифты и расположение
            UpdateUIForCurrentSize();
        }

        public void UpdateUIForCurrentSize()
        {
            // Масштабируем шрифт заголовка в зависимости от размера окна
            int fontSize = CalculateOptimalFontSize();
            lblTitle.Font = new Font("Microsoft Sans Serif", fontSize, FontStyle.Bold);

            // Центрируем заголовк
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Центрируем кнопки
            CenterButtons();

            // Обновляем DataGridView
            dgvMaterials.PerformLayout();
            dgvSuppliers.PerformLayout();
        }

        public int CalculateOptimalFontSize()
        {
            int baseSize = 14;
            int width = this.ClientSize.Width;

            if (width < 800) return baseSize - 2;
            if (width < 1000) return baseSize;
            if (width < 1200) return baseSize + 2;
            if (width < 1400) return baseSize + 4;
            return baseSize + 6;
        }

        public void CenterButtons()
        {
            int totalWidth = btnAdd.Width + btnEdit.Width + btnDelete.Width + 40; // 40 - отступы
            int startX = (panelButtons.Width - totalWidth) / 2;

            btnAdd.Location = new Point(startX, btnAdd.Location.Y);
            btnEdit.Location = new Point(startX + btnAdd.Width + 20, btnEdit.Location.Y);
            btnDelete.Location = new Point(startX + btnAdd.Width + btnEdit.Width + 40, btnDelete.Location.Y);
        }

        public void MaterialsMenu_Click(object sender, EventArgs e)
        {
            SwitchToMode(CurrentMode.Materials);
            LoadMaterials();
        }

        public void SuppliersMenu_Click(object sender, EventArgs e)
        {
            SwitchToMode(CurrentMode.Suppliers);
            LoadSuppliers();
        }

        public void OperationsMenu_Click(object sender, EventArgs e)
        {
            // Скрываем панель материалов/поставщиков
            SwitchToMode(CurrentMode.None);

            // Открываем форму операций
            var operationForm = new OperationForm();
            operationForm.ShowDialog();
        }

        public void SwitchToMode(CurrentMode mode)
        {
            // Скрываем все
            dgvMaterials.Visible = false;
            dgvSuppliers.Visible = false;
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;

            // Показываем нужные элементы
            currentMode = mode;

            switch (mode)
            {
                case CurrentMode.Materials:
                    dgvMaterials.Visible = true;
                    lblTitle.Text = "УПРАВЛЕНИЕ МАТЕРИАЛАМИ";
                    btnAdd.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    break;

                case CurrentMode.Suppliers:
                    dgvSuppliers.Visible = true;
                    lblTitle.Text = "УПРАВЛЕНИЕ ПОСТАВЩИКАМИ";
                    btnAdd.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    break;

                case CurrentMode.Operations:
                    lblTitle.Text = "ОПЕРАЦИИ ПРИХОДА/РАСХОДА";
                    break;

                default:
                    lblTitle.Text = "Выберите раздел в меню";
                    break;
            }

            // Центрируем кнопки после изменения видимости
            CenterButtons();
        }

        public void LoadMaterials()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string sql = @"
                    SELECT 
                        m.Id,
                        m.Name,
                        m.Category,
                        m.Quantity,
                        m.MinQuantity,
                        COALESCE(s.Name, 'Не указан') as SupplierName
                    FROM Materials m
                    LEFT JOIN Suppliers s ON m.SupplierId = s.Id
                    ORDER BY m.Name";

                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();
                dt.Load(reader);

                dgvMaterials.DataSource = dt;

                // Настраиваем колонки
                ConfigureDataGridViewColumns(dgvMaterials, "Материалы");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка");
            }
        }

        public void LoadSuppliers()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string sql = "SELECT * FROM Suppliers ORDER BY Name";
                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();
                dt.Load(reader);

                dgvSuppliers.DataSource = dt;

                // Настраиваем колонки
                ConfigureDataGridViewColumns(dgvSuppliers, "Поставщики");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка");
            }
        }

        public void ConfigureDataGridViewColumns(DataGridView dgv, string mode)
        {
            // Скрываем колонку Id
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;

            // Устанавливаем заголовки и ширину в зависимости от режима
            if (mode == "Материалы")
            {
                if (dgv.Columns.Contains("Name"))
                {
                    dgv.Columns["Name"].HeaderText = "Наименование";
                    dgv.Columns["Name"].FillWeight = 30;
                }
                if (dgv.Columns.Contains("Category"))
                {
                    dgv.Columns["Category"].HeaderText = "Категория";
                    dgv.Columns["Category"].FillWeight = 20;
                }
                if (dgv.Columns.Contains("Quantity"))
                {
                    dgv.Columns["Quantity"].HeaderText = "Количество";
                    dgv.Columns["Quantity"].FillWeight = 15;
                    dgv.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgv.Columns.Contains("MinQuantity"))
                {
                    dgv.Columns["MinQuantity"].HeaderText = "Мин. остаток";
                    dgv.Columns["MinQuantity"].FillWeight = 15;
                    dgv.Columns["MinQuantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgv.Columns.Contains("SupplierName"))
                {
                    dgv.Columns["SupplierName"].HeaderText = "Поставщик";
                    dgv.Columns["SupplierName"].FillWeight = 20;
                }
            }
            else if (mode == "Поставщики")
            {
                if (dgv.Columns.Contains("Name"))
                {
                    dgv.Columns["Name"].HeaderText = "Наименование";
                    dgv.Columns["Name"].FillWeight = 30;
                }
                if (dgv.Columns.Contains("Phone"))
                {
                    dgv.Columns["Phone"].HeaderText = "Телефон";
                    dgv.Columns["Phone"].FillWeight = 20;
                }
                if (dgv.Columns.Contains("Email"))
                {
                    dgv.Columns["Email"].HeaderText = "Email";
                    dgv.Columns["Email"].FillWeight = 25;
                }
                if (dgv.Columns.Contains("Address"))
                {
                    dgv.Columns["Address"].HeaderText = "Адрес";
                    dgv.Columns["Address"].FillWeight = 25;
                }
            }

            // Настраиваем стиль заголовков
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;

            // Чередование цветов строк для лучшей читаемости
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
        }

        public void BtnAdd_Click(object sender, EventArgs e)
        {
            if (currentMode == CurrentMode.Materials)
            {
                var form = new MaterialEditForm();
                if (form.ShowDialog() == DialogResult.OK)
                    LoadMaterials();
            }
            else if (currentMode == CurrentMode.Suppliers)
            {
                var form = new SupplierEditForm();
                if (form.ShowDialog() == DialogResult.OK)
                    LoadSuppliers();
            }
        }

        public void BtnEdit_Click(object sender, EventArgs e)
        {
            if (currentMode == CurrentMode.Materials)
            {
                if (dgvMaterials.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgvMaterials.CurrentRow.Cells["Id"].Value);
                    var form = new MaterialEditForm(id);
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadMaterials();
                }
                else
                {
                    MessageBox.Show("Выберите материал для редактирования", "Внимание");
                }
            }
            else if (currentMode == CurrentMode.Suppliers)
            {
                if (dgvSuppliers.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["Id"].Value);
                    var form = new SupplierEditForm(id);
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadSuppliers();
                }
                else
                {
                    MessageBox.Show("Выберите поставщика для редактирования", "Внимание");
                }
            }
        }

        public void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentMode == CurrentMode.Materials)
            {
                if (dgvMaterials.CurrentRow != null)
                {
                    string materialName = dgvMaterials.CurrentRow.Cells["Name"].Value.ToString();

                    var result = MessageBox.Show($"Удалить материал '{materialName}'?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvMaterials.CurrentRow.Cells["Id"].Value);
                        using var connection = Database.GetConnection();
                        connection.Open();
                        string sql = "DELETE FROM Materials WHERE Id=@id";
                        using var cmd = new SqliteCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        LoadMaterials();
                        MessageBox.Show("Материал удален", "Успешно");
                    }
                }
            }
            else if (currentMode == CurrentMode.Suppliers)
            {
                if (dgvSuppliers.CurrentRow != null)
                {
                    string supplierName = dgvSuppliers.CurrentRow.Cells["Name"].Value.ToString();

                    var result = MessageBox.Show($"Удалить поставщика '{supplierName}'?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["Id"].Value);
                        using var connection = Database.GetConnection();
                        connection.Open();
                        string sql = "DELETE FROM Suppliers WHERE Id=@id";
                        using var cmd = new SqliteCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        LoadSuppliers();
                        MessageBox.Show("Поставщик удален", "Успешно");
                    }
                }
            }
        }

        public void ClearDbItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Очистить все данные и загрузить тестовые?\nЭто действие нельзя отменить.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Database.CleanDatabase();
                if (currentMode == CurrentMode.Materials)
                    LoadMaterials();
                else if (currentMode == CurrentMode.Suppliers)
                    LoadSuppliers();
                MessageBox.Show("База данных очищена", "Успех");
            }
        }
    }
}