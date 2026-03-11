Imports MySql.Data.MySqlClient

Public Class FormDataTeknisi

    '========================
    ' DEKLARASI GLOBAL
    '========================
    ' Use global connection from ModuleKoneksi (Conn is declared in ModuleKoneksi)
    Dim Cmd As MySqlCommand
    Dim Da As MySqlDataAdapter
    Dim Dt As DataTable

    '========================
    ' KONEKSI DATABASE
    '========================
    ' Using centralized KoneksiDB() from ModuleKoneksi


    '========================
    ' ID TEKNISI OTOMATIS
    '========================
    Sub IDOtomatis()

        Try
            KoneksiDB()

            Dim urutan As String
            Dim hitung As Long

            Cmd = New MySqlCommand("SELECT id_teknisi FROM teknisi ORDER BY id_teknisi DESC LIMIT 1", Conn)
            urutan = Cmd.ExecuteScalar()

            If urutan = "" Or urutan Is Nothing Then
                urutan = "TK001"
            Else
                hitung = Microsoft.VisualBasic.Right(urutan, 3) + 1
                urutan = "TK" & Microsoft.VisualBasic.Right("000" & hitung, 3)
            End If

            txtIdTeknisi.Text = urutan

        Catch ex As Exception
            MsgBox("Error ID otomatis: " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub


    '========================
    ' TAMPILKAN DATA KE GRID
    '========================
    Sub TampilTeknisi()
        Try
            KoneksiDB()

            Dim query As String = "SELECT id_teknisi, nama_teknisi, no_hp, email, keahlian, `status` FROM teknisi ORDER BY id_teknisi ASC"

            Da = New MySqlDataAdapter(query, Conn)
            Dt = New DataTable
            Da.Fill(Dt)

            dgvDtTeknisi.DataSource = Dt

            dgvDtTeknisi.Columns(0).HeaderText = "ID"
            dgvDtTeknisi.Columns(1).HeaderText = "Nama Teknisi"
            dgvDtTeknisi.Columns(2).HeaderText = "No HP"
            dgvDtTeknisi.Columns(3).HeaderText = "Email"
            dgvDtTeknisi.Columns(4).HeaderText = "Keahlian"
            dgvDtTeknisi.Columns(5).HeaderText = "Status"

            dgvDtTeknisi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvDtTeknisi.ColumnHeadersHeight = 35

            dgvDtTeknisi.EnableHeadersVisualStyles = False
            dgvDtTeknisi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204)
            dgvDtTeknisi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgvDtTeknisi.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

            dgvDtTeknisi.DefaultCellStyle.Font = New Font("Segoe UI", 10)

            dgvDtTeknisi.ReadOnly = True
            dgvDtTeknisi.AllowUserToAddRows = False
            dgvDtTeknisi.RowHeadersVisible = False
            dgvDtTeknisi.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        Catch ex As Exception
            MsgBox("Gagal menampilkan data: " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub


    '========================
    ' BERSIHKAN FORM
    '========================
    Sub Bersihkan()

        txtNama.Clear()
        txtNoHp.Clear()
        txtEmail.Clear()

        cbKeahlian.SelectedIndex = -1
        cbStatus.SelectedIndex = -1

        txtNama.Focus()

        IDOtomatis()

    End Sub


    '========================
    ' KLIK DATA GRID
    '========================
    Private Sub dgvDtTeknisi_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvDtTeknisi.CellClick

        If e.RowIndex >= 0 Then

            txtIdTeknisi.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtNama.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(1).Value.ToString()
            txtNoHp.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(2).Value.ToString()
            txtEmail.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(3).Value.ToString()
            cbKeahlian.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(4).Value.ToString()
            cbStatus.Text = dgvDtTeknisi.Rows(e.RowIndex).Cells(5).Value.ToString()

        End If

    End Sub


    '========================
    ' FORM LOAD
    '========================
    Private Sub FormDataTeknisi_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        cbStatus.Items.Clear()
        cbStatus.Items.Add("Aktif")
        cbStatus.Items.Add("Nonaktif")

        cbKeahlian.Items.Clear()
        cbKeahlian.Items.Add("Jaringan")
        cbKeahlian.Items.Add("Hardware")
        cbKeahlian.Items.Add("Software")

        TampilTeknisi()
        IDOtomatis()

    End Sub


    '========================
    ' SIMPAN
    '========================
    Private Sub btnSimpan_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSimpan.Click

        If txtNama.Text = "" Or txtNoHp.Text = "" Or txtEmail.Text = "" _
        Or cbKeahlian.Text = "" Or cbStatus.Text = "" Then

            MsgBox("Lengkapi semua data teknisi", MsgBoxStyle.Exclamation)
            Exit Sub

        End If

        Try
            KoneksiDB()

            Dim query As String = "INSERT INTO teknisi VALUES (@id,@nama,@hp,@email,@keahlian,@status)"

            Cmd = New MySqlCommand(query, Conn)

            Cmd.Parameters.AddWithValue("@id", txtIdTeknisi.Text)
            Cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            Cmd.Parameters.AddWithValue("@hp", txtNoHp.Text)
            Cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            Cmd.Parameters.AddWithValue("@keahlian", cbKeahlian.Text)
            Cmd.Parameters.AddWithValue("@status", cbStatus.Text)

            Cmd.ExecuteNonQuery()

            MsgBox("Data teknisi berhasil disimpan")

            TampilTeknisi()
            Bersihkan()

        Catch ex As Exception
            MsgBox("Error simpan: " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub


    '========================
    ' UBAH
    '========================
    Private Sub btnUbah_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUbah.Click

        If txtIdTeknisi.Text = "" Then
            MsgBox("Pilih data teknisi dari tabel")
            Exit Sub
        End If

        Try
            KoneksiDB()

            Dim query As String = "UPDATE teknisi SET " &
                                  "nama_teknisi=@nama," &
                                  "no_hp=@hp," &
                                  "email=@email," &
                                  "keahlian=@keahlian," &
                                  "`status`=@status " &
                                  "WHERE id_teknisi=@id"

            Cmd = New MySqlCommand(query, Conn)

            Cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            Cmd.Parameters.AddWithValue("@hp", txtNoHp.Text)
            Cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            Cmd.Parameters.AddWithValue("@keahlian", cbKeahlian.Text)
            Cmd.Parameters.AddWithValue("@status", cbStatus.Text)
            Cmd.Parameters.AddWithValue("@id", txtIdTeknisi.Text)

            Cmd.ExecuteNonQuery()

            MsgBox("Data teknisi berhasil diubah")

            TampilTeknisi()
            Bersihkan()

        Catch ex As Exception
            MsgBox("Error ubah: " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub


    '========================
    ' HAPUS
    '========================
    Private Sub btnHapus_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnHapus.Click

        If txtIdTeknisi.Text = "" Then
            MsgBox("Pilih data teknisi yang akan dihapus")
            Exit Sub
        End If

        If MsgBox("Yakin ingin menghapus data ini?",
                  MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            KoneksiDB()

            Cmd = New MySqlCommand("DELETE FROM teknisi WHERE id_teknisi=@id", Conn)
            Cmd.Parameters.AddWithValue("@id", txtIdTeknisi.Text)

            Cmd.ExecuteNonQuery()

            MsgBox("Data teknisi berhasil dihapus")

            TampilTeknisi()
            Bersihkan()

        Catch ex As Exception
            MsgBox("Error hapus: " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub


    '========================
    ' REFRESH
    '========================
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        TampilTeknisi()
        Bersihkan()
    End Sub

End Class