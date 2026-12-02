namespace SiMewah
{
    partial class Form1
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlSidebar = new Panel();
            btnKeluar = new Button();
            btnRekomendasi = new Button();
            btnPerawatan = new Button();
            btnProduksi = new Button();
            btnKandang = new Button();
            btnBurung = new Button();
            btnDashboard = new Button();
            lblBrandDescription = new Label();
            lblBrand = new Label();
            pnlMain = new Panel();
            pnlDashboard = new Panel();
            btnCardBurung = new Button();
            btnCardKandang = new Button();
            btnCardProduksi = new Button();
            btnCardPerawatan = new Button();
            btnCardRekomendasi = new Button();
            lblFeatureTitle = new Label();
            lblDeskripsi = new Label();
            lblJudul = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlDashboard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(53, 92, 69);
            pnlSidebar.Controls.Add(btnKeluar);
            pnlSidebar.Controls.Add(btnRekomendasi);
            pnlSidebar.Controls.Add(btnPerawatan);
            pnlSidebar.Controls.Add(btnProduksi);
            pnlSidebar.Controls.Add(btnKandang);
            pnlSidebar.Controls.Add(btnBurung);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblBrandDescription);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(20);
            pnlSidebar.Size = new Size(245, 720);
            pnlSidebar.TabIndex = 0;
            // 
            // btnKeluar
            // 
            btnKeluar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKeluar.BackColor = Color.White;
            btnKeluar.Cursor = Cursors.Hand;
            btnKeluar.FlatAppearance.BorderSize = 0;
            btnKeluar.FlatStyle = FlatStyle.Flat;
            btnKeluar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKeluar.ForeColor = Color.FromArgb(53, 92, 69);
            btnKeluar.Location = new Point(20, 652);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(205, 44);
            btnKeluar.TabIndex = 8;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = false;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // btnRekomendasi
            // 
            btnRekomendasi.BackColor = Color.FromArgb(53, 92, 69);
            btnRekomendasi.Cursor = Cursors.Hand;
            btnRekomendasi.FlatAppearance.BorderSize = 0;
            btnRekomendasi.FlatStyle = FlatStyle.Flat;
            btnRekomendasi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRekomendasi.ForeColor = Color.White;
            btnRekomendasi.Location = new Point(20, 405);
            btnRekomendasi.Name = "btnRekomendasi";
            btnRekomendasi.Size = new Size(205, 44);
            btnRekomendasi.TabIndex = 7;
            btnRekomendasi.Text = "Rekomendasi";
            btnRekomendasi.UseVisualStyleBackColor = false;
            btnRekomendasi.Click += btnRekomendasi_Click;
            // 
            // btnPerawatan
            // 
            btnPerawatan.BackColor = Color.FromArgb(53, 92, 69);
            btnPerawatan.Cursor = Cursors.Hand;
            btnPerawatan.FlatAppearance.BorderSize = 0;
            btnPerawatan.FlatStyle = FlatStyle.Flat;
            btnPerawatan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPerawatan.ForeColor = Color.White;
            btnPerawatan.Location = new Point(20, 353);
            btnPerawatan.Name = "btnPerawatan";
            btnPerawatan.Size = new Size(205, 44);
            btnPerawatan.TabIndex = 6;
            btnPerawatan.Text = "Perawatan";
            btnPerawatan.UseVisualStyleBackColor = false;
            btnPerawatan.Click += btnPerawatan_Click;
            // 
            // btnProduksi
            // 
            btnProduksi.BackColor = Color.FromArgb(53, 92, 69);
            btnProduksi.Cursor = Cursors.Hand;
            btnProduksi.FlatAppearance.BorderSize = 0;
            btnProduksi.FlatStyle = FlatStyle.Flat;
            btnProduksi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnProduksi.ForeColor = Color.White;
            btnProduksi.Location = new Point(20, 301);
            btnProduksi.Name = "btnProduksi";
            btnProduksi.Size = new Size(205, 44);
            btnProduksi.TabIndex = 5;
            btnProduksi.Text = "Produksi";
            btnProduksi.UseVisualStyleBackColor = false;
            btnProduksi.Click += btnProduksi_Click;
            // 
            // btnKandang
            // 
            btnKandang.BackColor = Color.FromArgb(53, 92, 69);
            btnKandang.Cursor = Cursors.Hand;
            btnKandang.FlatAppearance.BorderSize = 0;
            btnKandang.FlatStyle = FlatStyle.Flat;
            btnKandang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKandang.ForeColor = Color.White;
            btnKandang.Location = new Point(20, 249);
            btnKandang.Name = "btnKandang";
            btnKandang.Size = new Size(205, 44);
            btnKandang.TabIndex = 4;
            btnKandang.Text = "Data Kandang";
            btnKandang.UseVisualStyleBackColor = false;
            btnKandang.Click += btnKandang_Click;
            // 
            // btnBurung
            // 
            btnBurung.BackColor = Color.FromArgb(53, 92, 69);
            btnBurung.Cursor = Cursors.Hand;
            btnBurung.FlatAppearance.BorderSize = 0;
            btnBurung.FlatStyle = FlatStyle.Flat;
            btnBurung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBurung.ForeColor = Color.White;
            btnBurung.Location = new Point(20, 197);
            btnBurung.Name = "btnBurung";
            btnBurung.Size = new Size(205, 44);
            btnBurung.TabIndex = 3;
            btnBurung.Text = "Data Burung";
            btnBurung.UseVisualStyleBackColor = false;
            btnBurung.Click += btnBurung_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.White;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(53, 92, 69);
            btnDashboard.Location = new Point(20, 145);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(205, 44);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblBrandDescription
            // 
            lblBrandDescription.ForeColor = Color.White;
            lblBrandDescription.Location = new Point(23, 68);
            lblBrandDescription.Name = "lblBrandDescription";
            lblBrandDescription.Size = new Size(190, 48);
            lblBrandDescription.TabIndex = 1;
            lblBrandDescription.Text = "Manajemen peternakan burung kenari";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(20, 25);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(161, 38);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "SI MEWAH";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(247, 245, 237);
            pnlMain.BackgroundImage = (Image)resources.GetObject("pnlMain.BackgroundImage");
            pnlMain.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMain.Controls.Add(pnlDashboard);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(30);
            pnlMain.Size = new Size(1035, 720);
            pnlMain.TabIndex = 1;
            // 
            // pnlDashboard
            // 
            pnlDashboard.BackColor = Color.Transparent;
            pnlDashboard.Controls.Add(btnCardKandang);
            pnlDashboard.Controls.Add(lblFeatureTitle);
            pnlDashboard.Controls.Add(btnCardBurung);
            pnlDashboard.Controls.Add(btnCardPerawatan);
            pnlDashboard.Controls.Add(btnCardProduksi);
            pnlDashboard.Controls.Add(btnCardRekomendasi);
            pnlDashboard.Controls.Add(lblDeskripsi);
            pnlDashboard.Controls.Add(lblJudul);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(30, 30);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(975, 660);
            pnlDashboard.TabIndex = 0;
            pnlDashboard.Paint += pnlDashboard_Paint;
            // 
            // btnCardBurung
            // 
            btnCardBurung.BackColor = Color.White;
            btnCardBurung.Cursor = Cursors.Hand;
            btnCardBurung.FlatAppearance.BorderColor = Color.FromArgb(143, 175, 145);
            btnCardBurung.FlatStyle = FlatStyle.Flat;
            btnCardBurung.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCardBurung.ForeColor = Color.FromArgb(53, 92, 69);
            btnCardBurung.Location = new Point(36, 167);
            btnCardBurung.Margin = new Padding(0, 0, 16, 16);
            btnCardBurung.Name = "btnCardBurung";
            btnCardBurung.Size = new Size(275, 110);
            btnCardBurung.TabIndex = 0;
            btnCardBurung.Text = "Data Burung\nKelola data burung kenari";
            btnCardBurung.UseVisualStyleBackColor = false;
            btnCardBurung.Click += btnBurung_Click;
            // 
            // btnCardKandang
            // 
            btnCardKandang.BackColor = Color.White;
            btnCardKandang.Cursor = Cursors.Hand;
            btnCardKandang.FlatAppearance.BorderColor = Color.FromArgb(143, 175, 145);
            btnCardKandang.FlatStyle = FlatStyle.Flat;
            btnCardKandang.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCardKandang.ForeColor = Color.FromArgb(53, 92, 69);
            btnCardKandang.Location = new Point(36, 309);
            btnCardKandang.Margin = new Padding(0, 0, 16, 16);
            btnCardKandang.Name = "btnCardKandang";
            btnCardKandang.Size = new Size(275, 110);
            btnCardKandang.TabIndex = 1;
            btnCardKandang.Text = "Data Kandang\nKelola informasi kandang";
            btnCardKandang.UseVisualStyleBackColor = false;
            btnCardKandang.Click += btnKandang_Click;
            // 
            // btnCardProduksi
            // 
            btnCardProduksi.BackColor = Color.White;
            btnCardProduksi.Cursor = Cursors.Hand;
            btnCardProduksi.FlatAppearance.BorderColor = Color.FromArgb(143, 175, 145);
            btnCardProduksi.FlatStyle = FlatStyle.Flat;
            btnCardProduksi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCardProduksi.ForeColor = Color.FromArgb(53, 92, 69);
            btnCardProduksi.Location = new Point(348, 167);
            btnCardProduksi.Margin = new Padding(0, 0, 16, 16);
            btnCardProduksi.Name = "btnCardProduksi";
            btnCardProduksi.Size = new Size(275, 110);
            btnCardProduksi.TabIndex = 2;
            btnCardProduksi.Text = "Produksi\nPerkawinan, telur, penetasan";
            btnCardProduksi.UseVisualStyleBackColor = false;
            btnCardProduksi.Click += btnProduksi_Click;
            // 
            // btnCardPerawatan
            // 
            btnCardPerawatan.BackColor = Color.White;
            btnCardPerawatan.Cursor = Cursors.Hand;
            btnCardPerawatan.FlatAppearance.BorderColor = Color.FromArgb(143, 175, 145);
            btnCardPerawatan.FlatStyle = FlatStyle.Flat;
            btnCardPerawatan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCardPerawatan.ForeColor = Color.FromArgb(53, 92, 69);
            btnCardPerawatan.Location = new Point(667, 167);
            btnCardPerawatan.Margin = new Padding(0, 0, 16, 16);
            btnCardPerawatan.Name = "btnCardPerawatan";
            btnCardPerawatan.Size = new Size(275, 110);
            btnCardPerawatan.TabIndex = 3;
            btnCardPerawatan.Text = "Perawatan\nCatat aktivitas perawatan";
            btnCardPerawatan.UseVisualStyleBackColor = false;
            btnCardPerawatan.Click += btnPerawatan_Click;
            // 
            // btnCardRekomendasi
            // 
            btnCardRekomendasi.BackColor = Color.FromArgb(143, 175, 145);
            btnCardRekomendasi.Cursor = Cursors.Hand;
            btnCardRekomendasi.FlatAppearance.BorderSize = 0;
            btnCardRekomendasi.FlatStyle = FlatStyle.Flat;
            btnCardRekomendasi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCardRekomendasi.ForeColor = Color.White;
            btnCardRekomendasi.Location = new Point(348, 309);
            btnCardRekomendasi.Margin = new Padding(0, 0, 16, 16);
            btnCardRekomendasi.Name = "btnCardRekomendasi";
            btnCardRekomendasi.Size = new Size(275, 110);
            btnCardRekomendasi.TabIndex = 4;
            btnCardRekomendasi.Text = "Rekomendasi\nLihat hasil rekomendasi";
            btnCardRekomendasi.UseVisualStyleBackColor = false;
            btnCardRekomendasi.Click += btnRekomendasi_Click;
            // 
            // lblFeatureTitle
            // 
            lblFeatureTitle.AutoSize = true;
            lblFeatureTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFeatureTitle.ForeColor = Color.FromArgb(53, 92, 69);
            lblFeatureTitle.Location = new Point(4, 134);
            lblFeatureTitle.Name = "lblFeatureTitle";
            lblFeatureTitle.Size = new Size(167, 25);
            lblFeatureTitle.TabIndex = 2;
            lblFeatureTitle.Text = "Akses fitur utama";
            // 
            // lblDeskripsi
            // 
            lblDeskripsi.AutoSize = true;
            lblDeskripsi.Font = new Font("Segoe UI", 11F);
            lblDeskripsi.ForeColor = Color.FromArgb(53, 92, 69);
            lblDeskripsi.Location = new Point(4, 58);
            lblDeskripsi.Name = "lblDeskripsi";
            lblDeskripsi.Size = new Size(374, 20);
            lblDeskripsi.TabIndex = 1;
            lblDeskripsi.Text = "Sistem Informasi Manajemen Peternakan Burung Kenari";
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(53, 92, 69);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(257, 45);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Selamat Datang";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 237);
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Si Mewah";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblBrandDescription;
        private Button btnDashboard;
        private Button btnBurung;
        private Button btnKandang;
        private Button btnProduksi;
        private Button btnPerawatan;
        private Button btnRekomendasi;
        private Button btnKeluar;
        private Panel pnlMain;
        private Panel pnlDashboard;
        private Button btnCardBurung;
        private Button btnCardKandang;
        private Button btnCardProduksi;
        private Button btnCardPerawatan;
        private Button btnCardRekomendasi;
        private Label lblFeatureTitle;
        private Label lblDeskripsi;
        private Label lblJudul;
    }
}
