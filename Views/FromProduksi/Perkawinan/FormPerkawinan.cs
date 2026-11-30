
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using SiMewah.Controllers;
using SiMewah.Repositories;

using ModelBurung = SiMewah.Models.Burung;
using ModelKandang = SiMewah.Models.Kandang;

namespace SiMewah.Views.Produksi.Perkawinan
{
    public partial class FormPerkawinan : Form
    {
        private readonly BurungController _burungController;

        private Guid? _idBurungJantan;
        private Guid? _idBurungBetina;

        public DateTime TanggalPerkawinan
        {
            get { return dtp_tanggal.Value.Date; }
        }

        public Guid IdBurungJantan
        {
            get { return _idBurungJantan ?? Guid.Empty; }
        }

        public Guid IdBurungBetina
        {
            get { return _idBurungBetina ?? Guid.Empty; }
        }

        public string BurungJantan
        {
            get { return cmb_jantan.Text; }
        }

        public string BurungBetina
        {
            get { return cmb_betina.Text; }
        }

        // Constructor untuk menambahkan data
        public FormPerkawinan()
            : this(null, null, false)
        {
        }

        // Constructor untuk mengubah data
        public FormPerkawinan(
            DateTime tanggal,
            Guid idJantan,
            Guid idBetina)
            : this(idJantan, idBetina, true)
        {
            dtp_tanggal.Value = tanggal;

            lbl_judul.Text = "Ubah Data Perkawinan";
            Text = "Ubah Data Perkawinan";
        }

        // Constructor utama
        private FormPerkawinan(
            Guid? idJantanSaatIni,
            Guid? idBetinaSaatIni,
            bool modeEdit)
        {
            InitializeComponent();

            IRepository<ModelBurung> burungRepository =
                new BurungRepository();

            IRepository<ModelKandang> kandangRepository =
                new KandangRepository();

            _burungController = new BurungController(
                burungRepository,
                kandangRepository
            );

            btn_simpan.Click += btn_simpan_Click;
            btn_batal.Click += btn_batal_Click;

            cmb_jantan.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmb_betina.DropDownStyle =
                ComboBoxStyle.DropDownList;

            StartPosition = FormStartPosition.CenterParent;

            MuatDataBurung(
                idJantanSaatIni,
                idBetinaSaatIni,
                modeEdit
            );
        }

        // Memuat data burung ke ComboBox
        private void MuatDataBurung(
            Guid? idJantanSaatIni,
            Guid? idBetinaSaatIni,
            bool modeEdit)
        {
            try
            {
                List<ModelBurung> daftarBurung =
                    _burungController.GetAll();

                // Burung jantan:
                // tampilkan burung aktif dan burung jantan lama
                // yang sedang digunakan dalam proses edit.
                var daftarJantan = daftarBurung
                    .Where(b =>
                        (b.Status == "aktif" &&
                         b.JenisKelamin == "jantan")
                        ||
                        (idJantanSaatIni.HasValue &&
                         b.IdBurung == idJantanSaatIni.Value)
                    )
                    .ToList();

                // Burung betina:
                // tampilkan burung aktif dan burung betina lama
                // yang sedang digunakan dalam proses edit.
                var daftarBetina = daftarBurung
                    .Where(b =>
                        (b.Status == "aktif" &&
                         b.JenisKelamin == "betina")
                        ||
                        (idBetinaSaatIni.HasValue &&
                         b.IdBurung == idBetinaSaatIni.Value)
                    )
                    .ToList();

                cmb_jantan.DataSource = null;
                cmb_jantan.DisplayMember = "KodeBurung";
                cmb_jantan.ValueMember = "IdBurung";
                cmb_jantan.DataSource = daftarJantan;

                cmb_betina.DataSource = null;
                cmb_betina.DisplayMember = "KodeBurung";
                cmb_betina.ValueMember = "IdBurung";
                cmb_betina.DataSource = daftarBetina;

                // Mengembalikan pilihan pasangan lama
                // ketika form digunakan untuk edit.
                if (idJantanSaatIni.HasValue)
                {
                    cmb_jantan.SelectedValue = idJantanSaatIni.Value;
                }

                if (idBetinaSaatIni.HasValue)
                {
                    cmb_betina.SelectedValue = idBetinaSaatIni.Value;
                }

                bool pilihanTersedia =
                    cmb_jantan.SelectedValue is Guid &&
                    cmb_betina.SelectedValue is Guid;

                bool dataTersedia =
                    daftarJantan.Count > 0 &&
                    daftarBetina.Count > 0;

                btn_simpan.Enabled =
                    dataTersedia && pilihanTersedia;

                if (!dataTersedia)
                {
                    MessageBox.Show(
                        "Data burung jantan atau betina belum tersedia.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else if (modeEdit && !pilihanTersedia)
                {
                    MessageBox.Show(
                        "Pasangan burung lama tidak ditemukan. " +
                        "Data perkawinan tidak dapat diubah.",
                        "Kesalahan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                btn_simpan.Enabled = false;

                MessageBox.Show(
                    "Gagal memuat data burung: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tombol Simpan
        private void btn_simpan_Click(object? sender, EventArgs e)
        {
            if (cmb_jantan.SelectedValue is not Guid idJantan ||
                cmb_betina.SelectedValue is not Guid idBetina)
            {
                MessageBox.Show(
                    "Burung jantan dan betina harus dipilih.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (idJantan == idBetina)
            {
                MessageBox.Show(
                    "Burung jantan dan betina tidak boleh sama.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            _idBurungJantan = idJantan;
            _idBurungBetina = idBetina;

            DialogResult = DialogResult.OK;
            Close();
        }

        // Tombol Batal
        private void btn_batal_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
