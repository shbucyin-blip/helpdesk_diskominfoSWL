﻿Public Class FormMenuUtama

    ' ================= BUKA FORM DALAM PANEL =================
    Sub BukaForm(ByVal frm As Form)

        PanelKonten.Controls.Clear()

        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill

        PanelKonten.Controls.Add(frm)
        frm.Show()

    End Sub


    ' ================= TAMPILKAN INFO USER =================
    Sub TampilkanInfoUser()
        lblUser.Text = FormLoginn.CurrentNamaLengkap
        lblRole.Text = FormLoginn.CurrentRole
    End Sub


    ' ================= DASHBOARD =================
    Private Sub btnDashboard_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormDashboard
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= MONITORING =================
    Private Sub btnMonitoring_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormMonitoringTiket
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= INPUT TIKET =================
    Private Sub btnInputTiket_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormInputTiket
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= UPDATE STATUS =================
    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormUpdateStatus
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= DATA TEKNISI =================
    Private Sub btnTeknisi_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormDataTeknisi
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= DATA OPD =================
    Private Sub btnOPD_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormDataOPD
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= LAPORAN =================
    Private Sub btnLaporan_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As New FormLaporan
        frm.Show()
        Me.Hide()
    End Sub

    ' ================= LOG OUT =================
    Private Sub btnLogout_Click(ByVal sender As Object, ByVal e As EventArgs)
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            FormLoginn.CurrentUserID = 0
            FormLoginn.CurrentUsername = ""
            FormLoginn.CurrentNamaLengkap = ""
            FormLoginn.CurrentRole = ""
            FormLoginn.CurrentStatus = ""
            
            FormLoginn.Show()
            Me.Close()
        End If
    End Sub


    ' ================= FORM LOAD =================
    Private Sub FormMenuUtama_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TampilkanInfoUser()
    End Sub


    ' ================= EVENT LAIN =================
    Private Sub PanelKonten_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelKonten.Paint

    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        BukaForm(FormLaporan)
    End Sub

    Private Sub btndsbrd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndsbrd.Click
        BukaForm(FormDashboard)
    End Sub

    Private Sub btnInputTiket_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInputTiket.Click
        BukaForm(FormInputTiket)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        BukaForm(FormMonitoringTiket)
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        BukaForm(FormUpdateStatus)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        BukaForm(FormDataTeknisi)
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        BukaForm(FormDataOPD)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            FormLoginn.CurrentUserID = 0
            FormLoginn.CurrentUsername = ""
            FormLoginn.CurrentNamaLengkap = ""
            FormLoginn.CurrentRole = ""
            FormLoginn.CurrentStatus = ""
            FormLoginn.Show()
            Me.Close()
        End If
    End Sub

    Private Sub PanelMenu_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelMenu.Paint

    End Sub

    Private Sub ChartTiket_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class
