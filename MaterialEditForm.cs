using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ServiceMaterialsAccounting.Data;

namespace ServiceMaterialsAccounting.Forms
{
    public partial class MaterialEditForm : Form
    {
        public int? materialId = null;

        public MaterialEditForm(int? id = null)
        {
            InitializeComponent();
            materialId = id;
        }

        public void MaterialEditForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            if (materialId.HasValue)
                LoadMaterial();
        }

        public void LoadSuppliers()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string sql = "SELECT Id, Name FROM Suppliers ORDER BY Name";
                using var cmd = new SqliteCommand(sql, connection);
                using var reader = cmd.ExecuteReader();

                // Добавляем пустой элемент
                cmbSupplier.Items.Add("-- Выберите поставщика --");

                while (reader.Read())
                {
                    string supplierName = reader["Name"].ToString();
                    cmbSupplier.Items.Add(supplierName);
                }

                cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}");
            }
        }

        public void LoadMaterial()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                var cmd = new SqliteCommand("SELECT * FROM Materials WHERE Id=@id", connection);
                cmd.Parameters.AddWithValue("@id", materialId.Value);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    txtCategory.Text = reader["Category"].ToString();
                    numQuantity.Value = Convert.ToDecimal(reader["Quantity"]);
                    numMinQuantity.Value = Convert.ToDecimal(reader["MinQuantity"]);

                    // Выбираем поставщика если есть
                    if (!reader.IsDBNull(reader.GetOrdinal("SupplierId")))
                    {
                        int supplierId = Convert.ToInt32(reader["SupplierId"]);
                        SelectSupplier(supplierId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материала: {ex.Message}");
            }
        }

        public void SelectSupplier(int supplierId)
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                var cmd = new SqliteCommand("SELECT Name FROM Suppliers WHERE Id=@id", connection);
                cmd.Parameters.AddWithValue("@id", supplierId);
                var supplierName = cmd.ExecuteScalar()?.ToString();

                if (!string.IsNullOrEmpty(supplierName))
                {
                    for (int i = 0; i < cmbSupplier.Items.Count; i++)
                    {
                        if (cmbSupplier.Items[i].ToString() == supplierName)
                        {
                            cmbSupplier.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска поставщика: {ex.Message}");
            }
        }

        public void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование материала", "Ошибка");
                txtName.Focus();
                return;
            }

            // Проверяем уникальность названия
            if (!IsMaterialNameUnique(txtName.Text.Trim(), materialId))
            {
                MessageBox.Show("Материал с таким названием уже существует!", "Ошибка");
                txtName.Focus();
                txtName.SelectAll();
                return;
            }

            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                SqliteCommand cmd;
                int? selectedSupplierId = GetSelectedSupplierId();

                if (materialId.HasValue)
                {
                    cmd = new SqliteCommand(
                        @"UPDATE Materials SET 
                    Name=@name, 
                    Category=@category, 
                    Quantity=@quantity, 
                    MinQuantity=@minQuantity,
                    SupplierId=@supplierId 
                WHERE Id=@id",
                        connection);
                    cmd.Parameters.AddWithValue("@id", materialId.Value);
                }
                else
                {
                    cmd = new SqliteCommand(
                        @"INSERT INTO Materials 
                    (Name, Category, Quantity, MinQuantity, SupplierId) 
                VALUES (@name,@category,@quantity,@minQuantity,@supplierId)",
                        connection);
                }

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@category", txtCategory.Text.Trim());
                cmd.Parameters.AddWithValue("@quantity", Convert.ToInt32(numQuantity.Value));
                cmd.Parameters.AddWithValue("@minQuantity", Convert.ToInt32(numMinQuantity.Value));

                if (selectedSupplierId.HasValue)
                    cmd.Parameters.AddWithValue("@supplierId", selectedSupplierId.Value);
                else
                    cmd.Parameters.AddWithValue("@supplierId", DBNull.Value);

                cmd.ExecuteNonQuery();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // Constraint violation
            {
                MessageBox.Show("Материал с таким названием уже существует!", "Ошибка");
                txtName.Focus();
                txtName.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        public bool IsMaterialNameUnique(string materialName, int? currentId)
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string sql;
                SqliteCommand cmd;

                if (currentId.HasValue)
                {
                    sql = "SELECT COUNT(*) FROM Materials WHERE Name = @name AND Id != @id";
                    cmd = new SqliteCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@id", currentId.Value);
                }
                else
                {
                    sql = "SELECT COUNT(*) FROM Materials WHERE Name = @name";
                    cmd = new SqliteCommand(sql, connection);
                }

                cmd.Parameters.AddWithValue("@name", materialName);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки уникальности: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public int? GetSelectedSupplierId()
        {
            if (cmbSupplier.SelectedIndex <= 0)
                return null;

            string selectedSupplierName = cmbSupplier.SelectedItem.ToString();

            using var connection = Database.GetConnection();
            connection.Open();

            var cmd = new SqliteCommand("SELECT Id FROM Suppliers WHERE Name=@name", connection);
            cmd.Parameters.AddWithValue("@name", selectedSupplierName);
            var result = cmd.ExecuteScalar();

            return result != null ? Convert.ToInt32(result) : (int?)null;
        }

        public void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}