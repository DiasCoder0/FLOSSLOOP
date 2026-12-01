using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace FLOSSLOOP.Repositories
{
    public class UserRepository
    {
        private readonly DatabaseConnection _db;

        // Koneksi dikirim dari luar lewat constructor
        public UserRepository(DatabaseConnection db)
        {
            _db = db;
        }

        public User? GetByEmailAndPassword(string email, string password)
        {
            // Panggil CreateConnection() dari objek _db
            using var conn = _db.CreateConnection();
            conn.Open();

            string query = "SELECT id, nama, email, password, role FROM users WHERE email = @e";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("e", email);

            User user;
            using (var reader = cmd.ExecuteReader())
            {
                if (!reader.Read())
                    return null;

                string tersimpan = reader.GetString(3);
                bool cocok;
                if (PasswordHasher.SudahHash(tersimpan))
                {
                    cocok = PasswordHasher.Cocok(password, tersimpan);
                }
                else
                {
                    cocok = tersimpan == password;   // data lama yang belum di-hash
                }
                if (!cocok)
                    return null;

                string role = reader.GetString(4);
                switch (role)
                {
                    case "Pemilik":
                        user = new PemilikUser();
                        break;
                    case "Pegawai":
                        user = new PegawaiUser();
                        break;
                    default:
                        throw new Exception($"Role '{role}' tidak dikenali.");
                }

                user.Id = reader.GetInt32(0);
                user.Nama = reader.GetString(1);
                user.Email = reader.GetString(2);
                user.Password = tersimpan;
            }

            // Password lama (teks biasa) langsung diganti hash setelah login berhasil
            if (!PasswordHasher.SudahHash(user.Password))
            {
                user.Password = PasswordHasher.Hash(password);
                using var ubah = new NpgsqlCommand("UPDATE users SET password = @p WHERE id = @id", conn);
                ubah.Parameters.AddWithValue("p", user.Password);
                ubah.Parameters.AddWithValue("id", user.Id);
                ubah.ExecuteNonQuery();
            }

            return user;
        }
    }
}
