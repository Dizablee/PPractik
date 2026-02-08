using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ServiceMaterialsAccounting.Data;

namespace ServiceMaterialsAccounting.Forms
{
    public partial class SupplierEditForm : Form
    {
        private int? supplierId = null;

        public SupplierEditForm(int? id = null)
        {
            InitializeComponent();
            supplierId = id;
            if (supplierId.HasValue)
                LoadSupplier();
        }

        private void LoadSupplier()
        {
            using var connection = Database.GetConnection();
            connection.Open();
            var cmd = new SqliteCommand("SELECT * FROM Suppliers WHERE Id=@id", connection);
            cmd.Parameters.AddWithValue("@id", supplierId.Value);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtName.Text = reader["Name"].ToString();
                txtPhone.Text = reader["Phone"].ToString();
                txtEmail.Text = reader["Email"].ToString();
                txtAddress.Text = reader["Address"].ToString();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using var connection = Database.GetConnection();
            connection.Open();
            SqliteCommand cmd;

            if (supplierId.HasValue)
            {
                cmd = new SqliteCommand(
                    "UPDATE Suppliers SET Name=@name, Phone=@phone, Email=@email, Address=@address WHERE Id=@id", connection);
                cmd.Parameters.AddWithValue("@id", supplierId.Value);
            }
            else
            {
                cmd = new SqliteCommand(
                    "INSERT INTO Suppliers (Name, Phone, Email, Address) VALUES (@name,@phone,@email,@address)", connection);
            }

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@address", txtAddress.Text);

            cmd.ExecuteNonQuery();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
