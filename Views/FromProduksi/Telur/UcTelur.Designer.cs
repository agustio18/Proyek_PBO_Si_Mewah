
namespace SiMewah.Views.Produksi.Telur
{
    partial class UcTelur
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblPencarian;
        private System.Windows.Forms.TextBox txtPencarian;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUbah;
        private System.Windows.Forms.DataGridView dgvTelur;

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
            lblPencarian = new Label();
            txtPencarian = new TextBox();
            btnCari = new Button();
            btnTambah = new Button();
            btnUbah = new Button();
            dgvTelur = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTelur).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblJudul.Location = new Point(15, 22);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(192, 48);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Data Telur";
            // 
            // lblPencarian
            // 
            lblPencarian.AutoSize = true;
            lblPencarian.BackColor = Color.Transparent;
            lblPencarian.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPencarian.ForeColor = Color.FromArgb(48, 56, 50);
            lblPencarian.Location = new Point(24, 66);
            lblPencarian.Name = "lblPencarian";
            lblPencarian.Size = new Size(96, 25);
            lblPencarian.TabIndex = 1;
            lblPencarian.Text = "Cari data:";
            // 
            // txtPencarian
            // 
            txtPencarian.BackColor = Color.White;
            txtPencarian.BorderStyle = BorderStyle.FixedSingle;
            txtPencarian.Font = new Font("Segoe UI", 9.5F);
            txtPencarian.ForeColor = Color.FromArgb(48, 56, 50);
            txtPencarian.Location = new Point(24, 94);
            txtPencarian.Name = "txtPencarian";
            txtPencarian.PlaceholderText = "Cari tanggal, jumlah, atau perkawinan";
            txtPencarian.Size = new Size(260, 33);
            txtPencarian.TabIndex = 2;
            // 
            // btnCari
            // 
            btnCari.BackColor = Color.FromArgb(53, 92, 69);
            btnCari.Cursor = Cursors.Hand;
            btnCari.FlatAppearance.BorderSize = 0;
            btnCari.FlatStyle = FlatStyle.Flat;
            btnCari.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCari.ForeColor = Color.White;
            btnCari.Location = new Point(292, 92);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(100, 38);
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
            btnTambah.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(506, 140);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(180, 38);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah Data";
            btnTambah.UseVisualStyleBackColor = false;
            // 
            // btnUbah
            // 
            btnUbah.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUbah.BackColor = Color.FromArgb(143, 175, 145);
            btnUbah.Cursor = Cursors.Hand;
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUbah.ForeColor = Color.FromArgb(48, 56, 50);
            btnUbah.Location = new Point(696, 140);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(120, 38);
            btnUbah.TabIndex = 5;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            // 
            // dgvTelur
            // 
            dgvTelur.AllowUserToAddRows = false;
            dgvTelur.AllowUserToDeleteRows = false;
            dgvTelur.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTelur.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTelur.BackgroundColor = Color.White;
            dgvTelur.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(53, 92, 69);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(53, 92, 69);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTelur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTelur.ColumnHeadersHeight = 40;
            dgvTelur.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTelur.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(48, 56, 50);
            dataGridViewCellStyle2.Padding = new Padding(5);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(143, 175, 145);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(48, 56, 50);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTelur.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTelur.EnableHeadersVisualStyles = false;
            dgvTelur.GridColor = Color.FromArgb(227, 231, 225);
            dgvTelur.Location = new Point(24, 194);
            dgvTelur.MultiSelect = false;
            dgvTelur.Name = "dgvTelur";
            dgvTelur.ReadOnly = true;
            dgvTelur.RowHeadersVisible = false;
            dgvTelur.RowHeadersWidth = 62;
            dgvTelur.RowTemplate.Height = 36;
            dgvTelur.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTelur.Size = new Size(792, 372);
            dgvTelur.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.MinimumWidth = 8;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.MinimumWidth = 8;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.MinimumWidth = 8;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // UcTelur
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(247, 245, 237);
            Controls.Add(lblJudul);
            Controls.Add(lblPencarian);
            Controls.Add(txtPencarian);
            Controls.Add(btnCari);
            Controls.Add(btnTambah);
            Controls.Add(btnUbah);
            Controls.Add(dgvTelur);
            Font = new Font("Segoe UI", 9.5F);
            Name = "UcTelur";
            Size = new Size(840, 590);
            ((System.ComponentModel.ISupportInitialize)dgvTelur).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
