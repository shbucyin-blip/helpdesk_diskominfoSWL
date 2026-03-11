<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUpdateStatus
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.Panelkanan = New System.Windows.Forms.Panel()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.txtKeterangan = New System.Windows.Forms.TextBox()
        Me.lblKeterangan = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.txtKeluhan = New System.Windows.Forms.TextBox()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.txtPelapor = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblKeluhan = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.lblPelapor = New System.Windows.Forms.Label()
        Me.txtNoTiket = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panelkiri = New System.Windows.Forms.Panel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnCari = New System.Windows.Forms.Button()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblPencarianTiket = New System.Windows.Forms.Label()
        Me.PanelGride = New System.Windows.Forms.Panel()
        Me.dgvTiket = New System.Windows.Forms.DataGridView()
        Me.PanelHeader.SuspendLayout()
        Me.PanelMain.SuspendLayout()
        Me.Panelkanan.SuspendLayout()
        Me.Panelkiri.SuspendLayout()
        Me.PanelGride.SuspendLayout()
        CType(Me.dgvTiket, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.Color.RoyalBlue
        Me.PanelHeader.Controls.Add(Me.lblJudul)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(500, 70)
        Me.PanelHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudul.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(0, 0)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(307, 29)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "UPDATE STATUS TIKET"
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelMain
        '
        Me.PanelMain.Controls.Add(Me.Panelkanan)
        Me.PanelMain.Controls.Add(Me.Panelkiri)
        Me.PanelMain.Controls.Add(Me.PanelGride)
        Me.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(0, 70)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Size = New System.Drawing.Size(500, 451)
        Me.PanelMain.TabIndex = 1
        '
        'Panelkanan
        '
        Me.Panelkanan.Controls.Add(Me.btnUpdate)
        Me.Panelkanan.Controls.Add(Me.txtKeterangan)
        Me.Panelkanan.Controls.Add(Me.lblKeterangan)
        Me.Panelkanan.Controls.Add(Me.cmbStatus)
        Me.Panelkanan.Controls.Add(Me.txtKeluhan)
        Me.Panelkanan.Controls.Add(Me.dtpTanggal)
        Me.Panelkanan.Controls.Add(Me.txtPelapor)
        Me.Panelkanan.Controls.Add(Me.lblStatus)
        Me.Panelkanan.Controls.Add(Me.lblKeluhan)
        Me.Panelkanan.Controls.Add(Me.lblTanggal)
        Me.Panelkanan.Controls.Add(Me.lblPelapor)
        Me.Panelkanan.Controls.Add(Me.txtNoTiket)
        Me.Panelkanan.Controls.Add(Me.Label2)
        Me.Panelkanan.Controls.Add(Me.Label1)
        Me.Panelkanan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panelkanan.Location = New System.Drawing.Point(200, 0)
        Me.Panelkanan.Name = "Panelkanan"
        Me.Panelkanan.Size = New System.Drawing.Size(300, 351)
        Me.Panelkanan.TabIndex = 2
        '
        'btnUpdate
        '
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(65, 293)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 35)
        Me.btnUpdate.TabIndex = 13
        Me.btnUpdate.Text = "UPDATE"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'txtKeterangan
        '
        Me.txtKeterangan.Location = New System.Drawing.Point(108, 252)
        Me.txtKeterangan.Name = "txtKeterangan"
        Me.txtKeterangan.Size = New System.Drawing.Size(150, 20)
        Me.txtKeterangan.TabIndex = 12
        '
        'lblKeterangan
        '
        Me.lblKeterangan.AutoSize = True
        Me.lblKeterangan.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKeterangan.Location = New System.Drawing.Point(6, 259)
        Me.lblKeterangan.Name = "lblKeterangan"
        Me.lblKeterangan.Size = New System.Drawing.Size(91, 13)
        Me.lblKeterangan.TabIndex = 11
        Me.lblKeterangan.Text = "KETERANGAN"
        '
        'cmbStatus
        '
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"", "Proses", "Selesai"})
        Me.cmbStatus.Location = New System.Drawing.Point(108, 212)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(150, 21)
        Me.cmbStatus.TabIndex = 10
        '
        'txtKeluhan
        '
        Me.txtKeluhan.Location = New System.Drawing.Point(108, 173)
        Me.txtKeluhan.Name = "txtKeluhan"
        Me.txtKeluhan.Size = New System.Drawing.Size(150, 20)
        Me.txtKeluhan.TabIndex = 9
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Location = New System.Drawing.Point(108, 99)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(150, 20)
        Me.dtpTanggal.TabIndex = 8
        '
        'txtPelapor
        '
        Me.txtPelapor.Location = New System.Drawing.Point(108, 133)
        Me.txtPelapor.Name = "txtPelapor"
        Me.txtPelapor.Size = New System.Drawing.Size(150, 20)
        Me.txtPelapor.TabIndex = 7
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(6, 220)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(56, 13)
        Me.lblStatus.TabIndex = 6
        Me.lblStatus.Text = "STATUS"
        '
        'lblKeluhan
        '
        Me.lblKeluhan.AutoSize = True
        Me.lblKeluhan.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKeluhan.Location = New System.Drawing.Point(6, 180)
        Me.lblKeluhan.Name = "lblKeluhan"
        Me.lblKeluhan.Size = New System.Drawing.Size(65, 13)
        Me.lblKeluhan.TabIndex = 5
        Me.lblKeluhan.Text = "KELUHAN"
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTanggal.Location = New System.Drawing.Point(3, 99)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(65, 13)
        Me.lblTanggal.TabIndex = 4
        Me.lblTanggal.Text = "TANGGAL"
        '
        'lblPelapor
        '
        Me.lblPelapor.AutoSize = True
        Me.lblPelapor.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPelapor.Location = New System.Drawing.Point(6, 140)
        Me.lblPelapor.Name = "lblPelapor"
        Me.lblPelapor.Size = New System.Drawing.Size(64, 13)
        Me.lblPelapor.TabIndex = 3
        Me.lblPelapor.Text = "PELAPOR"
        '
        'txtNoTiket
        '
        Me.txtNoTiket.Location = New System.Drawing.Point(108, 60)
        Me.txtNoTiket.Name = "txtNoTiket"
        Me.txtNoTiket.Size = New System.Drawing.Size(150, 20)
        Me.txtNoTiket.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "NO TIKET"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(76, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DETAIL TIKET"
        '
        'Panelkiri
        '
        Me.Panelkiri.Controls.Add(Me.btnRefresh)
        Me.Panelkiri.Controls.Add(Me.btnCari)
        Me.Panelkiri.Controls.Add(Me.txtCari)
        Me.Panelkiri.Controls.Add(Me.lblPencarianTiket)
        Me.Panelkiri.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panelkiri.Location = New System.Drawing.Point(0, 0)
        Me.Panelkiri.Name = "Panelkiri"
        Me.Panelkiri.Size = New System.Drawing.Size(200, 351)
        Me.Panelkiri.TabIndex = 1
        '
        'btnRefresh
        '
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(20, 150)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(100, 43)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "REFRESH"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'btnCari
        '
        Me.btnCari.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCari.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCari.Location = New System.Drawing.Point(20, 100)
        Me.btnCari.Name = "btnCari"
        Me.btnCari.Size = New System.Drawing.Size(100, 40)
        Me.btnCari.TabIndex = 2
        Me.btnCari.Text = "CARI"
        Me.btnCari.UseVisualStyleBackColor = True
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(20, 60)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(100, 20)
        Me.txtCari.TabIndex = 1
        '
        'lblPencarianTiket
        '
        Me.lblPencarianTiket.AutoSize = True
        Me.lblPencarianTiket.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPencarianTiket.Location = New System.Drawing.Point(20, 20)
        Me.lblPencarianTiket.Name = "lblPencarianTiket"
        Me.lblPencarianTiket.Size = New System.Drawing.Size(118, 13)
        Me.lblPencarianTiket.TabIndex = 0
        Me.lblPencarianTiket.Text = "PENCARIAN TIKET"
        '
        'PanelGride
        '
        Me.PanelGride.Controls.Add(Me.dgvTiket)
        Me.PanelGride.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelGride.Location = New System.Drawing.Point(0, 351)
        Me.PanelGride.Name = "PanelGride"
        Me.PanelGride.Padding = New System.Windows.Forms.Padding(10)
        Me.PanelGride.Size = New System.Drawing.Size(500, 100)
        Me.PanelGride.TabIndex = 0
        '
        'dgvTiket
        '
        Me.dgvTiket.AllowUserToAddRows = False
        Me.dgvTiket.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTiket.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTiket.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTiket.Location = New System.Drawing.Point(10, 10)
        Me.dgvTiket.MultiSelect = False
        Me.dgvTiket.Name = "dgvTiket"
        Me.dgvTiket.ReadOnly = True
        Me.dgvTiket.RowHeadersVisible = False
        Me.dgvTiket.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTiket.Size = New System.Drawing.Size(480, 80)
        Me.dgvTiket.TabIndex = 0
        '
        'FormUpdateStatus
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(500, 521)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.PanelHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FormUpdateStatus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormUpdateStatus"
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        Me.PanelMain.ResumeLayout(False)
        Me.Panelkanan.ResumeLayout(False)
        Me.Panelkanan.PerformLayout()
        Me.Panelkiri.ResumeLayout(False)
        Me.Panelkiri.PerformLayout()
        Me.PanelGride.ResumeLayout(False)
        CType(Me.dgvTiket, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents PanelMain As System.Windows.Forms.Panel
    Friend WithEvents Panelkanan As System.Windows.Forms.Panel
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents txtKeterangan As System.Windows.Forms.TextBox
    Friend WithEvents lblKeterangan As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents txtKeluhan As System.Windows.Forms.TextBox
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtPelapor As System.Windows.Forms.TextBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblKeluhan As System.Windows.Forms.Label
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents lblPelapor As System.Windows.Forms.Label
    Friend WithEvents txtNoTiket As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panelkiri As System.Windows.Forms.Panel
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnCari As System.Windows.Forms.Button
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblPencarianTiket As System.Windows.Forms.Label
    Friend WithEvents PanelGride As System.Windows.Forms.Panel
    Friend WithEvents dgvTiket As System.Windows.Forms.DataGridView
End Class
