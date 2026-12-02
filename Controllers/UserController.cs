using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using FLOSSLOOP.Repositories;
using Npgsql;
using System;
using System.Collections.Generic;

namespace FLOSSLOOP.Controllers
{
    public class UserController
    {
        private readonly UserRepository _repo;

        public UserController()
        {
            DatabaseSettings dbSettings = DatabaseSettings.LoadFromEnvironment();
            _repo = new UserRepository(dbSettings.BuatKoneksi());
        }

        public List<User> GetAccounts(User currentUser)
        {
            if (!currentUser.CanAccess("CRUD_User") && !currentUser.CanAccess("Edit_Profil"))
            {
                throw new UnauthorizedAccessException("Anda tidak memiliki izin melihat data akun.");
            }

            bool semuaAkun = currentUser.CanAccess("CRUD_User");
            return _repo.GetAccounts(currentUser, semuaAkun);
        }

        public int TambahPegawai(User currentUser, string nama, string email, string password)
        {
            if (!currentUser.CanAccess("CRUD_User"))
            {
                throw new UnauthorizedAccessException("Hanya Pemilik yang dapat menambahkan akun Pegawai.");
            }

            nama = nama.Trim();
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Nama dan email wajib diisi.");
            }

            if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
            {
                throw new ArgumentException("Format email tidak valid.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ArgumentException("Password minimal 6 karakter untuk akun baru.");
            }

            try
            {
                return _repo.AddEmployee(nama, email, password);
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23505")
                {
                    throw new ArgumentException("Email sudah terdaftar. Gunakan email lain.");
                }
                throw;
            }
        }

        public void UbahAkun(User currentUser, int accountId, string nama, string email, string password)
        {
            bool bisaKelolaSemua = currentUser.CanAccess("CRUD_User");
            bool bisaEditSendiri = currentUser.CanAccess("Edit_Profil") && currentUser.Id == accountId;

            if (!bisaKelolaSemua && !bisaEditSendiri)
            {
                throw new UnauthorizedAccessException("Pegawai hanya dapat mengubah akun sendiri.");
            }

            nama = nama.Trim();
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Nama dan email wajib diisi.");
            }

            if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
            {
                throw new ArgumentException("Format email tidak valid.");
            }

            if (!string.IsNullOrWhiteSpace(password) && password.Length < 6)
            {
                throw new ArgumentException("Password baru minimal 6 karakter.");
            }

            try
            {
                _repo.UpdateAccount(accountId, nama, email, password);
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23505")
                {
                    throw new ArgumentException("Email sudah digunakan oleh akun lain.");
                }
                throw;
            }

            // Sinkronkan data objek user yang sedang login jika mengubah akun sendiri
            if (currentUser.Id == accountId)
            {
                currentUser.Nama = nama;
                currentUser.Email = email;
            }
        }

        public void HapusAkun(User currentUser, int accountId)
        {
            if (!currentUser.CanAccess("CRUD_User"))
            {
                throw new UnauthorizedAccessException("Hanya Pemilik yang dapat menghapus akun.");
            }

            if (currentUser.Id == accountId)
            {
                throw new ArgumentException("Tidak dapat menghapus akun yang sedang digunakan.");
            }

            try
            {
                _repo.DeleteAccount(accountId);
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23503")
                {
                    throw new InvalidOperationException("Akun tidak dapat dihapus karena masih terhubung dengan data lain.");
                }
                throw;
            }
        }
    }
}
