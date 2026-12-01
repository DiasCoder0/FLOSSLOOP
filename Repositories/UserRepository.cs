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

        public UserRepository()
        {
            // Load konfigurasi database dari environment variables (.env)
            var dbSettings = DatabaseSettings.LoadFromEnvironment();          // izin ubah ya kell ngga enak kan kalo PW database ditaruh sini hehe - alif
            _db = new DatabaseConnection(
                host: dbSettings.Host,
                port: dbSettings.Port,
                database: dbSettings.Database,
                username: dbSettings.Username,
                password: dbSettings.Password
            );
        }

        public User? GetByEmailAndPassword(string email, string password)
        {
            // Panggil CreateConnection() dari objek _db
            using var conn = _db.CreateConnection();
            conn.Open();

            string query = "SELECT id, nama, email, password, role FROM users WHERE email = @e AND password = @p";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("e", email);
            cmd.Parameters.AddWithValue("p", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string role = reader.GetString(4);
                User user = role switch
                {
                    "Pemilik" => new PemilikUser(),
                    "Pegawai" => new PegawaiUser(),
                    _ => throw new Exception($"Role '{role}' tidak dikenali.")
                };

                user.Id = reader.GetInt32(0);
                user.Nama = reader.GetString(1);
                user.Email = reader.GetString(2);
                user.Password = reader.GetString(3);

                return user;
            }

            return null;
        }

        public List<User> GetAccounts(User currentUser)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = """
                SELECT id, nama, email, password, role
                FROM users
                WHERE (@is_owner OR id = @id)
                ORDER BY id;
                """;

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("is_owner", currentUser.Role == "Pemilik");
            cmd.Parameters.AddWithValue("id", currentUser.Id);

            using var reader = cmd.ExecuteReader();
            var accounts = new List<User>();
            while (reader.Read())
            {
                accounts.Add(CreateUser(reader));
            }

            return accounts;
        }

        public int AddEmployee(string nama, string email, string password)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = """
                INSERT INTO users (nama, email, password, role)
                VALUES (@nama, @email, @password, 'Pegawai')
                RETURNING id;
                """;

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", nama);
            cmd.Parameters.AddWithValue("email", email);
            cmd.Parameters.AddWithValue("password", password);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateAccount(User currentUser, int accountId, string nama, string email, string password)
        {
            if (currentUser.Role != "Pemilik" && currentUser.Id != accountId)
            {
                throw new UnauthorizedAccessException("Pegawai hanya dapat mengubah akun sendiri.");
            }

            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = """
                UPDATE users
                SET nama = @nama,
                    email = @email,
                    password = CASE WHEN @password = '' THEN password ELSE @password END
                WHERE id = @id;
                """;

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", nama);
            cmd.Parameters.AddWithValue("email", email);
            cmd.Parameters.AddWithValue("password", password);
            cmd.Parameters.AddWithValue("id", accountId);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Akun tidak ditemukan.");
            }
        }

        private static User CreateUser(NpgsqlDataReader reader)
        {
            User user = reader.GetString(4) switch
            {
                "Pemilik" => new PemilikUser(),
                "Pegawai" => new PegawaiUser(),
                var role => throw new InvalidOperationException($"Role '{role}' tidak dikenali.")
            };

            user.Id = reader.GetInt32(0);
            user.Nama = reader.GetString(1);
            user.Email = reader.GetString(2);
            user.Password = reader.GetString(3);
            return user;
        }
    }
}
