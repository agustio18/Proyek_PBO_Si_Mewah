
using System;
using System.Collections.Generic;
using Npgsql;
using SiMewah.Data;
using SiMewah.Models;

namespace SiMewah.Repositories
{
    public class PenetasanRepository : IRepository<Penetasan>
    {
        // Menambahkan data penetasan
        public void Tambah(Penetasan data)
        {
            ArgumentNullException.ThrowIfNull(data);

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO penetasan
                (
                    id_penetasan,
                    tanggal_pencatatan,
                    jumlah_menetas,
                    jumlah_gagal,
                    id_telur
                )
                VALUES
                (
                    @id,
                    @tanggal,
                    @menetas,
                    @gagal,
                    @telur
                )";

            using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", data.IdPenetasan);
            command.Parameters.AddWithValue("@tanggal", data.TanggalPencatatan);
            command.Parameters.AddWithValue("@menetas", data.JumlahMenetas);
            command.Parameters.AddWithValue("@gagal", data.JumlahGagal);
            command.Parameters.AddWithValue("@telur", data.IdTelur);

            int barisTerpengaruh = command.ExecuteNonQuery();

            if (barisTerpengaruh != 1)
            {
                throw new InvalidOperationException(
                    "Data penetasan gagal ditambahkan."
                );
            }
        }

        // Mengubah data penetasan
        public void Ubah(Penetasan data)
        {
            ArgumentNullException.ThrowIfNull(data);

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE penetasan
                SET
                    jumlah_menetas = @menetas,
                    jumlah_gagal = @gagal
                WHERE id_penetasan = @id";

            using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", data.IdPenetasan);
            command.Parameters.AddWithValue("@menetas", data.JumlahMenetas);
            command.Parameters.AddWithValue("@gagal", data.JumlahGagal);

            int barisTerpengaruh = command.ExecuteNonQuery();

            if (barisTerpengaruh != 1)
            {
                throw new InvalidOperationException(
                    "Data penetasan tidak ditemukan atau gagal diperbarui."
                );
            }
        }

        // Mengambil data berdasarkan ID penetasan
        public Penetasan? GetById(Guid id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT
                    id_penetasan,
                    tanggal_pencatatan,
                    jumlah_menetas,
                    jumlah_gagal,
                    id_telur
                FROM penetasan
                WHERE id_penetasan = @id";

            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Penetasan(
                    reader.GetGuid(0),
                    reader.GetFieldValue<DateOnly>(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.GetGuid(4)
                );
            }

            return null;
        }

        // Mengambil data berdasarkan ID kelompok telur
        public Penetasan? GetByIdTelur(Guid idTelur)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT
                    id_penetasan,
                    tanggal_pencatatan,
                    jumlah_menetas,
                    jumlah_gagal,
                    id_telur
                FROM penetasan
                WHERE id_telur = @idTelur";

            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@idTelur", idTelur);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Penetasan(
                    reader.GetGuid(0),
                    reader.GetFieldValue<DateOnly>(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.GetGuid(4)
                );
            }

            return null;
        }

        // Mengambil seluruh data penetasan
        public List<Penetasan> GetAll()
        {
            List<Penetasan> daftar = new List<Penetasan>();

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT
                    id_penetasan,
                    tanggal_pencatatan,
                    jumlah_menetas,
                    jumlah_gagal,
                    id_telur
                FROM penetasan
                ORDER BY tanggal_pencatatan DESC";

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Penetasan data = new Penetasan(
                    reader.GetGuid(0),
                    reader.GetFieldValue<DateOnly>(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.GetGuid(4)
                );

                daftar.Add(data);
            }

            return daftar;
        }
    }
}
