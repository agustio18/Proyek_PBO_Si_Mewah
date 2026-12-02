
namespace SiMewah.Views.Kandang
{
    partial class UcKandang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblDeskripsi;
        private System.Windows.Forms.TextBox txtPencarian;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUbah;
        private System.Windows.Forms.DataGridView dgvKandang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJenisKandang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKeterangan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblJudul = new Label();
            lblDeskripsi = new Label();
            txtPencarian = new TextBox();
            btnCari = new Button();
            btnTambah = new Button();
            btnUbah = new Button();
            dgvKandang = new DataGridView();
            colJenisKandang = new DataGridViewTextBoxColumn();
            colKeterangan = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKandang).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.BackColor = Color.Transparent;
            lblJudul.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblJudul.Location = new Point(35, 25);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(217, 41);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Data Kandang";
            // 
            // lblDeskripsi
            // 
            lblDeskripsi.AutoSize = true;
            lblDeskripsi.BackColor = Color.Transparent;
            lblDeskripsi.Font = new Font("Segoe UI", 10F);
            lblDeskripsi.ForeColor = Color.FromArgb(120, 128, 120);
            lblDeskripsi.Location = new Point(45, 76);
            lblDeskripsi.Name = "lblDeskripsi";
            lblDeskripsi.Size = new Size(133, 19);
            lblDeskripsi.TabIndex = 1;
            lblDeskripsi.Text = "Kelola data kandang";
            // 
            // txtPencarian
            // 
            txtPencarian.BackColor = Color.White;
            txtPencarian.BorderStyle = BorderStyle.FixedSingle;
            txtPencarian.Font = new Font("Segoe UI", 10F);
            txtPencarian.ForeColor = Color.FromArgb(48, 56, 50);
            txtPencarian.Location = new Point(35, 125);
            txtPencarian.Name = "txtPencarian";
            txtPencarian.PlaceholderText = "Cari jenis atau keterangan kandang";
            txtPencarian.Size = new Size(300, 30);
            txtPencarian.TabIndex = 2;
            // 
            // btnCari
            // 
            btnCari.BackColor = Color.FromArgb(53, 92, 69);
            btnCari.Cursor = Cursors.Hand;
            btnCari.FlatAppearance.BorderSize = 0;
            btnCari.FlatStyle = FlatStyle.Flat;
            btnCari.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCari.ForeColor = Color.White;
            btnCari.Location = new Point(345, 125);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(85, 35);
            btnCari.TabIndex = 3;
            btnCari.Text = "Cari";
            btnCari.UseVisualStyleBackColor = false;
            // 
            // btnTambah
            // 
            btnTambah.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTambah.BackColor = Color.FromArgb(53, 92, 69);
            btnTambah.Cursor = Cursors.Hand;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(790, 125);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(120, 38);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah Kandang";
            btnTambah.UseVisualStyleBackColor = false;
            // 
            // btnUbah
            // 
            btnUbah.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUbah.BackColor = Color.FromArgb(143, 175, 145);
            btnUbah.Cursor = Cursors.Hand;
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUbah.ForeColor = Color.FromArgb(48, 56, 50);
            btnUbah.Location = new Point(930, 125);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(120, 38);
            btnUbah.TabIndex = 5;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            // 
            // dgvKandang
            // 
            dgvKandang.AllowUserToAddRows = false;
            dgvKandang.AllowUserToDeleteRows = false;
            dgvKandang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKandang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKandang.BackgroundColor = Color.White;
            dgvKandang.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(53, 92, 69);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(53, 92, 69);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKandang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKandang.ColumnHeadersHeight = 38;
            dgvKandang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKandang.Columns.AddRange(new DataGridViewColumn[] { colJenisKandang, colKeterangan, colId });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(48, 56, 50);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(143, 175, 145);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(48, 56, 50);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvKandang.DefaultCellStyle = dataGridViewCellStyle2;
            dgvKandang.EnableHeadersVisualStyles = false;
            dgvKandang.GridColor = Color.FromArgb(227, 231, 225);
            dgvKandang.Location = new Point(35, 185);
            dgvKandang.MultiSelect = false;
            dgvKandang.Name = "dgvKandang";
            dgvKandang.ReadOnly = true;
            dgvKandang.RowHeadersVisible = false;
            dgvKandang.RowHeadersWidth = 62;
            dgvKandang.RowTemplate.Height = 34;
            dgvKandang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKandang.Size = new Size(1015, 420);
            dgvKandang.TabIndex = 6;
            // 
            // colJenisKandang
            // 
            colJenisKandang.FillWeight = 35F;
            colJenisKandang.HeaderText = "Jenis Kandang";
            colJenisKandang.MinimumWidth = 8;
            colJenisKandang.Name = "colJenisKandang";
            colJenisKandang.ReadOnly = true;
            // 
            // colKeterangan
            // 
            colKeterangan.FillWeight = 65F;
            colKeterangan.HeaderText = "Keterangan";
            colKeterangan.MinimumWidth = 8;
            colKeterangan.Name = "colKeterangan";
            colKeterangan.ReadOnly = true;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // UcKandang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 237);
            ClientSize = new Size(1085, 644);
            Controls.Add(dgvKandang);
            Controls.Add(btnUbah);
            Controls.Add(btnTambah);
            Controls.Add(btnCari);
            Controls.Add(txtPencarian);
            Controls.Add(lblDeskripsi);
            Controls.Add(lblJudul);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "UcKandang";
            ((System.ComponentModel.ISupportInitialize)dgvKandang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
