using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ServiceMaterialsAccounting.Data;

namespace ServiceMaterialsAccounting.Forms
{
    public partial class OperationForm : Form
    {
        // Объявляем элементы управления
        public DataGridView? dgvOperations;
        public ComboBox? cmbMaterial;
        public ComboBox? cmbSupplier;
        public ComboBox? cmbOperationType;
        public NumericUpDown? numQuantity;
        public TextBox? txtEmployee;
        public DateTimePicker? dtpDate;
        public Button? btnAddOperation;
        public Button? btnCancelOperation;
        public Button? btnBack;

        
        public Dictionary<int, int?> materialSupplierMap = new Dictionary<int, int?>();

    
        public Dictionary<int, ComboBoxItem> supplierItems = new Dictionary<int, ComboBoxItem>();

     
        public class ComboBoxItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string OriginalName { get; set; } = string.Empty;

            public override string ToString()
            {
                return Name;
            }
        }

        public OperationForm()
        {
            InitializeCustomComponents();
        }

        public void InitializeCustomComponents()
        {
            try
            {
                this.Text = "Учет операций (Приход/Расход)";
                this.Size = new Size(1000, 700);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.MinimumSize = new Size(800, 600);

                CreateControls();
                LoadSuppliers();
                LoadMaterials();
                LoadOperations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CreateControls()
        {
            // DataGridView
            dgvOperations = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(960, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Материал
            var lblMaterial = new Label
            {
                Text = "Материал *:",
                Location = new Point(20, 20),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbMaterial = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(130, 20),
                Size = new Size(250, 25)
            };
            cmbMaterial.SelectedIndexChanged += CmbMaterial_SelectedIndexChanged;

            // Поставщик
            var lblSupplier = new Label
            {
                Text = "Поставщик:",
                Location = new Point(400, 20),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbSupplier = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(510, 20),
                Size = new Size(250, 25)
            };

            // Тип операции
            var lblOperationType = new Label
            {
                Text = "Тип операции *:",
                Location = new Point(20, 60),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbOperationType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(130, 60),
                Size = new Size(150, 25)
            };
            cmbOperationType.Items.AddRange(new[] { "Приход", "Расход" });
            cmbOperationType.SelectedIndex = 0;
            cmbOperationType.SelectedIndexChanged += CmbOperationType_SelectedIndexChanged;

            // Количество
            var lblQuantity = new Label
            {
                Text = "Количество *:",
                Location = new Point(400, 60),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            numQuantity = new NumericUpDown
            {
                Location = new Point(510, 60),
                Minimum = 1,
                Maximum = 10000,
                Value = 1,
                Size = new Size(100, 25)
            };

            // Сотрудник
            var lblEmployee = new Label
            {
                Text = "Сотрудник *:",
                Location = new Point(20, 100),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtEmployee = new TextBox
            {
                Location = new Point(130, 100),
                Size = new Size(250, 25),
                Text = Environment.UserName
            };

            // Дата
            var lblDate = new Label
            {
                Text = "Дата:",
                Location = new Point(400, 100),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpDate = new DateTimePicker
            {
                Location = new Point(510, 100),
                Value = DateTime.Now,
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            // Кнопки
            btnAddOperation = new Button
            {
                Text = "Добавить операцию",
                Location = new Point(20, 140),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen
            };
            btnAddOperation.Click += BtnAddOperation_Click;

            btnCancelOperation = new Button
            {
                Text = "Очистить форму",
                Location = new Point(180, 140),
                Size = new Size(150, 35)
            };
            btnCancelOperation.Click += BtnCancelOperation_Click;

            btnBack = new Button
            {
                Text = "Назад",
                Location = new Point(880, 610),
                Size = new Size(100, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnBack.Click += BtnBack_Click;

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[]
            {
                dgvOperations,
                lblMaterial, cmbMaterial,
                lblSupplier, cmbSupplier,
                lblOperationType, cmbOperationType,
                lblQuantity, numQuantity,
                lblEmployee, txtEmployee,
                lblDate, dtpDate,
                btnAddOperation, btnCancelOperation, btnBack
            });
        }

        public void LoadSuppliers()
        {
            try
            {
                if (cmbSupplier == null) return;

                using var connection = Database.GetConnection();
                connection.Open();

                string sql = "SELECT Id, Name FROM Suppliers ORDER BY Name";
                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                cmbSupplier.Items.Clear();
                cmbSupplier.Items.Add("-- Выберите поставщика --");

                supplierItems.Clear();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString() ?? "";

                    var item = new ComboBoxItem
                    {
                        Id = id,
                        Name = name
                    };

                    cmbSupplier.Items.Add(item);
                    supplierItems[id] = item;
                }

                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadMaterials()
        {
            try
            {
                if (cmbMaterial == null) return;

                using var connection = Database.GetConnection();
                connection.Open();

                string sql = @"
                    SELECT 
                        m.Id, 
                        m.Name, 
                        m.Quantity,
                        m.SupplierId
                    FROM Materials m 
                    ORDER BY m.Name";

                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                cmbMaterial.Items.Clear();
                cmbMaterial.Items.Add("-- Выберите материал --");

                materialSupplierMap.Clear();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString() ?? "";
                    int quantity = Convert.ToInt32(reader["Quantity"]);

                    // Правильное чтение SupplierId с проверкой на DBNull
                    int? supplierId = null;
                    var supplierIdValue = reader["SupplierId"];
                    if (supplierIdValue != DBNull.Value && supplierIdValue != null)
                    {
                        try
                        {
                            supplierId = Convert.ToInt32(supplierIdValue);
                        }
                        catch
                        {
                            supplierId = null;
                        }
                    }

                    string displayText = $"{name} (остаток: {quantity})";

                    var materialItem = new ComboBoxItem
                    {
                        Id = id,
                        Name = displayText,
                        OriginalName = name
                    };

                    cmbMaterial.Items.Add(materialItem);

                    // Сохраняем соответствие материала и поставщика
                    materialSupplierMap[id] = supplierId;
                }

                if (cmbMaterial.Items.Count > 0)
                    cmbMaterial.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CmbMaterial_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbMaterial == null || cmbSupplier == null)
                return;

            if (cmbMaterial.SelectedIndex <= 0)
            {
                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
                return;
            }

            // Получаем выбранный материал
            var materialItem = cmbMaterial.SelectedItem as ComboBoxItem;
            if (materialItem == null)
            {
                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
                return;
            }

            // Ищем поставщика для этого материала
            if (materialSupplierMap.TryGetValue(materialItem.Id, out int? supplierId))
            {
                if (supplierId.HasValue && supplierItems.ContainsKey(supplierId.Value))
                {
                    // Находим и выбираем соответствующего поставщика в ComboBox
                    bool found = false;
                    for (int i = 0; i < cmbSupplier.Items.Count; i++)
                    {
                        if (cmbSupplier.Items[i] is ComboBoxItem item && item.Id == supplierId.Value)
                        {
                            cmbSupplier.SelectedIndex = i;
                            found = true;
                            break;
                        }
                    }

                    if (!found && cmbSupplier.Items.Count > 0)
                    {
                        cmbSupplier.SelectedIndex = 0;
                    }
                }
                else if (cmbSupplier.Items.Count > 0)
                {
                    cmbSupplier.SelectedIndex = 0;
                }
            }
            else if (cmbSupplier.Items.Count > 0)
            {
                cmbSupplier.SelectedIndex = 0;
            }
        }

        public void LoadOperations()
        {
            try
            {
                if (dgvOperations == null)
                {
                    MessageBox.Show("DataGridView не инициализирован", "Ошибка");
                    return;
                }

                using var connection = Database.GetConnection();
                connection.Open();

                string sql = @"
                    SELECT 
                        o.Id,
                        o.Date,
                        m.Name as MaterialName,
                        o.OperationType,
                        o.Quantity,
                        COALESCE(s.Name, '—') as SupplierName,
                        o.Employee
                    FROM MaterialOperations o
                    INNER JOIN Materials m ON o.MaterialId = m.Id
                    LEFT JOIN Suppliers s ON o.SupplierId = s.Id
                    ORDER BY o.Date DESC, o.Id DESC
                    LIMIT 100";

                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                var dt = new DataTable();
                dt.Load(reader);

                dgvOperations.DataSource = dt;

                // Настройка колонок только если есть данные
                if (dt.Rows.Count > 0)
                {
                    ConfigureDataGridViewColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операций: {ex.Message}\nПодробности: {ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ConfigureDataGridViewColumns()
        {
            if (dgvOperations == null || dgvOperations.DataSource == null)
                return;

            if (dgvOperations.DataSource is DataTable dt)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    if (dgvOperations.Columns.Contains(column.ColumnName))
                    {
                        var col = dgvOperations.Columns[column.ColumnName];

                        switch (column.ColumnName)
                        {
                            case "Id":
                                col.Visible = false;
                                break;
                            case "Date":
                                col.HeaderText = "Дата";
                                col.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                                col.Width = 120;
                                break;
                            case "MaterialName":
                                col.HeaderText = "Материал";
                                col.Width = 200;
                                break;
                            case "OperationType":
                                col.HeaderText = "Тип операции";
                                col.Width = 100;
                                break;
                            case "Quantity":
                                col.HeaderText = "Количество";
                                col.Width = 100;
                                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                break;
                            case "SupplierName":
                                col.HeaderText = "Поставщик";
                                col.Width = 150;
                                break;
                            case "Employee":
                                col.HeaderText = "Сотрудник";
                                col.Width = 150;
                                break;
                        }
                    }
                }
            }
        }

        public void CmbOperationType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbSupplier == null || cmbOperationType == null) return;

            string operationType = cmbOperationType.SelectedItem?.ToString() ?? "";

            // Если выбрана операция "Расход", поставщик не нужен
            if (operationType == "Расход")
            {
                cmbSupplier.Enabled = false;
                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
            }
            else
            {
                cmbSupplier.Enabled = true;
            }
        }

        public void BtnAddOperation_Click(object? sender, EventArgs e)
        {
            if (cmbMaterial == null || cmbOperationType == null ||
                numQuantity == null || txtEmployee == null ||
                cmbSupplier == null || dtpDate == null)
            {
                MessageBox.Show("Ошибка инициализации элементов формы", "Ошибка");
                return;
            }

            // Валидация
            if (cmbMaterial.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите материал", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMaterial.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmployee.Text))
            {
                MessageBox.Show("Введите имя сотрудника", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployee.Focus();
                return;
            }

            string operationType = cmbOperationType.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrEmpty(operationType))
            {
                MessageBox.Show("Выберите тип операции", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Для прихода проверяем поставщика
            if (operationType == "Приход")
            {
                if (cmbSupplier.SelectedIndex <= 0)
                {
                    MessageBox.Show("Для операции прихода выберите поставщика", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbSupplier.Focus();
                    return;
                }
            }

            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                using var transaction = connection.BeginTransaction();

                try
                {
                    // Получаем ID материала
                    int materialId = 0;
                    if (cmbMaterial.SelectedItem is ComboBoxItem materialItem)
                    {
                        materialId = materialItem.Id;
                    }

                    // Получаем ID поставщика
                    int? supplierId = null;
                    if (operationType == "Приход" && cmbSupplier.SelectedItem is ComboBoxItem supplierItem)
                    {
                        supplierId = supplierItem.Id;
                    }

                    // Добавляем операцию
                    string insertOperationSql = @"
                        INSERT INTO MaterialOperations 
                            (MaterialId, SupplierId, OperationType, Quantity, Date, Employee) 
                        VALUES (@materialId, @supplierId, @operationType, @quantity, @date, @employee)";

                    using var cmdOperation = new SqliteCommand(insertOperationSql, connection, transaction);
                    cmdOperation.Parameters.AddWithValue("@materialId", materialId);
                    cmdOperation.Parameters.AddWithValue("@supplierId", supplierId ?? (object)DBNull.Value);
                    cmdOperation.Parameters.AddWithValue("@operationType", operationType);
                    cmdOperation.Parameters.AddWithValue("@quantity", Convert.ToInt32(numQuantity.Value));
                    cmdOperation.Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmdOperation.Parameters.AddWithValue("@employee", txtEmployee.Text.Trim());

                    cmdOperation.ExecuteNonQuery();

                    // Обновляем количество материала
                    string updateMaterialSql = operationType == "Приход"
                        ? "UPDATE Materials SET Quantity = Quantity + @quantity WHERE Id = @materialId"
                        : "UPDATE Materials SET Quantity = Quantity - @quantity WHERE Id = @materialId";

                    using var cmdMaterial = new SqliteCommand(updateMaterialSql, connection, transaction);
                    cmdMaterial.Parameters.AddWithValue("@materialId", materialId);
                    cmdMaterial.Parameters.AddWithValue("@quantity", Convert.ToInt32(numQuantity.Value));

                    cmdMaterial.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show($"Операция '{operationType}' успешно добавлена", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем данные
                    LoadOperations();
                    LoadMaterials(); // Перезагружаем, чтобы обновить остатки
                    ClearForm();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка при выполнении операции: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ClearForm()
        {
            if (cmbMaterial != null && cmbMaterial.Items.Count > 0)
                cmbMaterial.SelectedIndex = 0;

            if (cmbSupplier != null && cmbSupplier.Items.Count > 0)
                cmbSupplier.SelectedIndex = 0;

            if (cmbOperationType != null && cmbOperationType.Items.Count > 0)
                cmbOperationType.SelectedIndex = 0;

            if (cmbSupplier != null)
                cmbSupplier.Enabled = true; // Включаем поставщика при очистке

            if (numQuantity != null)
                numQuantity.Value = 1;

            if (txtEmployee != null)
                txtEmployee.Text = Environment.UserName;

            if (dtpDate != null)
                dtpDate.Value = DateTime.Now;
        }

        public void BtnCancelOperation_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        public void BtnBack_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
          
                dgvOperations?.Dispose();
                cmbMaterial?.Dispose();
                cmbSupplier?.Dispose();
                cmbOperationType?.Dispose();
                numQuantity?.Dispose();
                txtEmployee?.Dispose();
                dtpDate?.Dispose();
                btnAddOperation?.Dispose();
                btnCancelOperation?.Dispose();
                btnBack?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}