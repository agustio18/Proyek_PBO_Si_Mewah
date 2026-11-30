
using System;
using System.Collections.Generic;
using System.Linq;
using SiMewah.Models;
using SiMewah.Repositories;

namespace SiMewah.Controllers
{
    public class PerkawinanController
    {
        private readonly IRepository<Perkawinan> _repository;
        private readonly IRepository<Burung>? _burungRepository;
        private readonly IRepository<Telur>? _telurRepository;

        // Constructor untuk kebutuhan pengambilan data
        public PerkawinanController(
            IRepository<Perkawinan> repository)
        {
            _repository = repository;
        }

        // Constructor untuk operasi tambah dan ubah
        public PerkawinanController(
            IRepository<Perkawinan> repository,
            IRepository<Burung> burungRepository,
            IRepository<Telur> telurRepository)
        {
            _repository = repository;
            _burungRepository = burungRepository;
            _telurRepository = telurRepository;
        }

        // Menambahkan data perkawinan
        public void Tambah(Perkawinan data)
        {
            ValidasiDasar(data);
            PastikanRepositoryTersedia();

            Burung? jantan = _burungRepository!.GetById(
                data.IdBurungJantan
            );

            Burung? betina = _burungRepository.GetById(
                data.IdBurungBetina
            );

            // Memeriksa keberadaan dan kelayakan kedua burung
            ValidasiBurung(jantan, betina, true);

            _repository.Tambah(data);
        }

        // Mengubah data perkawinan
        public void Ubah(Perkawinan data)
        {
            ValidasiDasar(data);
            PastikanRepositoryTersedia();

            if (data.IdPerkawinan == Guid.Empty)
            {
                throw new ArgumentException(
                    "ID perkawinan tidak valid."
                );
            }

            Perkawinan? dataLama = _repository.GetById(
                data.IdPerkawinan
            );

            if (dataLama == null)
            {
                throw new ArgumentException(
                    "Data perkawinan tidak ditemukan."
                );
            }

            // Memeriksa apakah pasangan burung berubah
            bool pasanganBerubah =
                data.IdBurungJantan != dataLama.IdBurungJantan ||
                data.IdBurungBetina != dataLama.IdBurungBetina;

            List<Telur> daftarTelur = _telurRepository!.GetAll();

            // Mengambil seluruh kelompok telur yang
            // berasal dari perkawinan tersebut
            List<Telur> telurTerkait = daftarTelur
                .Where(t => t.IdPerkawinan == data.IdPerkawinan)
                .ToList();

            // Pasangan tidak boleh diganti jika sudah memiliki telur
            if (pasanganBerubah && telurTerkait.Count > 0)
            {
                throw new ArgumentException(
                    "Pasangan burung tidak dapat diganti karena perkawinan ini sudah memiliki catatan telur."
                );
            }

            Burung? jantan = _burungRepository!.GetById(
                data.IdBurungJantan
            );

            Burung? betina = _burungRepository.GetById(
                data.IdBurungBetina
            );

            // Jika pasangan tetap, status aktif tidak diwajibkan
            // karena data tersebut merupakan riwayat lama.
            // Jika pasangan berubah, kedua burung harus aktif
            // dan memiliki jenis kelamin yang benar.
            ValidasiBurung(
                jantan,
                betina,
                pasanganBerubah
            );

            // Tanggal perkawinan tidak boleh melewati
            // tanggal pencatatan telur yang sudah terkait.
            bool tanggalTidakValid = telurTerkait.Any(
                t => data.TanggalPerkawinan > t.TanggalTelur
            );

            if (tanggalTidakValid)
            {
                throw new ArgumentException(
                    "Tanggal perkawinan tidak boleh lebih akhir daripada tanggal pencatatan telur yang terkait."
                );
            }

            _repository.Ubah(data);
        }

        // Mengambil data berdasarkan ID
        public Perkawinan? GetById(Guid id)
        {
            return _repository.GetById(id);
        }

        // Mengambil seluruh data perkawinan
        public List<Perkawinan> GetAll()
        {
            return _repository.GetAll();
        }

        // Memastikan repository pendukung tersedia
        private void PastikanRepositoryTersedia()
        {
            if (_burungRepository == null ||
                _telurRepository == null)
            {
                throw new InvalidOperationException(
                    "Repository burung dan telur harus tersedia untuk operasi tambah dan ubah perkawinan."
                );
            }
        }

        // Validasi data dasar
        private void ValidasiDasar(Perkawinan data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(
                    nameof(data),
                    "Data perkawinan tidak boleh kosong."
                );
            }

            if (data.TanggalPerkawinan == default)
            {
                throw new ArgumentException(
                    "Tanggal perkawinan harus diisi."
                );
            }

            if (data.IdBurungJantan == Guid.Empty ||
                data.IdBurungBetina == Guid.Empty)
            {
                throw new ArgumentException(
                    "Burung jantan dan betina harus dipilih."
                );
            }

            if (data.IdBurungJantan == data.IdBurungBetina)
            {
                throw new ArgumentException(
                    "Burung jantan dan betina tidak boleh sama."
                );
            }
        }

        // Validasi kedua burung
        private void ValidasiBurung(
            Burung? jantan,
            Burung? betina,
            bool harusAktif)
        {
            if (jantan == null)
            {
                throw new ArgumentException(
                    "Data burung jantan tidak ditemukan."
                );
            }

            if (betina == null)
            {
                throw new ArgumentException(
                    "Data burung betina tidak ditemukan."
                );
            }

            if (harusAktif)
            {
                if (!string.Equals(
                    jantan.JenisKelamin,
                    "jantan",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Burung pertama harus berjenis kelamin jantan."
                    );
                }

                if (!string.Equals(
                    betina.JenisKelamin,
                    "betina",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Burung kedua harus berjenis kelamin betina."
                    );
                }

                if (!string.Equals(
                    jantan.Status,
                    "aktif",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Burung jantan tidak berstatus aktif."
                    );
                }

                if (!string.Equals(
                    betina.Status,
                    "aktif",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Burung betina tidak berstatus aktif."
                    );
                }
            }
        }
    }
}
