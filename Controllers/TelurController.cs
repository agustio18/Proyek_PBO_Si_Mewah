
using System;
using System.Collections.Generic;
using System.Linq;
using SiMewah.Models;
using SiMewah.Repositories;

namespace SiMewah.Controllers
{
    public class TelurController
    {
        private readonly IRepository<Telur> _repository;
        private readonly IRepository<Perkawinan>? _perkawinanRepository;
        private readonly IRepository<Penetasan>? _penetasanRepository;

        // Constructor untuk kebutuhan pengambilan data saja
        public TelurController(
            IRepository<Telur> repository)
        {
            _repository = repository;
        }

        // Constructor untuk operasi tambah dan ubah
        public TelurController(
            IRepository<Telur> repository,
            IRepository<Perkawinan> perkawinanRepository,
            IRepository<Penetasan> penetasanRepository)
        {
            _repository = repository;
            _perkawinanRepository = perkawinanRepository;
            _penetasanRepository = penetasanRepository;
        }

        // Menambahkan data telur
        public void Tambah(Telur data)
        {
            Validasi(data);
            PastikanRepositoryTersedia();

            Perkawinan? perkawinan =
                _perkawinanRepository!.GetById(data.IdPerkawinan);

            if (perkawinan == null)
            {
                throw new ArgumentException(
                    "Data perkawinan tidak ditemukan."
                );
            }

            ValidasiTanggal(data, perkawinan);

            _repository.Tambah(data);
        }

        // Mengubah data telur
        public void Ubah(Telur data)
        {
            Validasi(data);
            PastikanRepositoryTersedia();

            Telur? dataLama = _repository.GetById(data.IdTelur);

            if (dataLama == null)
            {
                throw new ArgumentException(
                    "Data telur tidak ditemukan."
                );
            }

            // Kelompok telur tidak boleh dipindahkan
            // ke perkawinan lain ketika proses edit.
            if (data.IdPerkawinan != dataLama.IdPerkawinan)
            {
                throw new ArgumentException(
                    "Data perkawinan pada kelompok telur tidak boleh diganti."
                );
            }

            // Tanggal pencatatan telur dipertahankan
            // agar riwayat produksi tidak berubah.
            if (data.TanggalTelur != dataLama.TanggalTelur)
            {
                throw new ArgumentException(
                    "Tanggal pencatatan telur tidak boleh diubah."
                );
            }

            Perkawinan? perkawinan =
                _perkawinanRepository!.GetById(dataLama.IdPerkawinan);

            if (perkawinan == null)
            {
                throw new ArgumentException(
                    "Data perkawinan yang berhubungan dengan telur tidak ditemukan."
                );
            }

            ValidasiTanggal(data, perkawinan);

            // Memastikan perubahan jumlah telur tidak
            // merusak catatan penetasan yang sudah ada.
            List<Penetasan> daftarPenetasan =
                _penetasanRepository!.GetAll();

            Penetasan? penetasan = daftarPenetasan.FirstOrDefault(
                p => p.IdTelur == data.IdTelur
            );

            if (penetasan != null)
            {
                long totalHasil =
                    (long)penetasan.JumlahMenetas +
                    penetasan.JumlahGagal;

                if (data.JumlahTelur < totalHasil)
                {
                    throw new ArgumentException(
                        "Jumlah telur baru tidak boleh lebih kecil daripada total telur menetas dan gagal."
                    );
                }
            }

            _repository.Ubah(data);
        }

        // Mengambil data berdasarkan ID telur
        public Telur? GetById(Guid id)
        {
            return _repository.GetById(id);
        }

        // Mengambil seluruh data telur
        public List<Telur> GetAll()
        {
            return _repository.GetAll();
        }

        // Memastikan repository pendukung sudah tersedia
        private void PastikanRepositoryTersedia()
        {
            if (_perkawinanRepository == null ||
                _penetasanRepository == null)
            {
                throw new InvalidOperationException(
                    "Repository perkawinan dan penetasan harus tersedia untuk operasi tambah dan ubah telur."
                );
            }
        }

        // Validasi data dasar
        private void Validasi(Telur data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(
                    nameof(data),
                    "Data telur tidak boleh kosong."
                );
            }

            if (data.IdTelur == Guid.Empty)
            {
                throw new ArgumentException(
                    "ID telur tidak valid."
                );
            }

            if (data.TanggalTelur == default)
            {
                throw new ArgumentException(
                    "Tanggal pencatatan telur harus diisi."
                );
            }

            if (data.JumlahTelur <= 0)
            {
                throw new ArgumentException(
                    "Jumlah telur harus lebih dari 0."
                );
            }

            if (data.IdPerkawinan == Guid.Empty)
            {
                throw new ArgumentException(
                    "Data perkawinan harus dipilih."
                );
            }
        }

        // Validasi hubungan tanggal perkawinan dan telur
        private void ValidasiTanggal(
            Telur data,
            Perkawinan perkawinan)
        {
            if (data.TanggalTelur < perkawinan.TanggalPerkawinan)
            {
                throw new ArgumentException(
                    "Tanggal pencatatan telur tidak boleh lebih awal daripada tanggal perkawinan."
                );
            }
        }
    }
}
