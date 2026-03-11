Imports MySql.Data.MySqlClient

Public Class FormMonitoringTiket

    ' Use global connection from ModuleKoneksi
    Dim Da As MySqlDataAdapter
    Dim Dt As DataTable

    '========================
    ' KONEKSI DATABASE
    '========================
    ' Using centralized KoneksiDB() from ModuleKoneksi

    '========================
    ' TAMPIL DATA
    '========================
    Sub TampilData()

        Try

            KoneksiDB()

            Dim query As String = "SELECT id_tiket, judul, pelapor, status, tanggal FROM tiket"

            'FILTER PENCARIAN
            If txtCari.Text <> "" Then
                query &= " WHERE judul LIKE '%" & txtCari.Text & "%' OR pelapor LIKE '%" & txtCari.Text & "%'"
            End If

            'FILTER STATUS
            If cmbStatus.Text <> "" Then

                If txtCari.Text <> "" Then
                    query &= " AND status = '" & cmbStatus.Text & "'"
                Else
                    query &= " WHERE status = '" & cmbStatus.Text & "'"
                End If

            End If

            query &= " ORDER BY tanggal DESC"

            Da = New MySqlDataAdapter(query, Conn)
            Dt = New DataTable
            Da.Fill(Dt)

            DataGridView1.DataSource = Dt

            'HEADER TEXT
            DataGridView1.Columns(0).HeaderText = "ID Tiket"
            DataGridView1.Columns(1).HeaderText = "Judul Tiket"
            DataGridView1.Columns(2).HeaderText = "Pelapor"
            DataGridView1.Columns(3).HeaderText = "Status"
            DataGridView1.Columns(4).HeaderText = "Tanggal"

            'LEBAR KOLOM
            DataGridView1.Columns(0).Width = 80
            DataGridView1.Columns(1).Width = 250
            DataGridView1.Columns(2).Width = 150
            DataGridView1.Columns(3).Width = 120
            DataGridView1.Columns(4).Width = 150

            'FORMAT TANGGAL
            DataGridView1.Columns(4).DefaultCellStyle.Format = "dd MMM yyyy"

        Catch ex As Exception

            MsgBox("Gagal menampilkan data : " & ex.Message)

        Finally

            Conn.Close()

        End Try

    End Sub

    '========================
    ' STYLE DATAGRIDVIEW
    '========================
    Sub SettingGrid()

        With DataGridView1

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .RowHeadersVisible = False

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Color.LightGray

            .ColumnHeadersHeight = 40

            'HEADER STYLE
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            'ROW STYLE
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 153, 76)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

            .RowTemplate.Height = 30

            'WARNA SELANG SELING
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)

        End With

    End Sub

    '========================
    ' WARNA STATUS
    '========================
    Private Sub DataGridView1_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting

        If DataGridView1.Columns(e.ColumnIndex).Name = "status" Then

            If e.Value = "Open" Then

                e.CellStyle.ForeColor = Color.Red
                e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)

            ElseIf e.Value = "Proses" Then

                e.CellStyle.ForeColor = Color.Orange
                e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)

            ElseIf e.Value = "Selesai" Then

                e.CellStyle.ForeColor = Color.Green
                e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)

            ElseIf e.Value = "Pending" Then

                e.CellStyle.ForeColor = Color.Gray
                e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)

            End If

        End If

    End Sub

    '========================
    ' FORM LOAD
    '========================
    Private Sub FormMonitoringTiket_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        SettingGrid()

        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Open")
        cmbStatus.Items.Add("Proses")
        cmbStatus.Items.Add("Selesai")
        cmbStatus.Items.Add("Pending")

        TampilData()

    End Sub

    '========================
    ' REFRESH
    '========================
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click

        txtCari.Clear()
        cmbStatus.SelectedIndex = -1

        TampilData()

        MsgBox("Data berhasil diperbarui")

    End Sub

    '========================
    ' AUTO FILTER
    '========================
    Private Sub txtCari_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtCari.TextChanged

        TampilData()

    End Sub

    Private Sub cmbStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbStatus.SelectedIndexChanged

        TampilData()

    End Sub

End Class