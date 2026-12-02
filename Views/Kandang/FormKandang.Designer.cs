
namespace SiMewah.Views.Kandang
{
    partial class FormKandang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblJenis;
        private System.Windows.Forms.ComboBox cmbJenis;
        private System.Windows.Forms.Label lblKeterangan;
        private System.Windows.Forms.TextBox txtKeterangan;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnBatal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblJenis = new Label();
            cmbJenis = new ComboBox();
            lblKeterangan = new Label();
            txtKeterangan = new TextBox();
            btnSimpan = new Button();
            btnBatal = new Button();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.BackColor = Color.Transparent;
            lblJudul.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblJudul.Location = new Point(24, 15);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(224, 41);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Form Kandang";
            // 
            // lblJenis
            // 
            lblJenis.AutoSize = true;
            lblJenis.BackColor = Color.Transparent;
            lblJenis.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJenis.ForeColor = Color.FromArgb(48, 56, 50);
            lblJenis.Location = new Point(24, 66);
            lblJenis.Name = "lblJenis";
            lblJenis.Size = new Size(85, 15);
            lblJenis.TabIndex = 1;
            lblJenis.Text = "Jenis Kandang";
            // 
            // cmbJenis
            // 
            cmbJenis.BackColor = Color.White;
            cmbJenis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJenis.ForeColor = Color.FromArgb(48, 56, 50);
            cmbJenis.FormattingEnabled = true;
            cmbJenis.Location = new Point(24, 81);
            cmbJenis.Name = "cmbJenis";
            cmbJenis.Size = new Size(666, 23);
            cmbJenis.TabIndex = 2;
            // 
            // lblKeterangan
            // 
            lblKeterangan.AutoSize = true;
            lblKeterangan.BackColor = Color.Transparent;
            lblKeterangan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKeterangan.ForeColor = Color.FromArgb(48, 56, 50);
            lblKeterangan.Location = new Point(24, 123);
            lblKeterangan.Name = "lblKeterangan";
            lblKeterangan.Size = new Size(72, 15);
            lblKeterangan.TabIndex = 3;
            lblKeterangan.Text = "Keterangan";
            // 
            // txtKeterangan
            // 
            txtKeterangan.BackColor = Color.White;
            txtKeterangan.ForeColor = Color.FromArgb(48, 56, 50);
            txtKeterangan.Location = new Point(24, 138);
            txtKeterangan.Multiline = true;
            txtKeterangan.Name = "txtKeterangan";
            txtKeterangan.ScrollBars = ScrollBars.Vertical;
            txtKeterangan.Size = new Size(666, 110);
            txtKeterangan.TabIndex = 4;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(53, 92, 69);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.FlatAppearance.BorderColor = Color.FromArgb(227, 231, 225);
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(644, 354);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(84, 23);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.White;
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.FlatAppearance.BorderColor = Color.FromArgb(227, 231, 225);
            btnBatal.FlatStyle = FlatStyle.Flat;
            btnBatal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBatal.ForeColor = Color.FromArgb(53, 92, 69);
            btnBatal.Location = new Point(553, 354);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(84, 23);
            btnBatal.TabIndex = 6;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            // 
            // FormKandang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 237);
            ClientSize = new Size(755, 386);
            Controls.Add(lblJudul);
            Controls.Add(lblJenis);
            Controls.Add(cmbJenis);
            Controls.Add(lblKeterangan);
            Controls.Add(txtKeterangan);
            Controls.Add(btnSimpan);
            Controls.Add(btnBatal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormKandang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form Kandang";
            Load += FormKandang_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
