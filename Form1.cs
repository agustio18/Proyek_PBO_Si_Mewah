using SiMewah.Views.FormProduksi;
using SiMewah.Views.Burung;
using SiMewah.Views.Kandang;
using SiMewah.Views.Perawatan;
using SiMewah.Views.Rekomendasi;

namespace SiMewah
{
    public partial class Form1 : Form
    {
        private Button? _menuAktif;
        private Control? _halamanAktif;

        public Form1()
        {
            InitializeComponent();
            TerapkanLatarDashboard();
            TandaiMenuAktif(btnDashboard);
        }

        private void TerapkanLatarDashboard()
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                "background_simewah_sage_cream.png");

            if (!File.Exists(path))
            {
                return;
            }

            pnlDashboard.BackgroundImage = Image.FromFile(path);
            pnlDashboard.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            TampilkanDashboard();
        }

        private void btnBurung_Click(object? sender, EventArgs e)
        {
            TampilkanFitur(new UcBurung(), btnBurung);
        }

        private void btnKandang_Click(object? sender, EventArgs e)
        {
            TampilkanFitur(new UcKandang(), btnKandang);
        }

        private void btnProduksi_Click(object? sender, EventArgs e)
        {
            FormProduksi produksi = new FormProduksi();
            produksi.KembaliDiminta += (_, _) => TampilkanDashboard();
            TampilkanFitur(produksi, btnProduksi);
        }

        private void btnPerawatan_Click(object? sender, EventArgs e)
        {
            TampilkanFitur(new UcPerawatan(), btnPerawatan);
        }

        private void btnRekomendasi_Click(object? sender, EventArgs e)
        {
            TampilkanFitur(new UcRekomendasi(), btnRekomendasi);
        }

        private void btnKeluar_Click(object? sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show(
                "Keluar dari aplikasi Si Mewah?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                Close();
            }
        }

        private void TampilkanDashboard()
        {
            TutupHalamanAktif();

            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            TandaiMenuAktif(btnDashboard);
        }

        private void TampilkanFitur(Control halaman, Button menu)
        {
            TutupHalamanAktif();

            if (halaman is Form form)
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
            }

            halaman.Dock = DockStyle.Fill;

            pnlDashboard.Visible = false;

            pnlMain.Controls.Add(halaman);
            halaman.Show();
            halaman.BringToFront();

            _halamanAktif = halaman;
            TandaiMenuAktif(menu);
        }

        private void TutupHalamanAktif()
        {
            if (_halamanAktif == null)
            {
                return;
            }

            pnlMain.Controls.Remove(_halamanAktif);
            _halamanAktif.Dispose();
            _halamanAktif = null;
        }

        private void TandaiMenuAktif(Button menu)
        {
            Button[] daftarMenu =
            {
                btnDashboard,
                btnBurung,
                btnKandang,
                btnProduksi,
                btnPerawatan,
                btnRekomendasi
            };

            foreach (Button tombol in daftarMenu)
            {
                tombol.BackColor = Color.FromArgb(53, 92, 69);
                tombol.ForeColor = Color.White;
            }

            menu.BackColor = Color.White;
            menu.ForeColor = Color.FromArgb(53, 92, 69);
            _menuAktif = menu;
        }

        private void flowCards_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlDashboard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
