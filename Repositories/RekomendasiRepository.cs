using System;
using System.Collections.Generic;
using Npgsql;
using SiMewah.Data;
using SiMewah.Models;

namespace SiMewah.Repositories
{
    public class RekomendasiRepository
    {
        public List<KeyValuePair<Guid, string>> GetDaftarBurungBetina()
        {
            var list = new List<KeyValuePair<Guid, string>>();

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_burung, kode_burung
                    FROM burung
                    WHERE LOWER(jenis_kelamin) = 'betina'
                      AND LOWER(status) = 'aktif'
                    ORDER BY kode_burung ASC;";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new KeyValuePair<Guid, string>(
                            reader.GetGuid(0),
                            reader.GetString(1)
                        ));
                    }
                }
            }
            return list;
        }

        public DataEvaluasiBurung GetDataEvaluasi(Guid idBurung)
        {
            var eval = new DataEvaluasiBurung { IdBurung = idBurung };

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                // 1. LEFT JOIN agar siklus & telur tetap terhitung meski belum ada data penetasan
                string sqlBreeding = @"
                    SELECT
                        COUNT(DISTINCT pk.id_perkawinan) AS total_siklus,
                        COALESCE(SUM(t.jumlah_telur), 0) AS total_telur,
                        COALESCE(SUM(p.jumlah_menetas), 0) AS total_menetas
                    FROM perkawinan pk
                    LEFT JOIN telur t ON pk.id_perkawinan = t.id_perkawinan
                    LEFT JOIN penetasan p ON t.id_telur = p.id_telur
                    WHERE pk.id_burung_betina = @idBurung;";

                using (var cmd = new NpgsqlCommand(sqlBreeding, conn))
                {
                    cmd.Parameters.AddWithValue("@idBurung", idBurung);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            eval.TotalSiklus = Convert.ToInt32(reader["total_siklus"]);
                            eval.TotalTelur = Convert.ToInt32(reader["total_telur"]);
                            eval.TotalMenetas = Convert.ToInt32(reader["total_menetas"]);
                        }
                    }
                }

                // 2. Kebal huruf besar/kecil (ILIKE) & mengecualikan data perawatan yang dihapus (is_delete = FALSE)
                string sqlPerawatan = @"
                    SELECT
                        COUNT(*) FILTER (WHERE jenis_perawatan ILIKE '%vitamin%') AS total_vitamin,
                        COUNT(*) FILTER (WHERE jenis_perawatan ILIKE '%pakan%') AS total_pakan
                    FROM perawatan
                    WHERE id_burung = @idBurung
                      AND is_delete = FALSE;";

                using (var cmd = new NpgsqlCommand(sqlPerawatan, conn))
                {
                    cmd.Parameters.AddWithValue("@idBurung", idBurung);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            eval.JumlahVitaminBulanIni = Convert.ToInt32(reader["total_vitamin"]);
                            eval.JumlahPakanBulanIni = Convert.ToInt32(reader["total_pakan"]);
                        }
                    }
                }
            }

            return eval;
        }

        public void Tambah(Rekomendasi data)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO rekomendasi (
                        id_rekomendasi, tanggal_rekomendasi, hasil_rekomendasi, keterangan,
                        id_burung, id_perawatan, id_perkawinan, id_telur, id_penetasan
                    ) VALUES (
                        @id, @tanggal, @hasil, @keterangan,
                        @idBurung, @idPerawatan, @idPerkawinan, @idTelur, @idPenetasan
                    );";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", data.IdRekomendasi);
                    cmd.Parameters.AddWithValue("@tanggal", data.TanggalRekomendasi);
                    cmd.Parameters.AddWithValue("@hasil", data.HasilRekomendasi);
                    cmd.Parameters.AddWithValue("@keterangan", data.Keterangan);
                    cmd.Parameters.AddWithValue("@idBurung", data.IdBurung);
                    cmd.Parameters.AddWithValue("@idPerawatan", (object?)data.IdPerawatan ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idPerkawinan", (object?)data.IdPerkawinan ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idTelur", (object?)data.IdTelur ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idPenetasan", (object?)data.IdPenetasan ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Rekomendasi> GetByBurung(Guid idBurung)
        {
            var list = new List<Rekomendasi>();

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_rekomendasi, tanggal_rekomendasi, hasil_rekomendasi, keterangan, id_burung
                    FROM rekomendasi
                    WHERE id_burung = @idBurung
                    ORDER BY tanggal_rekomendasi DESC;";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idBurung", idBurung);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Rekomendasi
                            {
                                IdRekomendasi = reader.GetGuid(0),
                                TanggalRekomendasi = reader.GetDateTime(1),
                                HasilRekomendasi = reader.GetString(2),
                                Keterangan = reader.GetString(3),
                                IdBurung = reader.GetGuid(4)
                            });
                        }
                    }
                }
            }

            return list;
        }
    }
}