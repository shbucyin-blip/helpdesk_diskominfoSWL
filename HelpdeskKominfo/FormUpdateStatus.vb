﻿Imports MySql.Data.MySqlClient

Public Class FormUpdateStatus

    ' ====== DEKLARASI GLOBAL ======
    Dim CMD As MySqlCommand
    Dim DR As MySqlDataReader
    Dim da As MySqlDataAdapter
    Dim ds As DataSet

    ' ====== KONEKSI DATABASE (Menggunakan modul koneksi) ======
    Sub Koneksi()
        KoneksiDB()
    End Sub

    ' ====== LOAD DATA + FORMAT GRID ======
    Sub LoadData()
        Try
            Koneksi()
            da = New MySqlDataAdapter("SELECT id_tiket, no_tiket, judul, pelapor, status, tanggal FROM tiket ORDER BY tanggal DESC", Conn)
            ds = New DataSet
            da.Fill(ds, "tiket")
            dgvTiket.DataSource = ds.Tables("tiket")

            ' ===== FORMAT DATAGRID AGAR RAPI =====
            With dgvTiket
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                .DefaultCellStyle.Font = New Font("Segoe UI", 10)
                .RowTemplate.Height = 30
                .AllowUserToAddRows = False
                .ReadOnly = True
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .EnableHeadersVisualStyles = False
                .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
                .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                .AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
                .BorderStyle = BorderStyle.None
            End With

        Catch ex As Exception
            MessageBox.Show("Gagal Load Data: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== FORM LOAD ======
    Private Sub FormUpdateStatus_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        LoadData()

        ' Isi Combo Status
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("PROSES")
        cmbStatus.Items.Add("SELESAI")
        cmbStatus.Items.Add("PENDING")
    End Sub

    ' ====== KLIK DATAGRID ======
    Private Sub dgvTiket_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvTiket.CellClick
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow = dgvTiket.Rows(e.RowIndex)

                txtNoTiket.Text = row.Cells("id_tiket").Value.ToString()
                dtpTanggal.Value = Convert.ToDateTime(row.Cells("tanggal").Value)
                txtPelapor.Text = row.Cells("pelapor").Value.ToString()
                txtKeluhan.Text = row.Cells("judul").Value.ToString()
                cmbStatus.Text = row.Cells("status").Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====== CARI TIKET ======
    Private Sub btnCari_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCari.Click

        If txtCari.Text = "" Then
            MsgBox("Masukkan No Tiket atau ID Tiket")
            Exit Sub
        End If

        Try
            Koneksi()
            CMD = New MySqlCommand("SELECT * FROM tikets WHERE no_tiket=@no OR id_tiket=@id", Conn)
            CMD.Parameters.AddWithValue("@no", txtCari.Text)
            CMD.Parameters.AddWithValue("@id", txtCari.Text)

            DR = CMD.ExecuteReader()

            If DR.Read() Then
                txtNoTiket.Text = DR("id_tiket").ToString()
                dtpTanggal.Value = Convert.ToDateTime(DR("tanggal"))
                txtPelapor.Text = DR("pelapor").ToString()
                txtKeluhan.Text = DR("judul").ToString()
                cmbStatus.Text = DR("status").ToString()
                txtKeterangan.Text = DR("keterangan").ToString()
            Else
                MsgBox("Tiket tidak ditemukan")
            End If

            DR.Close()

        Catch ex As Exception
            MsgBox("Error cari tiket: " & ex.Message, "Error",
                  MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== UPDATE STATUS ======
    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click

        If txtNoTiket.Text = "" Then
            MsgBox("Pilih atau cari tiket terlebih dahulu")
            Exit Sub
        End If

        If cmbStatus.Text = "" Then
            MsgBox("Pilih status tiket")
            Exit Sub
        End If

        Try
            Koneksi()
            
            Dim tglSelesai As Object = DBNull.Value
            If cmbStatus.Text = "SELESAI" Then
                tglSelesai = DateTime.Now
            End If

            CMD = New MySqlCommand("UPDATE tikets SET status=@status, keterangan=@ket, tgl_selesai=@tgl_selesai WHERE id_tiket=@id", Conn)
            CMD.Parameters.AddWithValue("@status", cmbStatus.Text)
            CMD.Parameters.AddWithValue("@ket", txtKeterangan.Text)
            CMD.Parameters.AddWithValue("@tgl_selesai", tglSelesai)
            CMD.Parameters.AddWithValue("@id", txtNoTiket.Text)

            CMD.ExecuteNonQuery()

            MsgBox("Status tiket berhasil diperbarui", MsgBoxStyle.Information)

            LoadData()
            Bersihkan()

        Catch ex As Exception
            MsgBox("Error update: " & ex.Message, "Error",
                  MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== BERSIHKAN FORM ======
    Sub Bersihkan()
        txtCari.Clear()
        txtNoTiket.Clear()
        txtPelapor.Clear()
        txtKeluhan.Clear()
        txtKeterangan.Clear()
        cmbStatus.SelectedIndex = -1
        dtpTanggal.Value = Date.Now
        txtCari.Focus()
    End Sub

    ' ====== REFRESH ======
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        Bersihkan()
        LoadData()
    End Sub

    Private Sub cmbStatus_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Panelkiri_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panelkiri.Paint

    End Sub
End Class


