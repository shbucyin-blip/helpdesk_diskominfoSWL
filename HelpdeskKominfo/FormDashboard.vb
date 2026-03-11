Imports MySql.Data.MySqlClient

Public Class FormDashboard

    ' Use global connection from ModuleKoneksi
    Dim Cmd As MySqlCommand
    Dim Da As MySqlDataAdapter
    Dim Dt As DataTable

    '========================
    ' KONEKSI DATABASE MYSQL
    '========================
    ' Using centralized KoneksiDB() from ModuleKoneksi

    '========================
    ' LOAD DATA GRID (SUDAH DIRAPIKAN)
    '========================
    Sub LoadDataGrid()
        Try
            KoneksiDB()

            Dim query As String = "SELECT id_tiket, judul, pelapor, status, tanggal FROM tiket ORDER BY tanggal DESC"

            Da = New MySqlDataAdapter(query, Conn)
            Dt = New DataTable
            Da.Fill(Dt)

            dgvDashboard.DataSource = Dt

            ' ===== HEADER TEXT =====
            dgvDashboard.Columns(0).HeaderText = "ID Tiket"
            dgvDashboard.Columns(1).HeaderText = "Judul"
            dgvDashboard.Columns(2).HeaderText = "Pelapor"
            dgvDashboard.Columns(3).HeaderText = "Status"
            dgvDashboard.Columns(4).HeaderText = "Tanggal"

        Catch ex As Exception
            MessageBox.Show("Gagal load data : " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub

    '========================
    ' HITUNG STATISTIK
    '========================
    Sub LoadStatistik()
        Try
            KoneksiDB()

            ' Total
            Cmd = New MySqlCommand("SELECT COUNT(*) FROM tiket", Conn)
            lblTotalTiket.Text = Cmd.ExecuteScalar().ToString()

            ' Open
            Cmd = New MySqlCommand("SELECT COUNT(*) FROM tiket WHERE LOWER(status)='open'", Conn)
            lblOpen.Text = Cmd.ExecuteScalar().ToString()

            ' Proses
            Cmd = New MySqlCommand("SELECT COUNT(*) FROM tiket WHERE LOWER(status)='proses'", Conn)
            lblProses.Text = Cmd.ExecuteScalar().ToString()

            ' Selesai
            Cmd = New MySqlCommand("SELECT COUNT(*) FROM tiket WHERE LOWER(status)='selesai'", Conn)
            lblSelesai.Text = Cmd.ExecuteScalar().ToString()

        Catch ex As Exception
            MessageBox.Show("Gagal load statistik : " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub

    '========================
    ' SETTING DATAGRIDVIEW (MODERN STYLE)
    '========================
    Sub SettingGrid()

        With dgvDashboard

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Color.LightGray
            .ColumnHeadersHeight = 35

            ' ===== HEADER STYLE =====
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' ===== ROW STYLE =====
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 153, 76)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

            ' ===== WARNA SELANG SELING =====
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

        End With

    End Sub

    '========================
    ' FORM LOAD
    '========================
    Private Sub FormDashboard_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        SettingGrid()
        LoadDataGrid()
        LoadStatistik()
    End Sub

    Private Sub dgvDashboard_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDashboard.CellContentClick

    End Sub
End Class