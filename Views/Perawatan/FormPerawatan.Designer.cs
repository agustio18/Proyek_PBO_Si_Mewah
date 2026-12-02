namespace SiMewah.Views.Perawatan
{
    partial class FormPerawatan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblBurung = new Label();
            cmbBurung = new ComboBox();
            lblJenisPerawatan = new Label();
            cmbJenisPerawatan = new ComboBox();
            lblTanggalPerawatan = new Label();
            dtpTanggalPerawatan = new DateTimePicker();
            lblJumlahPerawatan = new Label();
            txtJumlahPerawatan = new TextBox();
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
            lblJudul.Location = new Point(35, 25);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(473, 60);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Form Data Perawatan";
            // 
            // lblBurung
            // 
            lblBurung.AutoSize = true;
            lblBurung.BackColor = Color.Transparent;
            lblBurung.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBurung.ForeColor = Color.FromArgb(48, 56, 50);
            lblBurung.Location = new Point(35, 110);
            lblBurung.Name = "lblBurung";
            lblBurung.Size = new Size(117, 25);
            lblBurung.TabIndex = 1;
            lblBurung.Text = "Pilih Burung";
            // 
            // cmbBurung
            // 
            cmbBurung.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBurung.ForeColor = Color.FromArgb(48, 56, 50);
            cmbBurung.FormattingEnabled = true;
            cmbBurung.Location = new Point(35, 135);
            cmbBurung.Name = "cmbBurung";
            cmbBurung.Size = new Size(1015, 33);
            cmbBurung.TabIndex = 2;
            // 
            // lblJenisPerawatan
            // 
            lblJenisPerawatan.AutoSize = true;
            lblJenisPerawatan.BackColor = Color.Transparent;
            lblJenisPerawatan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJenisPerawatan.ForeColor = Color.FromArgb(48, 56, 50);
            lblJenisPerawatan.Location = new Point(35, 205);
            lblJenisPerawatan.Name = "lblJenisPerawatan";
            lblJenisPerawatan.Size = new Size(148, 25);
            lblJenisPerawatan.TabIndex = 3;
            lblJenisPerawatan.Text = "Jenis Perawatan";
            // 
            // cmbJenisPerawatan
            // 
            cmbJenisPerawatan.BackColor = Color.White;
            cmbJenisPerawatan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJenisPerawatan.ForeColor = Color.FromArgb(48, 56, 50);
            cmbJenisPerawatan.FormattingEnabled = true;
            cmbJenisPerawatan.Location = new Point(35, 230);
            cmbJenisPerawatan.Name = "cmbJenisPerawatan";
            cmbJenisPerawatan.Size = new Size(1015, 33);
            cmbJenisPerawatan.TabIndex = 4;
            // 
            // lblTanggalPerawatan
            // 
            lblTanggalPerawatan.AutoSize = true;
            lblTanggalPerawatan.BackColor = Color.Transparent;
            lblTanggalPerawatan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTanggalPerawatan.ForeColor = Color.FromArgb(48, 56, 50);
            lblTanggalPerawatan.Location = new Point(34, 300);
            lblTanggalPerawatan.Name = "lblTanggalPerawatan";
            lblTanggalPerawatan.Size = new Size(173, 25);
            lblTanggalPerawatan.TabIndex = 5;
            lblTanggalPerawatan.Text = "Tanggal Perawatan";
            // 
            // dtpTanggalPerawatan
            // 
            dtpTanggalPerawatan.CalendarForeColor = Color.FromArgb(48, 56, 50);
            dtpTanggalPerawatan.CalendarTitleBackColor = Color.FromArgb(53, 92, 69);
            dtpTanggalPerawatan.Location = new Point(35, 325);
            dtpTanggalPerawatan.Name = "dtpTanggalPerawatan";
            dtpTanggalPerawatan.Size = new Size(1015, 31);
            dtpTanggalPerawatan.TabIndex = 6;
            // 
            // lblJumlahPerawatan
            // 
            lblJumlahPerawatan.AutoSize = true;
            lblJumlahPerawatan.BackColor = Color.Transparent;
            lblJumlahPerawatan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJumlahPerawatan.ForeColor = Color.FromArgb(48, 56, 50);
            lblJumlahPerawatan.Location = new Point(35, 395);
            lblJumlahPerawatan.Name = "lblJumlahPerawatan";
            lblJumlahPerawatan.Size = new Size(167, 25);
            lblJumlahPerawatan.TabIndex = 7;
            lblJumlahPerawatan.Text = "Jumlah Perawatan";
            // 
            // txtJumlahPerawatan
            // 
            txtJumlahPerawatan.ForeColor = Color.FromArgb(48, 56, 50);
            txtJumlahPerawatan.Location = new Point(35, 420);
            txtJumlahPerawatan.Name = "txtJumlahPerawatan";
            txtJumlahPerawatan.Size = new Size(1015, 31);
            txtJumlahPerawatan.TabIndex = 8;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(53, 92, 69);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(920, 595);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(120, 38);
            btnSimpan.TabIndex = 9;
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
            btnBatal.Location = new Point(790, 595);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(120, 38);
            btnBatal.TabIndex = 10;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            // 
            // FormPerawatan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 237);
            ClientSize = new Size(1078, 644);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Controls.Add(txtJumlahPerawatan);
            Controls.Add(lblJumlahPerawatan);
            Controls.Add(dtpTanggalPerawatan);
            Controls.Add(lblTanggalPerawatan);
            Controls.Add(cmbJenisPerawatan);
            Controls.Add(lblJenisPerawatan);
            Controls.Add(cmbBurung);
            Controls.Add(lblBurung);
            Controls.Add(lblJudul);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormPerawatan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormPerawatan";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblBurung;
        private ComboBox cmbBurung;
        private Label lblJenisPerawatan;
        private ComboBox cmbJenisPerawatan;
        private Label lblTanggalPerawatan;
        private DateTimePicker dtpTanggalPerawatan;
        private Label lblJumlahPerawatan;
        private TextBox txtJumlahPerawatan;
        private Button btnSimpan;
        private Button btnBatal;
    }
}