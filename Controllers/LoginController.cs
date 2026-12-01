using FLOSSLOOP.Database;
using FLOSSLOOP.Repositories;
using FLOSSLOOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FLOSSLOOP.Controllers
{
    public class LoginController
    {
        private readonly UserRepository _userRepo;

        public LoginController()
        {
            // Load konfigurasi database dari environment variables (.env)
            DatabaseSettings dbSettings = DatabaseSettings.LoadFromEnvironment();          // izin ubah ya kell ngga enak kan kalo PW database ditaruh sini hehe - alif
            _userRepo = new UserRepository(dbSettings.BuatKoneksi());
        }

        public User? Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Email dan password wajib diisi!");
            }

            return _userRepo.GetByEmailAndPassword(email.Trim(), password);
        }
    }
}
