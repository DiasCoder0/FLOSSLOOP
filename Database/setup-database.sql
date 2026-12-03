-- =====================================================
-- FLOSSLOOP Database Setup Script (All-in-One)
-- =====================================================
-- Jalankan script ini SEKALI untuk setup lengkap:
--   1. Buat database FLOSSLOOP_db
--   2. Buat tabel users dengan data dummy
--   3. Buat tabel hasil_panen dengan data dummy
--
-- Cara jalankan:
--   psql -U postgres -f setup-database.sql
-- =====================================================

-- =====================================================
-- STEP 1: Buat Database
-- =====================================================
-- PostgreSQL tidak punya CREATE DATABASE IF NOT EXISTS.
-- Trik: buat perintah CREATE DATABASE lewat SELECT, lalu jalankan dengan \gexec.
-- Jika database sudah ada, hasil SELECT kosong sehingga perintah tidak dijalankan.
SELECT 'CREATE DATABASE FLOSSLOOP_db'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'FLOSSLOOP_db')\gexec

-- =====================================================
-- STEP 2: Hubungkan ke database FLOSSLOOP_db
-- =====================================================
\connect FLOSSLOOP_db

-- =====================================================
-- STEP 3: Buat Tabel Users (dengan data dummy)
-- =====================================================
CREATE TABLE IF NOT EXISTS public.users (
	id SERIAL PRIMARY KEY,
	nama VARCHAR(100) NOT NULL,
	email VARCHAR(150) UNIQUE NOT NULL,
	password VARCHAR(255) NOT NULL,
	role VARCHAR(20) NOT NULL
);

-- Insert data dummy untuk testing (aman dijalankan ulang: email duplikat dilewati)
-- Password disimpan sebagai hash PBKDF2 (lihat Models/PasswordHasher.cs). Password dummy: 123456
INSERT INTO public.users (nama, email, password, role)
VALUES 
	('Admin Pemilik', 'pemilik@gmail.com', 'pbkdf2$600000$fN6KhMvQpSqERCaEfnHDWw==$tSseQhsvZVVrG+1Jhsy6Kv/txWd2tfRfJ4biselM8mg=', 'Pemilik'),
	('Karyawan', 'pegawai@gmail.com', 'pbkdf2$600000$lLEioUiA1qxYPijNsvloDw==$KNQ/ToGInUzWXNq+KNydHPd+05OZcucYaGk9p6g8jJw=', 'Pegawai')
ON CONFLICT (email) DO NOTHING;

-- =====================================================
-- STEP 4: Buat Tabel Hasil Panen (dengan data dummy)
-- =====================================================
CREATE TABLE IF NOT EXISTS public.hasil_panen (
	id             SERIAL PRIMARY KEY,
	tanggal        DATE           NOT NULL,
	komoditas      VARCHAR(50)    NOT NULL,
	lokasi         VARCHAR(100)   NOT NULL,
	berat_panen          NUMERIC(10,2)  NOT NULL CHECK (berat_panen > 0),
	food_loss_kg         NUMERIC(10,2)  NOT NULL CHECK (food_loss_kg >= 0),
	alokasi_kompos_kg    NUMERIC(10,2)  NOT NULL DEFAULT 0 CHECK (alokasi_kompos_kg >= 0),
	alokasi_pakan_kg     NUMERIC(10,2)  NOT NULL DEFAULT 0 CHECK (alokasi_pakan_kg >= 0),
	alokasi_poc_kg       NUMERIC(10,2)  NOT NULL DEFAULT 0 CHECK (alokasi_poc_kg >= 0),
	alokasi_ecoenzyme_kg NUMERIC(10,2)  NOT NULL DEFAULT 0 CHECK (alokasi_ecoenzyme_kg >= 0),
	created_by           INT REFERENCES public.users(id) ON DELETE SET NULL,
	created_at           TIMESTAMP      NOT NULL DEFAULT NOW(),
	CHECK (food_loss_kg <= berat_panen),
	CHECK (alokasi_kompos_kg + alokasi_pakan_kg + alokasi_poc_kg + alokasi_ecoenzyme_kg <= food_loss_kg)
);

ALTER TABLE public.hasil_panen
	ADD COLUMN IF NOT EXISTS alokasi_kompos_kg    NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (alokasi_kompos_kg >= 0),
	ADD COLUMN IF NOT EXISTS alokasi_pakan_kg     NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (alokasi_pakan_kg >= 0),
	ADD COLUMN IF NOT EXISTS alokasi_poc_kg       NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (alokasi_poc_kg >= 0),
	ADD COLUMN IF NOT EXISTS alokasi_ecoenzyme_kg NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (alokasi_ecoenzyme_kg >= 0);

-- Insert data contoh (hanya jika tabel masih kosong, supaya tidak dobel saat dijalankan ulang)
INSERT INTO public.hasil_panen (tanggal, komoditas, lokasi, berat_panen, food_loss_kg, alokasi_kompos_kg, alokasi_pakan_kg, penyebab_loss, harga_per_kg, created_by)
SELECT * FROM (VALUES
	(DATE '2026-11-10', 'Bayam',    'Blok A1', 125.0, 10.0,  6.0, 4.0, 'Memar Pascapanen',   8000.0, 2),
	(DATE '2026-11-11', 'Kangkung', 'Blok B2',  90.0,  8.0,  5.0, 0.0, 'Penyimpanan/Busuk',  7000.0, 2),
	(DATE '2026-11-12', 'Tomat',    'Blok C1', 200.0, 24.0, 12.0, 6.0, 'Hama/Penyakit',     12000.0, 2),
	(DATE '2026-11-13', 'Cabai',    'Blok D3',  80.0, 10.0,  0.0, 0.0, 'Sortasi/Ukuran',    35000.0, 2),
	(DATE '2026-11-16', 'Wortel',   'Blok B1', 150.0, 10.0,  7.0, 3.0, 'Sortasi/Ukuran',    14000.0, 2),
	(DATE '2026-11-18', 'Sawi',     'Blok A2', 150.0, 25.0, 10.0, 5.0, 'Penyimpanan/Busuk',  9000.0, 2),
	(DATE '2026-11-20', 'Tomat',    'Blok C1', 180.0, 32.0,  0.0, 0.0, 'Hama/Penyakit',     12000.0, 2),
	(DATE '2026-11-22', 'Bayam',    'Blok A1', 110.0,  0.0,  0.0, 0.0, '',                   8000.0, 2),
	(DATE '2026-11-24', 'Cabai',    'Blok D3',  70.0,  9.0,  6.0, 0.0, 'Telat Distribusi',  35000.0, 2),
	(DATE '2026-11-26', 'Kangkung', 'Blok B2', 100.0, 11.0,  0.0, 0.0, 'Memar Pascapanen',   7000.0, 2),
	(DATE '2026-11-29', 'Wortel',   'Blok B1', 140.0,  8.0,  4.0, 4.0, 'Sortasi/Ukuran',    14000.0, 2),
	(DATE '2026-12-01', 'Sawi',     'Blok A2', 120.0, 18.0,  8.0, 4.0, 'Telat Distribusi',   9000.0, 2)
) AS contoh(tanggal, komoditas, lokasi, berat_panen, food_loss_kg, alokasi_kompos_kg, alokasi_pakan_kg, penyebab_loss, harga_per_kg, created_by)
WHERE NOT EXISTS (SELECT 1 FROM public.hasil_panen);

-- =====================================================
-- SETUP COMPLETE
-- =====================================================
-- Database FLOSSLOOP_db sudah siap!
-- Login dengan:
--   Email: pemilik@gmail.com / Password: 123456
--   Email: pegawai@gmail.com / Password: 123456
