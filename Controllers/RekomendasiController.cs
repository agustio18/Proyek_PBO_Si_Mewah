using System;
using System.Collections.Generic;
using SiMewah.Models;
using SiMewah.Repositories;

namespace SiMewah.Controllers
{
    public class RekomendasiController
    {
        private readonly RekomendasiRepository _repository;

        public RekomendasiController()
        {
            _repository = new RekomendasiRepository();
        }

        public List<KeyValuePair<Guid, string>> GetDaftarBetina()
        {
            return _repository.GetDaftarBurungBetina();
        }

        public List<Rekomendasi> GetRiwayatRekomendasi(Guid idBurung)
        {
            return _repository.GetByBurung(idBurung);
        }

        public Rekomendasi AnalisisKelayakan(Guid idBurungBetina)
        {
            DataEvaluasiBurung eval = _repository.GetDataEvaluasi(idBurungBetina);
            var rek = new Rekomendasi { IdBurung = idBurungBetina };

            if (eval.TotalSiklus < 3)
            {
                rek.HasilRekomendasi = "Lakukan Perkawinan Lagi";
                rek.Keterangan = $"Data siklus baru {eval.TotalSiklus} kali. Dibutuhkan minimal 3 siklus penetasan untuk menilai kualitas indukan.";
            }
            else
            {
                double persen = eval.HitungPersentaseMenetas();
                bool vitaminStandar = eval.JumlahVitaminBulanIni >= 10; 

                if (persen <= 30.0)
                {
                    if (!vitaminStandar)
                    {
                        rek.HasilRekomendasi = "Tambahkan Vitamin Lagi";
                        rek.Keterangan = $"Daya tetas rendah ({persen:F1}%) dan pemberian vitamin masih kurang ({eval.JumlahVitaminBulanIni}x/30 hari, standar minimal 10x atau 3 hari sekali). Tambahkan vitamin terlebih dahulu.";
                    }
                    else
                    {
                        rek.HasilRekomendasi = "Tidak Layak Dijadikan Indukan, Sebaiknya Dijual Saja";
                        rek.Keterangan = $"Daya tetas tetap rendah ({persen:F1}%) meskipun pemberian vitamin sudah memenuhi standar ({eval.JumlahVitaminBulanIni}x/30 hari). Indukan tidak layak dipertahankan untuk perkawinan berikutnya.";
                    }
                }
                else if (persen <= 60.0)
                {
                    if (!vitaminStandar)
                    {
                        rek.HasilRekomendasi = "Tambahkan Vitamin Lagi";
                        rek.Keterangan = $"Daya tetas tergolong sedang ({persen:F1}%), namun pemberian vitamin masih kurang ({eval.JumlahVitaminBulanIni}x/30 hari). Tambahkan vitamin sesuai standar agar performa penetasan meningkat.";
                    }
                    else
                    {
                        rek.HasilRekomendasi = "Indukan Cadangan";
                        rek.Keterangan = $"Performa penetasan stabil di tingkat sedang ({persen:F1}%) dengan pemberian vitamin yang sudah standar ({eval.JumlahVitaminBulanIni}x/30 hari). Layak dipertahankan sebagai indukan cadangan sambil dipantau siklus berikutnya.";
                    }
                }

                else
                {
                    if (!vitaminStandar)
                    {
                        rek.HasilRekomendasi = "Tetapkan sebagai Indukan (Disarankan untuk memantau anakan)";
                        rek.Keterangan = $"Hasil produksi penetasan sudah sangat baik ({persen:F1}%), tetapi pemberian vitamin kurang ({eval.JumlahVitaminBulanIni}x/30 hari). Tetapkan sebagai indukan namun perlu dipantau terus kualitas dan kesehatan anakannya serta cukupi vitaminnya.";
                    }
                    else
                    {
                        rek.HasilRekomendasi = "Tetapkan sebagai Indukan";
                        rek.Keterangan = $"Indukan unggulan! Keberhasilan menetas mencapai {persen:F1}% dengan pemberian vitamin yang sudah standar ({eval.JumlahVitaminBulanIni}x/30 hari). Sangat layak ditetapkan sebagai indukan utama.";
                    }
                }
            }

            _repository.Tambah(rek);
            return rek;
        }
    }
}