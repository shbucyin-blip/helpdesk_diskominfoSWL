﻿Imports MySql.Data.MySqlClient

Module ModuleKoneksi
    ' ================= CONFIGURATION =================
    ' Easily change these settings for different environments
    Private Const SERVER As String = "localhost"
    Private Const PORT As String = "3306"
    Private Const USER_ID As String = "root"
    Private Const PASSWORD As String = ""
    Private Const DATABASE As String = "db_helpdesk"

    ' ================= CONNECTION STRING =================
    Public ReadOnly Property ConnectionString As String
        Get
            Return $"server={SERVER};port={PORT};user id={USER_ID};password={PASSWORD};database={DATABASE};SslMode=none"
        End Get
    End Property

    ' ================= CONNECTION OBJECT =================
    Public Conn As MySqlConnection

    ' ================= CONNECT TO DATABASE =================
    Public Sub KoneksiDB()
        Try
            If Conn Is Nothing Then
                Conn = New MySqlConnection(ConnectionString)
            End If

            If Conn.State <> ConnectionState.Open Then
                Conn.Open()
            End If
        Catch ex As MySqlException
            MessageBox.Show("Koneksi ke database gagal!" & vbCrLf &
                          "Error: " & ex.Message & vbCrLf &
                          "Pastikan MySQL server sedang berjalan.",
                          "Kesalahan Koneksi",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message,
                          "Kesalahan",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error)
        End Try
    End Sub

    ' ================= TEST CONNECTION =================
    Public Function TestConnection() As Boolean
        Dim result As Boolean = False
        Try
            Using testConn As New MySqlConnection(ConnectionString)
                testConn.Open()
                result = True
            End Using
        Catch ex As Exception
            result = False
        End Try
        Return result
    End Function

    ' ================= CLOSE CONNECTION =================
    Public Sub CloseConnection()
        Try
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        Catch ex As Exception
            ' Ignore errors when closing
        End Try
    End Sub

    ' ================= GET CONNECTION (Singleton) =================
    Public Function GetConnection() As MySqlConnection
        If Conn Is Nothing Then
            Conn = New MySqlConnection(ConnectionString)
        End If

        If Conn.State <> ConnectionState.Open Then
            Try
                Conn.Open()
            Catch ex As Exception
                MessageBox.Show("Tidak dapat terhubung ke database: " & ex.Message,
                              "Kesalahan",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error)
            End Try
        End If

        Return Conn
    End Function
End Module
