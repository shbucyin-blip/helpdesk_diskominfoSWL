-- =====================================================
-- DATABASE HELPDESK DISKOMINFO
-- Created for VB.NET Windows Forms Application
-- =====================================================

-- Drop database if exists (uncomment if needed)
-- DROP DATABASE IF EXISTS db_helpdesk;

-- Create database
CREATE DATABASE db_helpdesk;
USE db_helpdesk;

-- =====================================================
-- TABLE: users (Admin/User accounts)
-- =====================================================
CREATE TABLE users (
    id_user INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    nama_lengkap VARCHAR(100) NOT NULL,
    role ENUM('Admin', 'Teknisi', 'User') DEFAULT 'User',
    status ENUM('Aktif', 'Nonaktif') DEFAULT 'Aktif',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Insert default admin account (password: admin123)
-- Note: In production, use proper password hashing
INSERT INTO users (username, password, nama_lengkap, role, status) VALUES 
('admin', 'admin123', 'Administrator', 'Admin', 'Aktif'),
('teknisi1', 'teknisi123', 'Teknisi Utama', 'Teknisi', 'Aktif'),
('user1', 'user123', 'Pengguna Biasa', 'User', 'Aktif');

-- =====================================================
-- TABLE: opd (Organization/Government Agencies)
-- =====================================================
CREATE TABLE opd (
    id_opd VARCHAR(10) PRIMARY KEY,
    nama_opd VARCHAR(100) NOT NULL,
    alamat TEXT,
    no_telp VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Sample OPD data
INSERT INTO opd (id_opd, nama_opd, alamat, no_telp) VALUES 
('OPD001', 'Dinas Komunikasi dan Informatika', 'Jl. examples No. 1', '021-1234567'),
('OPD002', 'Dinas Pendidikan', 'Jl. examples No. 2', '021-2345678'),
('OPD003', 'Dinas Kesehatan', 'Jl. examples No. 3', '021-3456789'),
('OPD004', 'Dinas Pekerjaan Umum', 'Jl. examples No. 4', '021-4567890'),
('OPD005', 'Dinas Perhubungan', 'Jl. examples No. 5', '021-5678901');

-- =====================================================
-- TABLE: teknisi (Technicians)
-- =====================================================
CREATE TABLE teknisi (
    id_teknisi VARCHAR(10) PRIMARY KEY,
    nama_teknisi VARCHAR(100) NOT NULL,
    no_hp VARCHAR(20),
    email VARCHAR(100),
    keahlian VARCHAR(50),
    status ENUM('Aktif', 'Nonaktif') DEFAULT 'Aktif',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Sample technician data
INSERT INTO teknisi (id_teknisi, nama_teknisi, no_hp, email, keahlian, status) VALUES 
('TK001', 'Ahmad Teknik', '081234567890', 'ahmad@helpdesk.com', 'Jaringan', 'Aktif'),
('TK002', 'Budi Hardware', '081234567891', 'budi@helpdesk.com', 'Hardware', 'Aktif'),
('TK003', 'Citra Software', '081234567892', 'citra@helpdesk.com', 'Software', 'Aktif');

-- =====================================================
-- TABLE: tiket (Tickets)
-- =====================================================
CREATE TABLE tiket (
    id_tiket INT AUTO_INCREMENT PRIMARY KEY,
    no_tiket VARCHAR(20) NOT NULL UNIQUE,
    judul VARCHAR(200) NOT NULL,
    keluhan TEXT,
    tanggal DATETIME DEFAULT CURRENT_TIMESTAMP,
    pelapor VARCHAR(100) NOT NULL,
    id_opd VARCHAR(10),
    id_teknisi VARCHAR(10),
    status ENUM('Open', 'Proses', 'Selesai', 'Pending') DEFAULT 'Open',
    prioritas ENUM('Rendah', 'Sedang', 'Tinggi', 'Darurat') DEFAULT 'Sedang',
    keterangan TEXT,
    tgl_selesai DATETIME NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_opd) REFERENCES opd(id_opd) ON DELETE SET NULL,
    FOREIGN KEY (id_teknisi) REFERENCES teknisi(id_teknisi) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Sample ticket data
INSERT INTO tikets (no_tiket, judul, keluhan, pelapor, id_opd, id_teknisi, status, prioritas) VALUES 
('TKT-001', 'Printer Tidak Menyala', 'Printer di ruangan meeting lantai 2 tidak bisa dinyalakan', 'Pak Budi', 'OPD001', 'TK002', 'Open', 'Sedang'),
('TKT-002', 'Internet Lambat', 'Koneksi internet sangat lambat sejak pagi', 'Ibu Siti', 'OPD002', 'TK001', 'Proses', 'Tinggi'),
('TKT-003', 'Komputer Blue Screen', 'Komputer user mengalami blue screen', 'Pak Ahmad', 'OPD003', 'TK002', 'Selesai', 'Darurat');

-- =====================================================
-- TABLE: log_aktivitas (Activity Log)
-- =====================================================
CREATE TABLE log_aktivitas (
    id_log INT AUTO_INCREMENT PRIMARY KEY,
    id_user INT,
    aktivitas VARCHAR(255),
    ip_address VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_user) REFERENCES users(id_user) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =====================================================
-- VIEW: v_tiket_lengkap (Full ticket view)
-- =====================================================
CREATE VIEW v_tiket_lengkap AS
SELECT 
    t.id_tiket,
    t.no_tiket,
    t.judul,
    t.keluhan,
    t.tanggal,
    t.pelapor,
    o.nama_opd,
    tn.nama_teknisi,
    t.status,
    t.prioritas,
    t.keterangan,
    t.tgl_selesai
FROM tikets t
LEFT JOIN opd o ON t.id_opd = o.id_opd
LEFT JOIN teknisi tn ON t.id_teknisi = tn.id_teknisi;

-- =====================================================
-- PROCEDURE: Generate Ticket Number
-- =====================================================
DELIMITER //
CREATE PROCEDURE GenerateNoTiket()
BEGIN
    DECLARE urutan VARCHAR(20);
    DECLARE hitung INT;
    
    SELECT COALESCE(MAX(CAST(RIGHT(no_tiket, 3) AS UNSIGNED)), 0) + 1 
    INTO hitung 
    FROM tikets;
    
    SET urutan = CONCAT('TKT-', LPAD(hitung, 3, '0'));
    SELECT urutan AS no_tiket;
END //
DELIMITER ;

-- =====================================================
-- SHOW TABLES
-- =====================================================
SHOW TABLES;

-- =====================================================
-- VERIFY DATA
-- =====================================================
SELECT 'Users' AS TableName, COUNT(*) AS Total FROM users
UNION ALL
SELECT 'OPD', COUNT(*) FROM opd
UNION ALL
SELECT 'Teknisi', COUNT(*) FROM teknisi
UNION ALL
SELECT 'Tiket', COUNT(*) FROM tikets;

