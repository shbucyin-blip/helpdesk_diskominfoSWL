Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class FormLaporan

    '========================
    ' DEKLARASI GLOBAL
    '========================
    ' Use global connection from ModuleKoneksi
    Dim Cmd As MySqlCommand
    Dim Da As MySqlDataAdapter
    Dim Dt As DataTable

    '========================
    ' KONEKSI DATABASE
    '========================
    ' Using centralized KoneksiDB() from ModuleKoneksi

    '========================
    ' FORM LOAD
    '========================
    Private Sub FormLaporan_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        SettingGrid()
        TampilSemuaData()
    End Sub

    '========================
    ' STYLE DATAGRIDVIEW
    '========================
    Sub SettingGrid()

        With dgvLaporan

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

            ' HEADER STYLE
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' ROW STYLE
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 153, 76)
            .DefaultCellStyle.SelectionForeColor = Color.White

            ' WARNA SELANG SELING
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

        End With

    End Sub

    '========================
    ' TAMPIL SEMUA DATA
    '========================
    Sub TampilSemuaData()
        Try
            KoneksiDB()

            Dim query As String = "SELECT id_tiket, judul, pelapor, status, tanggal FROM tiket ORDER BY tanggal DESC"

            Da = New MySqlDataAdapter(query, Conn)
            Dt = New DataTable
            Da.Fill(Dt)

            dgvLaporan.DataSource = Dt

            dgvLaporan.Columns(0).HeaderText = "ID"
            dgvLaporan.Columns(1).HeaderText = "Judul"
            dgvLaporan.Columns(2).HeaderText = "Pelapor"
            dgvLaporan.Columns(3).HeaderText = "Status"
            dgvLaporan.Columns(4).HeaderText = "Tanggal"

        Catch ex As Exception
            MsgBox("Gagal load data: " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub

    '=================================================
    ' FILTER DATA
    '=================================================
    Private Sub btnTampilkan_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnTampilkan.Click

        Try
            KoneksiDB()

            Dim query As String = "SELECT id_tiket, judul, pelapor, status, tanggal " &
                                  "FROM tiket WHERE tanggal BETWEEN @dari AND @sampai"

            If txtCari.Text <> "" Then
                query &= " AND (id_tiket LIKE @cari OR pelapor LIKE @cari OR status LIKE @cari)"
            End If

            query &= " ORDER BY tanggal DESC"

            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@dari", dtpDari.Value.ToString("yyyy-MM-dd"))
            Cmd.Parameters.AddWithValue("@sampai", dtpSampai.Value.ToString("yyyy-MM-dd"))

            If txtCari.Text <> "" Then
                Cmd.Parameters.AddWithValue("@cari", "%" & txtCari.Text & "%")
            End If

            Da = New MySqlDataAdapter(Cmd)
            Dt = New DataTable
            Da.Fill(Dt)

            dgvLaporan.DataSource = Dt

            If Dt.Rows.Count = 0 Then
                MsgBox("Data tidak ditemukan")
            End If

        Catch ex As Exception
            MsgBox("Error tampil data: " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub

    '=================================================
    ' CETAK LAPORAN
    '=================================================
    Private Sub btnCetak_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCetak.Click

        If dgvLaporan.Rows.Count = 0 Then
            MsgBox("Tidak ada data untuk dicetak")
            Exit Sub
        End If

        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()

    End Sub

    '=================================================
    ' PRINT DOCUMENT (LEBIH RAPI)
    '=================================================
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) _
        Handles PrintDocument1.PrintPage

        Dim fontJudul As New Font("Arial", 14, FontStyle.Bold)
        Dim fontIsi As New Font("Arial", 10)
        Dim y As Integer = 100

        ' Judul
        e.Graphics.DrawString("LAPORAN DATA TIKET HELPDESK", fontJudul, Brushes.Black, 200, 40)

        ' Header Kolom
        e.Graphics.DrawString("ID", fontIsi, Brushes.Black, 50, y)
        e.Graphics.DrawString("Judul", fontIsi, Brushes.Black, 100, y)
        e.Graphics.DrawString("Pelapor", fontIsi, Brushes.Black, 300, y)
        e.Graphics.DrawString("Status", fontIsi, Brushes.Black, 450, y)
        y += 20

        e.Graphics.DrawLine(Pens.Black, 50, y, 750, y)
        y += 10

        ' Isi Data
        For Each row As DataGridViewRow In dgvLaporan.Rows

            If Not row.IsNewRow Then

                e.Graphics.DrawString(row.Cells(0).Value.ToString(), fontIsi, Brushes.Black, 50, y)
                e.Graphics.DrawString(row.Cells(1).Value.ToString(), fontIsi, Brushes.Black, 100, y)
                e.Graphics.DrawString(row.Cells(2).Value.ToString(), fontIsi, Brushes.Black, 300, y)
                e.Graphics.DrawString(row.Cells(3).Value.ToString(), fontIsi, Brushes.Black, 450, y)

                y += 20
            End If

        Next

    End Sub

End Class