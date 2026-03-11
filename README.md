# Helpdesk Diskominfo SWL
## Sistem Aplikasi Helpdesk Dinas Komunikasi dan Informatika

### 📋 Deskripsi
Aplikasi helpdesk berbasis Windows Forms untuk mengelola pengaduan teknis di Dinas Komunikasi dan Informatika. Aplikasi ini dibangun dengan VB.NET dan database MySQL.

### 🛠️ Teknologi
- **Bahasa:** Visual Basic .NET (VB.NET)
- **Framework:** .NET Framework 4.0
- **Database:** MySQL
- **UI:** Windows Forms

### 📦 Fitur Utama
1. **Login** - Autentikasi user dengan database
2. **Dashboard** - Statistik ticket (Total, Open, Proses, Selesai)
3. **Input Tiket** - Pembuatan ticket pengaduan baru
4. **Monitoring Tiket** - Melihat dan filter ticket
5. **Update Status** - Mengubah status ticket
6. **Data Teknisi** - CRUD data teknisi
7. **Data OPD** - CRUD data Organisasi Perangkat Daerah
8. **Laporan** - Laporan dengan filter tanggal dan print

### 🚀 Cara Install & Run

#### 1. Setup Database
```sql
-- Import file db_helpdesk.sql ke MySQL
-- Default credentials: root (tanpa password)
```

#### 2. Login Default
```
Username: admin
Password: admin123

Username: teknisi1
Password: teknisi123

Username: user1
Password: user123
```

#### 3. Run Aplikasi
Buka project di Visual Studio dan jalankan, atau jalankan `HelpdeskKominfo.exe` di folder `bin/Debug/` atau `bin/Release/`

### 📁 Struktur Project
```
HelpdeskKominfo/
├── koneksi.vb              # Module koneksi database
├── FormLoginn.vb           # Form login
├── FormMenuUtama.vb        # Menu utama
├── FormDashboard.vb        # Dashboard & statistik
├── FormInputTiket.vb      # Input ticket baru
├── FormMonitoringTiket.vb # Monitoring ticket
├── FormUpdateStatus.vb    # Update status ticket
├── FormDataTeknisi.vb     # CRUD teknisi
├── FormDataOPD.vb         # CRUD OPD
└── FormLaporan.vb         # Laporan & print
```

### ⚙️ Konfigurasi Database
Edit file `koneksi.vb` untuk mengubah koneksi database:
```vb
Private Const SERVER As String = "localhost"
Private Const PORT As String = "3306"
Private Const USER_ID As String = "root"
Private Const PASSWORD As String = ""
Private Const DATABASE As String = "db_helpdesk"
```

### 📝 Lisensi
Proyek ini dibuat untuk Dinas Komunikasi dan Informatika Kota Sawahlunto

