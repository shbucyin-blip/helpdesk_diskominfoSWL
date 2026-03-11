﻿Imports MySql.Data.MySqlClient

Public Class FormLoginn
    ' ================= VARIABEL GLOBAL =================
    Private CMD As MySqlCommand
    Private DR As MySqlDataReader

    ' ================= PROperti untuk simpan data user =================
    Public Shared CurrentUserID As Integer = 0
    Public Shared CurrentUsername As String = ""
    Public Shared CurrentNamaLengkap As String = ""
    Public Shared CurrentRole As String = ""
    Public Shared CurrentStatus As String = ""

    ' ================= TOMBOL LOGIN =================
    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click

        ' Validasi input kosong
        If txtUsername.Text.Trim() = "" Then
            MessageBox.Show("Username tidak boleh kosong!", "Peringatan",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

        If txtPassword.Text.Trim() = "" Then
            MessageBox.Show("Password tidak boleh kosong!", "Peringatan",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Exit Sub
        End If

        ' Coba login ke database
        Try
            KoneksiDB()

            ' Query untuk cek user
            Dim query As String = "SELECT id_user, username, nama_lengkap, role, status, password 
                                 FROM users WHERE username = @username AND status = 'Aktif'"

            CMD = New MySqlCommand(query, Conn)
            CMD.Parameters.AddWithValue("@username", txtUsername.Text.Trim())

            DR = CMD.ExecuteReader()

            If DR.Read() Then
                ' Ambil data dari database
                Dim dbPassword As String = DR("password").ToString()
                Dim inputPassword As String = txtPassword.Text.Trim()

                ' Cek password (plain text - untuk production gunakan hashing)
                If dbPassword = inputPassword Then
                    ' Simpan data user ke variabel global
                    CurrentUserID = CInt(DR("id_user"))
                    CurrentUsername = DR("username").ToString()
                    CurrentNamaLengkap = DR("nama_lengkap").ToString()
                    CurrentRole = DR("role").ToString()
                    CurrentStatus = DR("status").ToString()

                    ' Tutup reader dulu
                    DR.Close()

                    ' Log aktivitas
                    LogAktivitas("Login ke sistem")

                    ' Feedback berhasil
                    MessageBox.Show("Login Berhasil!" & vbCrLf &
                                 "Selamat datang, " & CurrentNamaLengkap & vbCrLf &
                                 "Role: " & CurrentRole,
                                 "Informasi",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Information)

                    ' Buka menu utama
                    Dim menu As New FormMenuUtama
                    menu.Show()
                    Me.Hide()

                Else
                    MessageBox.Show("Password salah!", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtPassword.Clear()
                    txtPassword.Focus()
                End If

            Else
                MessageBox.Show("Username tidak ditemukan atau user tidak aktif!", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtUsername.Clear()
                txtPassword.Clear()
                txtUsername.Focus()
            End If

            DR.Close()
            Conn.Close()

        Catch ex As MySqlException
            MessageBox.Show("Kesalahan database: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Pastikan koneksi ditutup
            If Conn.State = ConnectionState.Open Then Conn.Close()
        End Try

    End Sub


    ' ================= LOG AKTIVITAS =================
    Private Sub LogAktivitas(ByVal aktivitas As String)
        Try
            KoneksiDB()
            Dim sql As String = "INSERT INTO log_aktivitas (id_user, aktivitas, ip_address) 
                               VALUES (@id, @aktivitas, @ip)"
            CMD = New MySqlCommand(sql, Conn)
            CMD.Parameters.AddWithValue("@id", CurrentUserID)
            CMD.Parameters.AddWithValue("@aktivitas", aktivitas)
            CMD.Parameters.AddWithValue("@ip", "localhost")
            CMD.ExecuteNonQuery()
            Conn.Close()
        Catch ex As Exception
            ' Abaikan jika log gagal
        End Try
    End Sub


    ' ================= TOMBOL CANCEL =================
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        If MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub


    ' ================= FORM LOAD =================
    Private Sub FormLoginn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Test koneksi database saat form load
        If Not TestConnection() Then
            MessageBox.Show("Tidak dapat terhubung ke database!" & vbCrLf &
                          "Mohon pastikan MySQL server berjalan.",
                          "Kesalahan Koneksi",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error)
        End If
    End Sub


    ' ================= EVENT TEXT CHANGED =================
    Private Sub txtUsername_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUsername.TextChanged
        ' Optional: tambahkan validasi real-time
    End Sub

    Private Sub txtPassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPassword.TextChanged
        ' Optional: tambahkan validasi real-time
    End Sub

    Private Sub lblJudul_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblJudul.Click
        ' Klik pada judul (tidak perlu diisi)
    End Sub


    ' ================= TEKAN ENTER PADA TEXTBOX =================
    Private Sub txtPassword_KeyPress(ByVal sender As Object, ByVal e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If e.KeyChar = Chr(13) Then ' Enter key
            btnLogin_Click(sender, e)
        End If
    End Sub

    Private Sub txtUsername_KeyPress(ByVal sender As Object, ByVal e As KeyPressEventArgs) Handles txtUsername.KeyPress
        If e.KeyChar = Chr(13) Then ' Enter key
            txtPassword.Focus()
        End If
    End Sub

End Class
