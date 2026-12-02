
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using SiMewah.Controllers;
using SiMewah.Repositories;

using ModelBurung = SiMewah.Models.Burung;
using ModelKandang = SiMewah.Models.Kandang;
using ModelTelur = SiMewah.Models.Telur;

namespace SiMewah.Views.Produksi.Telur
{
    public partial class UcTelur : UserControl
    {
        private readonly TelurController _telurController;
        private readonly PerkawinanController _perkawinanController;
        private readonly BurungController _burungController;

        private Dictionary<Guid, string> _daftarPerkawinan = new();

        public UcTelur()
        {
            InitializeComponent();

            // Repository telur
            IRepository<ModelTelur> telurRepository =
                new TelurRepository();

            // Repository perkawinan
            IRepository<SiMewah.Models.Perkawinan> perkawinanRepository =
                new PerkawinanRepository();

            // Repository penetasan
            IRepository<SiMewah.Models.Penetasan> penetasanRepository =
                new PenetasanRepository();

            // Controller telur dengan seluruh dependency
            _telurController = new TelurController(
                telurRepository,
                perkawinanRepository,
                penetasanRepository
            );

            _perkawinanController = new PerkawinanController(
                perkawinanRepository
            );

            IRepository<ModelBurung> burungRepository =
                new BurungRepository();

            IRepository<ModelKandang> kandangRepository =
                new KandangRepository();

            _burungController = new BurungController(
                burungRepository,
                kandangRepository
            );

            btnTambah.Click += btnTambah_Click;
            btnUbah.Click += btnUbah_Click;
            btnCari.Click += btnCari_Click;

            MuatDataTelur();
        }

        // Memuat data perkawinan untuk keterangan di tabel
        private void MuatDataPerkawinan()
        {
            _daftarPerkawinan.Clear();

            var daftarPerkawinan = _perkawinanController.GetAll();
            var daftarBurung = _burungController.GetAll();

            foreach (var perkawinan in daftarPerkawinan)
            {
                string jantan = daftarBurung
                    .FirstOrDefault(
                        b => b.IdBurung == perkawinan.IdBurungJantan
                    )
                    ?.KodeBurung ?? "Tidak ditemukan";

                string betina = daftarBurung
                    .FirstOrDefault(
                        b => b.IdBurung == perkawinan.IdBurungBetina
                    )
                    ?.KodeBurung ?? "Tidak ditemukan";

                string keterangan =
                    $"{perkawinan.TanggalPerkawinan:dd/MM/yyyy} | " +
                    $"{jantan} - {betina}";

                _daftarPerkawinan[perkawinan.IdPerkawinan] =
                    keterangan;
            }
        }

        // Memuat data telur ke DataGridView
        private void MuatDataTelur()
        {
            try
            {
                MuatDataPerkawinan();

                dgvTelur.Rows.Clear();

                var daftarTelur = _telurController.GetAll();

                foreach (var telur in daftarTelur)
                {
                    string perkawinan;

                    if (!_daftarPerkawinan.TryGetValue(
                        telur.IdPerkawinan,
                        out string? keterangan))
                    {
                        perkawinan = "Tidak ditemukan";
                    }
                    else
                    {
                        perkawinan = keterangan;
                    }

                    dgvTelur.Rows.Add(
                        telur.TanggalTelur.ToDateTime(
                            TimeOnly.MinValue
                        ),
                        telur.JumlahTelur,
                        perkawinan,
                        telur.IdTelur
                    );
                }

                // Memastikan seluruh data kembali ditampilkan
                // setelah tabel dimuat ulang.
                txtPencarian.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data telur: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tombol Tambah
        private void btnTambah_Click(object? sender, EventArgs e)
        {
            using (FormTelur form = new FormTelur())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ModelTelur data = new ModelTelur(
                            DateOnly.FromDateTime(form.TanggalTelur),
                            form.JumlahTelur,
                            form.IdPerkawinan
                        );

                        _telurController.Tambah(data);

                        MuatDataTelur();

                        MessageBox.Show(
                            "Data telur berhasil ditambahkan.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Gagal menambahkan data telur: " + ex.Message,
                            "Kesalahan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // Tombol Ubah
        private void btnUbah_Click(object? sender, EventArgs e)
        {
            if (dgvTelur.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Pilih data telur yang ingin diubah.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                string nilaiId = Convert.ToString(
                    dgvTelur.SelectedRows[0]
                        .Cells["colId"].Value
                ) ?? "";

                if (!Guid.TryParse(nilaiId, out Guid idTelur))
                {
                    MessageBox.Show(
                        "ID data telur tidak valid.",
                        "Kesalahan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                // Mengambil data lama dari database
                ModelTelur? dataLama =
                    _telurController.GetById(idTelur);

                if (dataLama == null)
                {
                    MessageBox.Show(
                        "Data telur tidak ditemukan.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    MuatDataTelur();
                    return;
                }

                using (FormTelur form = new FormTelur(
                    dataLama.TanggalTelur.ToDateTime(
                        TimeOnly.MinValue
                    ),
                    dataLama.JumlahTelur,
                    dataLama.IdPerkawinan
                ))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        ModelTelur dataBaru = new ModelTelur(
                            dataLama.IdTelur,
                            dataLama.TanggalTelur,
                            form.JumlahTelur,
                            dataLama.IdPerkawinan
                        );

                        _telurController.Ubah(dataBaru);

                        MuatDataTelur();

                        MessageBox.Show(
                            "Data telur berhasil diubah.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengubah data telur: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tombol Cari
        private void btnCari_Click(object? sender, EventArgs e)
        {
            string kataKunci = txtPencarian.Text.Trim();

            foreach (DataGridViewRow row in dgvTelur.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string tanggal =
                    Convert.ToString(
                        row.Cells["colTanggal"].Value
                    ) ?? "";

                string jumlah =
                    Convert.ToString(
                        row.Cells["colJumlah"].Value
                    ) ?? "";

                string perkawinan =
                    Convert.ToString(
                        row.Cells["colPerkawinan"].Value
                    ) ?? "";

                bool cocok =
                    tanggal.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    jumlah.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    perkawinan.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    );

                row.Visible = cocok;
            }
        }
    }
}
