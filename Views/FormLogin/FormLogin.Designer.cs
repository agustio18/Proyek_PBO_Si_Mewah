namespace SiMewah.Views
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBrand = new Panel();
            lblBrandFooter = new Label();
            lblBrandDescription = new Label();
            lblBrand = new Label();
            pnlForm = new Panel();
            pnlLoginCard = new Panel();
            lblJudul = new Label();
            lblSubjudul = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPesan = new Label();
            btnLogin = new Button();
            pnlBrand.SuspendLayout();
            pnlForm.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(53, 92, 69);
            pnlBrand.Controls.Add(lblBrandFooter);
            pnlBrand.Controls.Add(lblBrandDescription);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(420, 680);
            pnlBrand.TabIndex = 0;
            // 
            // lblBrandFooter
            // 
            lblBrandFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBrandFooter.Font = new Font("Segoe UI", 9F);
            lblBrandFooter.ForeColor = Color.White;
            lblBrandFooter.Location = new Point(52, 600);
            lblBrandFooter.Name = "lblBrandFooter";
            lblBrandFooter.Size = new Size(320, 40);
            lblBrandFooter.TabIndex = 2;
            lblBrandFooter.Text = "Kelola data burung, kandang, produksi, dan perawatan.";
            // 
            // lblBrandDescription
            // 
            lblBrandDescription.Font = new Font("Segoe UI", 12F);
            lblBrandDescription.ForeColor = Color.White;
            lblBrandDescription.Location = new Point(52, 165);
            lblBrandDescription.Name = "lblBrandDescription";
            lblBrandDescription.Size = new Size(310, 100);
            lblBrandDescription.TabIndex = 1;
            lblBrandDescription.Text = "Sistem Informasi Manajemen Peternakan Burung Kenari";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(48, 80);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(220, 59);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "Si Mewah";
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.FromArgb(247, 245, 237);
            pnlForm.Controls.Add(pnlLoginCard);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(420, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(680, 680);
            pnlForm.TabIndex = 1;
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.Controls.Add(lblJudul);
            pnlLoginCard.Controls.Add(lblSubjudul);
            pnlLoginCard.Controls.Add(lblUsername);
            pnlLoginCard.Controls.Add(txtUsername);
            pnlLoginCard.Controls.Add(lblPassword);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(lblPesan);
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Location = new Point(130, 130);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(420, 420);
            pnlLoginCard.TabIndex = 0;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblJudul.Location = new Point(36, 34);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(207, 37);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Masuk ke akun";
            // 
            // lblSubjudul
            // 
            lblSubjudul.AutoSize = true;
            lblSubjudul.Font = new Font("Segoe UI", 10F);
            lblSubjudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblSubjudul.Location = new Point(40, 78);
            lblSubjudul.Name = "lblSubjudul";
            lblSubjudul.Size = new Size(237, 19);
            lblSubjudul.TabIndex = 1;
            lblSubjudul.Text = "Gunakan akun pengelola peternakan.";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(48, 56, 50);
            lblUsername.Location = new Point(36, 128);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(76, 19);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.FromArgb(48, 56, 50);
            txtUsername.Location = new Point(36, 153);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Masukkan username";
            txtUsername.Size = new Size(348, 27);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(48, 56, 50);
            lblPassword.Location = new Point(36, 203);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 19);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(48, 56, 50);
            txtPassword.Location = new Point(36, 228);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Masukkan password";
            txtPassword.Size = new Size(348, 27);
            txtPassword.TabIndex = 5;
            // 
            // lblPesan
            // 
            lblPesan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPesan.ForeColor = Color.FromArgb(48, 56, 50);
            lblPesan.Location = new Point(36, 270);
            lblPesan.Name = "lblPesan";
            lblPesan.Size = new Size(348, 38);
            lblPesan.TabIndex = 6;
            lblPesan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(143, 175, 145);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.FromArgb(48, 56, 50);
            btnLogin.Location = new Point(36, 324);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(348, 44);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // FormLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 237);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlForm);
            Controls.Add(pnlBrand);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(920, 600);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ter";
            Load += FormLogin_Load;
            Resize += FormLogin_Resize;
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Label lblBrand;
        private Label lblBrandDescription;
        private Label lblBrandFooter;
        private Panel pnlForm;
        private Panel pnlLoginCard;
        private Label lblJudul;
        private Label lblSubjudul;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPesan;
        private Button btnLogin;
    }
}
