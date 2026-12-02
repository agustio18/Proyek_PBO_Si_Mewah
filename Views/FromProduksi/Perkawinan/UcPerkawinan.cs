
using System;
using System.Collections.Generic;
using System.Windows.Forms;

using SiMewah.Controllers;
using SiMewah.Repositories;

using ModelBurung = SiMewah.Models.Burung;
using ModelKandang = SiMewah.Models.Kandang;
using ModelPerkawinan = SiMewah.Models.Perkawinan;
using ModelTelur = SiMewah.Models.Telur;

namespace SiMewah.Views.Produksi.Perkawinan
{
    public partial class UcPerkawinan : UserControl
    {
        private readonly PerkawinanController _controller;
        private readonly BurungController _burungController;

        private readonly Dictionary<Guid, string> _kodeBurung = new();

        public UcPerkawinan()
        {
            InitializeComponent();

            IRepository<ModelPerkawinan> perkawinanRepository =
                new PerkawinanRepository();

            IRepository<ModelBurung> burungRepository =
                new BurungRepository();

            IRepository<ModelKandang> kandangRepository =
                new KandangRepository();

            IRepository<ModelTelur> telurRepository =
                new TelurRepository();

            // Controller perkawinan menggunakan repository
            // burung dan telur untuk melakukan validasi.
            _controller = new PerkawinanController(
                perkawinanRepository,
                burungRepository,
                telurRepository
            );

            _burungController = new BurungController(
                burungRepository,
                kandangRepository
            );

            btn_tambah_perkawinan.Click +=
                btn_tambah_perkawinan_Click;

            btn_ubah.Click += btn_ubah_Click;

            btn_pencarian.Click += btn_pencarian_Click;

            MuatDataBurung();
            MuatDataPerkawinan();
        }

        // Memuat kode burung untuk kebutuhan tampilan
        private void MuatDataBurung()
        {
            try
            {
                _kodeBurung.Clear();

                List<ModelBurung> daftarBurung =
                    _burungController.GetAll();

                foreach (ModelBurung burung in daftarBurung)
                {
                    _kodeBurung[burung.IdBurung] =
                        burung.KodeBurung;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data burung: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Memuat data perkawinan ke DataGridView
        private void MuatDataPerkawinan()
        {
            try
            {
                dg_perkawinan.Rows.Clear();

                List<ModelPerkawinan> daftar =
                    _controller.GetAll();

                foreach (ModelPerkawinan data in daftar)
                {
                    string kodeJantan =
                        _kodeBurung.TryGetValue(
                            data.IdBurungJantan,
                            out string? jantan
                        )
                        ? jantan
                        : "Tidak ditemukan";

                    string kodeBetina =
                        _kodeBurung.TryGetValue(
                            data.IdBurungBetina,
                            out string? betina
                        )
                        ? betina
                        : "Tidak ditemukan";

                    dg_perkawinan.Rows.Add(
                        data.TanggalPerkawinan.ToDateTime(
                            TimeOnly.MinValue
                        ),
                        data.IdPerkawinan,
                        kodeJantan,
                        kodeBetina,
                        data.IdBurungJantan,
                        data.IdBurungBetina
                    );
                }

                // Mengembalikan tampilan semua data
                tb_pencarian.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data perkawinan: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tombol Tambah
        private void btn_tambah_perkawinan_Click(
            object? sender,
            EventArgs e)
        {
            using (FormPerkawinan form = new FormPerkawinan())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ModelPerkawinan data = new ModelPerkawinan(
                            DateOnly.FromDateTime(
                                form.TanggalPerkawinan
                            ),
                            form.IdBurungJantan,
                            form.IdBurungBetina
                        );

                        _controller.Tambah(data);

                        MuatDataBurung();
                        MuatDataPerkawinan();

                        MessageBox.Show(
                            "Data perkawinan berhasil disimpan.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Gagal menyimpan data perkawinan: " +
                            ex.Message,
                            "Kesalahan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // Tombol Ubah
        private void btn_ubah_Click(
            object? sender,
            EventArgs e)
        {
            if (dg_perkawinan.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Pilih data yang ingin diubah.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                DataGridViewRow baris =
                    dg_perkawinan.SelectedRows[0];

                string nilaiId = Convert.ToString(
                    baris.Cells["col_id"].Value
                ) ?? "";

                if (!Guid.TryParse(
                    nilaiId,
                    out Guid idPerkawinan))
                {
                    MessageBox.Show(
                        "ID perkawinan tidak valid.",
                        "Kesalahan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                // Mengambil data terbaru dari database
                ModelPerkawinan? dataLama =
                    _controller.GetById(idPerkawinan);

                if (dataLama == null)
                {
                    MessageBox.Show(
                        "Data perkawinan tidak ditemukan.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    MuatDataBurung();
                    MuatDataPerkawinan();

                    return;
                }

                DateTime tanggal = dataLama.TanggalPerkawinan
                    .ToDateTime(TimeOnly.MinValue);

                using (FormPerkawinan form = new FormPerkawinan(
                    tanggal,
                    dataLama.IdBurungJantan,
                    dataLama.IdBurungBetina
                ))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        ModelPerkawinan dataBaru =
                            new ModelPerkawinan(
                                dataLama.IdPerkawinan,
                                DateOnly.FromDateTime(
                                    form.TanggalPerkawinan
                                ),
                                form.IdBurungJantan,
                                form.IdBurungBetina
                            );

                        _controller.Ubah(dataBaru);

                        MuatDataBurung();
                        MuatDataPerkawinan();

                        MessageBox.Show(
                            "Data perkawinan berhasil diubah.",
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
                    "Gagal mengubah data perkawinan: " +
                    ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Event Load
        private void UcPerkawinan_Load(
            object? sender,
            EventArgs e)
        {
        }

        // Tombol Pencarian
        private void btn_pencarian_Click(
            object? sender,
            EventArgs e)
        {
            string kataKunci = tb_pencarian.Text.Trim();

            foreach (DataGridViewRow baris in dg_perkawinan.Rows)
            {
                if (baris.IsNewRow)
                    continue;

                string tanggal = "";

                if (baris.Cells["col_tanggal"].Value is DateTime nilaiTanggal)
                {
                    tanggal = nilaiTanggal.ToString("dd/MM/yyyy");
                }

                string jantan = Convert.ToString(
                    baris.Cells["col_jantan"].Value
                ) ?? "";

                string betina = Convert.ToString(
                    baris.Cells["col_betina"].Value
                ) ?? "";

                bool cocok =
                    kataKunci.Length == 0 ||
                    tanggal.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    ) ||
                    jantan.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    ) ||
                    betina.Contains(
                        kataKunci,
                        StringComparison.OrdinalIgnoreCase
                    );

                baris.Visible = cocok;
            }
        }
    }
}
