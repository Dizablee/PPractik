using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ServiceMaterialsAccounting.Data;
using ServiceMaterialsAccounting.Forms;

namespace ServiceMaterialsAccounting
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.FormClosing += LoginForm_FormClosing!;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT COUNT(*) FROM Users WHERE Login=@login AND Password=@password";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", txtLogin.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count == 1)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}