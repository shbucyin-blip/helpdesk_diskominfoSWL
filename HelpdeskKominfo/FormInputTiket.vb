Imports MySql.Data.MySqlClient

Public Class FormInputTiket

    Dim CMD As MySqlCommand
    Dim DA As MySqlDataAdapter
    Dim DT As DataTable

    '========================
    ' FORM LOAD
    '========================
    Private Sub FormInputTiket_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        ' Test koneksi dulu
        If Not TestConnection() Then
            MessageBox.Show("Tidak dapat terhubung ke database!", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        KoneksiDB()

        TampilOPD()
        TampilTeknisi()
        GenerateNoTiket()

    End Sub


    '========================
    ' MENAMPILKAN DATA OPD
    '========================
    Sub TampilOPD()

        Try

            If Conn.State = ConnectionState.Closed Then Conn.Open()

            DA = New MySqlDataAdapter("SELECT id_opd, nama_opd FROM opd", Conn)
            DT = New DataTable
            DA.Fill(DT)

            cbOPD.DataSource = DT
            cbOPD.DisplayMember = "nama_opd"
            cbOPD.ValueMember = "id_opd"

            Conn.Close()

        Catch ex As Exception
            MsgBox("Gagal menampilkan data OPD : " & ex.Message)
        End Try

    End Sub


    '========================
    ' MENAMPILKAN DATA TEKNISI
    '========================
    Sub TampilTeknisi()

        Try

            If Conn.State = ConnectionState.Closed Then Conn.Open()

            DA = New MySqlDataAdapter("SELECT id_teknisi, nama_teknisi FROM teknisi WHERE status='Aktif'", Conn)
            DT = New DataTable
            DA.Fill(DT)

            cbTeknisi.DataSource = DT
            cbTeknisi.DisplayMember = "nama_teknisi"
            cbTeknisi.ValueMember = "id_teknisi"

            Conn.Close()

        Catch ex As Exception
            MsgBox("Gagal menampilkan data Teknisi : " & ex.Message)
        End Try

    End Sub


    '========================
    ' GENERATE NOMOR TIKET
    '========================
    Sub GenerateNoTiket()

        Try

            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim cmd As New MySqlCommand("SELECT no_tiket FROM tiket ORDER BY no_tiket DESC LIMIT 1", Conn)
            Dim rd As MySqlDataReader = cmd.ExecuteReader()

            Dim urutan As String
            Dim hitung As Integer

            If rd.Read() Then

                Dim nomor As String = rd("no_tiket").ToString()

                hitung = Val(Microsoft.VisualBasic.Right(nomor, 3)) + 1
                urutan = "TKT-" & Format(hitung, "000")

            Else

                urutan = "TKT-001"

            End If

            txtNoTket.Text = urutan

            rd.Close()
            Conn.Close()

        Catch ex As Exception
            MsgBox("Gagal membuat nomor tiket : " & ex.Message)
        End Try

    End Sub


    '========================
    ' TOMBOL SIMPAN
    '========================
    Private Sub btnSimpan_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSimpan.Click

        Try

            If txtJudul.Text = "" Or txtPelapor.Text = "" Then
                MsgBox("Data belum lengkap!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            If Conn.State = ConnectionState.Closed Then Conn.Open()

            Dim sql As String = "INSERT INTO tiket (no_tiket, judul, tanggal, pelapor, id_opd, id_teknisi, status) " &
                                "VALUES (@no,@judul,@tgl,@pelapor,@opd,@teknisi,@status)"

            CMD = New MySqlCommand(sql, Conn)

            CMD.Parameters.AddWithValue("@no", txtNoTket.Text)
            CMD.Parameters.AddWithValue("@judul", txtJudul.Text)
            CMD.Parameters.AddWithValue("@tgl", dtTanggal.Value)
            CMD.Parameters.AddWithValue("@pelapor", txtPelapor.Text)

            'INI YANG MEMBUAT RELASI
            CMD.Parameters.AddWithValue("@opd", cbOPD.SelectedValue)
            CMD.Parameters.AddWithValue("@teknisi", cbTeknisi.SelectedValue)

            CMD.Parameters.AddWithValue("@status", "OPEN")

            CMD.ExecuteNonQuery()

            MsgBox("Data tiket berhasil disimpan!", MsgBoxStyle.Information)

            Conn.Close()

            Bersih()
            GenerateNoTiket()

        Catch ex As Exception
            MsgBox("Gagal menyimpan data : " & ex.Message)
        End Try

    End Sub


    '========================
    ' MEMBERSIHKAN FORM
    '========================
    Sub Bersih()

        txtJudul.Clear()
        txtPelapor.Clear()

        cbOPD.SelectedIndex = -1
        cbTeknisi.SelectedIndex = -1

        dtTanggal.Value = Date.Now

    End Sub


    '========================
    ' EVENT TEXT KELUHAN
    '========================
    Private Sub KELUHAN_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KELUHAN.TextChanged

    End Sub


    '========================
    ' PANEL BODY
    '========================
    Private Sub PanelBody_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelBody.Paint

    End Sub

    Private Sub cbTeknisi_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbTeknisi.SelectedIndexChanged

    End Sub


    Private Sub btnRefresh_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        TampilTeknisi()
    End Sub
End Class