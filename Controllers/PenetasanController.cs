
using System;
using System.Collections.Generic;
using SiMewah.Models;
using SiMewah.Repositories;

namespace SiMewah.Controllers
{
    public class PenetasanController
    {
        private readonly IRepository<Penetasan> _repository;
        private readonly IRepository<Telur> _telurRepository;

        public PenetasanController(
            IRepository<Penetasan> repository,
            IRepository<Telur> telurRepository)
        {
            _repository = repository;
            _telurRepository = telurRepository;
        }

        // Menambahkan data penetasan
        public void Tambah(Penetasan data)
        {
            Validasi(data);

            Telur? telur = _telurRepository.GetById(data.IdTelur);

            if (telur == null)
            {
                throw new ArgumentException(
                    "Data telur tidak ditemukan."
                );
            }

            ValidasiTanggal(data, telur);

            // Satu kelompok telur hanya boleh memiliki
            // satu catatan penetasan.
            if (GetByIdTelur(data.IdTelur) != null)
            {
                throw new ArgumentException(
                    "Kelompok telur ini sudah memiliki catatan penetasan."
                );
            }

            ValidasiJumlah(data, telur);

            _repository.Tambah(data);
        }

        // Mengubah data penetasan
        public void Ubah(Penetasan data)
        {
            Validasi(data);

            if (data.IdPenetasan == Guid.Empty)
            {
                throw new ArgumentException(
                    "ID penetasan tidak valid."
                );
            }

            // Memeriksa apakah data penetasan benar-benar tersedia.
            Penetasan? dataLama = _repository.GetById(
                data.IdPenetasan
            );

            if (dataLama == null)
            {
                throw new ArgumentException(
                    "Data penetasan tidak ditemukan."
                );
            }

            // ID kelompok telur tidak boleh berubah
            // ketika proses edit.
            if (data.IdTelur != dataLama.IdTelur)
            {
                throw new ArgumentException(
                    "Kelompok telur pada data penetasan tidak boleh diganti."
                );
            }

            // Tanggal pencatatan juga tidak diubah melalui
            // proses edit yang tersedia saat ini.
            if (data.TanggalPencatatan != dataLama.TanggalPencatatan)
            {
                throw new ArgumentException(
                    "Tanggal pencatatan penetasan tidak boleh diubah."
                );
            }

            Telur? telur = _telurRepository.GetById(
                dataLama.IdTelur
            );

            if (telur == null)
            {
                throw new ArgumentException(
                    "Data telur yang berhubungan dengan penetasan tidak ditemukan."
                );
            }

            ValidasiTanggal(data, telur);

            ValidasiJumlah(data, telur);

            _repository.Ubah(data);
        }

        // Mengambil data berdasarkan ID penetasan
        public Penetasan? GetById(Guid id)
        {
            return _repository.GetById(id);
        }

        // Mengambil data penetasan berdasarkan ID telur
        public Penetasan? GetByIdTelur(Guid idTelur)
        {
            foreach (Penetasan data in _repository.GetAll())
            {
                if (data.IdTelur == idTelur)
                {
                    return data;
                }
            }

            return null;
        }

        // Mengambil seluruh data penetasan
        public List<Penetasan> GetAll()
        {
            return _repository.GetAll();
        }

        // Validasi data dasar
        private void Validasi(Penetasan data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(
                    nameof(data),
                    "Data penetasan tidak boleh kosong."
                );
            }

            if (data.TanggalPencatatan == default)
            {
                throw new ArgumentException(
                    "Tanggal pencatatan harus diisi."
                );
            }

            if (data.JumlahMenetas < 0 ||
                data.JumlahGagal < 0)
            {
                throw new ArgumentException(
                    "Jumlah menetas dan gagal tidak boleh negatif."
                );
            }

            if (data.IdTelur == Guid.Empty)
            {
                throw new ArgumentException(
                    "Data telur harus dipilih."
                );
            }
        }

        // Memastikan urutan tanggal produksi benar
        private void ValidasiTanggal(
            Penetasan data,
            Telur telur)
        {
            if (data.TanggalPencatatan < telur.TanggalTelur)
            {
                throw new ArgumentException(
                    "Tanggal penetasan tidak boleh lebih awal daripada tanggal pencatatan telur."
                );
            }
        }

        // Memastikan jumlah hasil penetasan tidak melebihi jumlah telur
        private void ValidasiJumlah(
            Penetasan data,
            Telur telur)
        {
            long totalHasil =
                (long)data.JumlahMenetas + data.JumlahGagal;

            if (totalHasil > telur.JumlahTelur)
            {
                throw new ArgumentException(
                    "Total telur menetas dan gagal tidak boleh melebihi jumlah telur."
                );
            }
        }
    }
}
