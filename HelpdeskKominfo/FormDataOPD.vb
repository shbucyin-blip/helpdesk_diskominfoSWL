Imports MySql.Data.MySqlClient

Public Class FormDataOPD

    '========================
    ' DEKLARASI
    '========================
    Dim DA As MySqlDataAdapter
    Dim DT As DataTable
    Dim CMD As MySqlCommand

    '========================
    ' FORM LOAD
    '========================
    Private Sub FormDataOPD_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        KoneksiDB()
        TampilData()
        KodeOtomatis()
        Bersih()
    End Sub


    '========================
    ' KODE OPD OTOMATIS
    '========================
    Sub KodeOtomatis()

        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim urutan As String
            Dim hitung As Long

            CMD = New MySqlCommand("SELECT id_opd FROM opd ORDER BY id_opd DESC LIMIT 1", Conn)

            urutan = CMD.ExecuteScalar()

            If urutan = "" Or urutan Is Nothing Then
                urutan = "OPD001"
            Else
                hitung = Microsoft.VisualBasic.Right(urutan, 3) + 1
                urutan = "OPD" & Microsoft.VisualBasic.Right("000" & hitung, 3)
            End If

            txtKodeOPD.Text = urutan

            Conn.Close()

        Catch ex As Exception
            MessageBox.Show("Error kode otomatis : " & ex.Message)
        End Try

    End Sub


    '========================
    ' TAMPIL DATA
    '========================
    Sub TampilData()

        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim query As String = "SELECT id_opd, nama_opd, alamat, no_telp FROM opd ORDER BY id_opd ASC"

            DA = New MySqlDataAdapter(query, Conn)
            DT = New DataTable
            DA.Fill(DT)

            dgvOPD.DataSource = DT

            dgvOPD.Columns(0).HeaderText = "ID OPD"
            dgvOPD.Columns(1).HeaderText = "Nama OPD"
            dgvOPD.Columns(2).HeaderText = "Alamat"
            dgvOPD.Columns(3).HeaderText = "No Telp"

            dgvOPD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvOPD.ColumnHeadersHeight = 35

            dgvOPD.EnableHeadersVisualStyles = False
            dgvOPD.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204)
            dgvOPD.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgvOPD.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            dgvOPD.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvOPD.DefaultCellStyle.Font = New Font("Segoe UI", 10)
            dgvOPD.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 153, 76)
            dgvOPD.DefaultCellStyle.SelectionForeColor = Color.White

            dgvOPD.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

            dgvOPD.ReadOnly = True
            dgvOPD.AllowUserToAddRows = False
            dgvOPD.AllowUserToResizeRows = False
            dgvOPD.RowHeadersVisible = False
            dgvOPD.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvOPD.BorderStyle = BorderStyle.None
            dgvOPD.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            dgvOPD.GridColor = Color.LightGray

            Conn.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data : " & ex.Message)
        End Try

    End Sub


    '========================
    ' BERSIHKAN FORM
    '========================
    Sub Bersih()

        txtNamaOPD.Clear()
        txtAlamat.Clear()
        txtTelepon.Clear()

        txtNamaOPD.Focus()

        KodeOtomatis()

    End Sub


    '========================
    ' KLIK GRID
    '========================
    Private Sub dgvOPD_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvOPD.CellClick

        If e.RowIndex >= 0 Then

            txtKodeOPD.Text = dgvOPD.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtNamaOPD.Text = dgvOPD.Rows(e.RowIndex).Cells(1).Value.ToString()
            txtAlamat.Text = dgvOPD.Rows(e.RowIndex).Cells(2).Value.ToString()
            txtTelepon.Text = dgvOPD.Rows(e.RowIndex).Cells(3).Value.ToString()

        End If

    End Sub


    '========================
    ' SIMPAN
    '========================
    Private Sub btnSimpan_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSimpan.Click

        If txtNamaOPD.Text = "" Then
            MessageBox.Show("Nama OPD belum diisi")
            Exit Sub
        End If

        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim query As String = "INSERT INTO opd VALUES (@id,@nama,@alamat,@telp)"

            CMD = New MySqlCommand(query, Conn)

            CMD.Parameters.AddWithValue("@id", txtKodeOPD.Text)
            CMD.Parameters.AddWithValue("@nama", txtNamaOPD.Text)
            CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            CMD.Parameters.AddWithValue("@telp", txtTelepon.Text)

            CMD.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data OPD berhasil disimpan")

            TampilData()
            Bersih()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data : " & ex.Message)
        End Try

    End Sub


    '========================
    ' UBAH
    '========================
    Private Sub btnUbah_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUbah.Click

        If txtKodeOPD.Text = "" Then
            MessageBox.Show("Pilih data dulu!")
            Exit Sub
        End If

        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim query As String = "UPDATE opd SET nama_opd=@nama, alamat=@alamat, no_telp=@telp WHERE id_opd=@id"

            CMD = New MySqlCommand(query, Conn)

            CMD.Parameters.AddWithValue("@id", txtKodeOPD.Text)
            CMD.Parameters.AddWithValue("@nama", txtNamaOPD.Text)
            CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            CMD.Parameters.AddWithValue("@telp", txtTelepon.Text)

            CMD.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data berhasil diubah")

            TampilData()
            Bersih()

        Catch ex As Exception
            MessageBox.Show("Gagal update : " & ex.Message)
        End Try

    End Sub


    '========================
    ' HAPUS
    '========================
    Private Sub btnHapus_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnHapus.Click

        If txtKodeOPD.Text = "" Then
            MessageBox.Show("Pilih data dulu!")
            Exit Sub
        End If

        If MessageBox.Show("Yakin ingin menghapus data?", "Konfirmasi",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim query As String = "DELETE FROM opd WHERE id_opd=@id"

            CMD = New MySqlCommand(query, Conn)
            CMD.Parameters.AddWithValue("@id", txtKodeOPD.Text)

            CMD.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data berhasil dihapus")

            TampilData()
            Bersih()

        Catch ex As Exception
            MessageBox.Show("Gagal hapus : " & ex.Message)
        End Try

    End Sub


    '========================
    ' BERSIHKAN BUTTON
    '========================
    Private Sub btnBersihkan_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBersihkan.Click
        Bersih()
    End Sub


    '========================
    ' REFRESH
    '========================
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        TampilData()
        Bersih()
    End Sub

End Class