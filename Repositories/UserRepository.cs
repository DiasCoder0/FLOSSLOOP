using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using Npgsql;
using System;
using System.Collections.Generic;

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
            using var conn = _db.CreateConnection();
            conn.Open();

            string query = "SELECT id, nama, email, password, role FROM users WHERE LOWER(email) = LOWER(@e)";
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

                user = BuatUser(reader);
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

        public List<User> GetAccounts(User currentUser, bool semuaAkun)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = @"
                SELECT id, nama, email, password, role
                FROM users
                WHERE (@semua_akun OR id = @id)
                ORDER BY id;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("semua_akun", semuaAkun);
            cmd.Parameters.AddWithValue("id", currentUser.Id);

            using var reader = cmd.ExecuteReader();
            var accounts = new List<User>();
            while (reader.Read())
            {
                accounts.Add(BuatUser(reader));
            }

            return accounts;
        }

        public int AddEmployee(string nama, string email, string password)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            string passwordHash = PasswordHasher.Hash(password);

            const string query = @"
                INSERT INTO users (nama, email, password, role)
                VALUES (@nama, @email, @password, 'Pegawai')
                RETURNING id;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", nama);
            cmd.Parameters.AddWithValue("email", email);
            cmd.Parameters.AddWithValue("password", passwordHash);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateAccount(int accountId, string nama, string email, string password)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            bool gantiPassword = !string.IsNullOrWhiteSpace(password);
            string query = gantiPassword
                ? @"UPDATE users SET nama = @nama, email = @email, password = @password WHERE id = @id;"
                : @"UPDATE users SET nama = @nama, email = @email WHERE id = @id;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", nama);
            cmd.Parameters.AddWithValue("email", email);
            if (gantiPassword)
            {
                cmd.Parameters.AddWithValue("password", PasswordHasher.Hash(password));
            }
            cmd.Parameters.AddWithValue("id", accountId);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Akun tidak ditemukan.");
            }
        }

        public void DeleteAccount(int accountId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            const string clearPanenFk = "UPDATE hasil_panen SET created_by = NULL WHERE created_by = @id;";
            using (var clearCmd = new NpgsqlCommand(clearPanenFk, conn, tx))
            {
                clearCmd.Parameters.AddWithValue("id", accountId);
                clearCmd.ExecuteNonQuery();
            }

            const string query = "DELETE FROM users WHERE id = @id;";
            using var cmd = new NpgsqlCommand(query, conn, tx);
            cmd.Parameters.AddWithValue("id", accountId);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Akun tidak ditemukan.");
            }

            tx.Commit();
        }

        private static User BuatUser(NpgsqlDataReader reader)
        {
            string role = reader.GetString(4);
            User user;
            switch (role)
            {
                case "Pemilik":
                    user = new PemilikUser();
                    break;
                case "Pegawai":
                    user = new PegawaiUser();
                    break;
                default:
                    throw new InvalidOperationException($"Role '{role}' tidak dikenali.");
            }

            user.Id = reader.GetInt32(0);
            user.Nama = reader.GetString(1);
            user.Email = reader.GetString(2);
            user.Password = reader.GetString(3);
            return user;
        }
    }
}
