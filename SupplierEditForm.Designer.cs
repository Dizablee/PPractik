namespace ServiceMaterialsAccounting.Forms
{
    partial class SupplierEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblName, lblPhone, lblEmail, lblAddress;
        private TextBox txtName, txtPhone, txtEmail, txtAddress;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new Label(); this.lblPhone = new Label();
            this.lblEmail = new Label(); this.lblAddress = new Label();
            this.txtName = new TextBox(); this.txtPhone = new TextBox();
            this.txtEmail = new TextBox(); this.txtAddress = new TextBox();
            this.btnSave = new Button(); this.btnCancel = new Button();

            // Labels
            this.lblName.Text = "Наименование:"; this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblPhone.Text = "Телефон:"; this.lblPhone.Location = new System.Drawing.Point(20, 60);
            this.lblEmail.Text = "Email:"; this.lblEmail.Location = new System.Drawing.Point(20, 100);
            this.lblAddress.Text = "Адрес:"; this.lblAddress.Location = new System.Drawing.Point(20, 140);

            // TextBoxes
            this.txtName.Location = new System.Drawing.Point(150, 20); this.txtName.Size = new System.Drawing.Size(200, 23);
            this.txtPhone.Location = new System.Drawing.Point(150, 60); this.txtPhone.Size = new System.Drawing.Size(200, 23);
            this.txtEmail.Location = new System.Drawing.Point(150, 100); this.txtEmail.Size = new System.Drawing.Size(200, 23);
            this.txtAddress.Location = new System.Drawing.Point(150, 140); this.txtAddress.Size = new System.Drawing.Size(200, 23);

            // Buttons
            this.btnSave.Text = "Сохранить"; this.btnSave.Location = new System.Drawing.Point(50, 190); this.btnSave.Click += BtnSave_Click;
            this.btnCancel.Text = "Отмена"; this.btnCancel.Location = new System.Drawing.Point(200, 190); this.btnCancel.Click += BtnCancel_Click;

            // Form
            this.ClientSize = new System.Drawing.Size(380, 250);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblName, this.lblPhone, this.lblEmail, this.lblAddress,
                this.txtName, this.txtPhone, this.txtEmail, this.txtAddress,
                this.btnSave, this.btnCancel
            });
            this.Text = "Редактирование поставщика";
        }
    }
}
