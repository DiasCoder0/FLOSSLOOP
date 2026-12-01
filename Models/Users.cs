using System;
using System.Collections.Generic;
using System.Text;

namespace FLOSSLOOP.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Nama { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        public abstract string Role { get; }
        public abstract bool CanAccess(string aksi);
    }

    public class PemilikUser : User
    {
        public override string Role
        {
            get { return "Pemilik"; }
        }

        // Pemilik melihat semua data (termasuk Laporan) secara read-only,
        // kecuali Manajemen User dan Edit Profil yang boleh dikelola Pemilik.
        public override bool CanAccess(string aksi)
        {
            return aksi.StartsWith("View_") || aksi == "CRUD_User" || aksi == "Edit_Profil";
        }
    }

    public class PegawaiUser : User
    {
        public override string Role
        {
            get { return "Pegawai"; }
        }

        // Pegawai bisa View & CRUD fitur operasional serta Edit_Profil sendiri,
        // tapi dilarang akses Laporan dan CRUD_User (kelola akun lain).
        public override bool CanAccess(string aksi)
        {
            if (aksi == "View_Laporan" || aksi.EndsWith("_User")) return false;
            return aksi.StartsWith("View_") || aksi.StartsWith("CRUD_") || aksi == "Edit_Profil";
        }
    }
}