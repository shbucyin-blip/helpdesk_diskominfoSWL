<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataTeknisi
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
        Me.PanelGride = New System.Windows.Forms.Panel()
        Me.dgvDtTeknisi = New System.Windows.Forms.DataGridView()
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblDataTeknisi = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.cbKeahlian = New System.Windows.Forms.ComboBox()
        Me.cbStatus = New System.Windows.Forms.ComboBox()
        Me.lblNamaTeknisi = New System.Windows.Forms.Label()
        Me.lblNoHp = New System.Windows.Forms.Label()
        Me.lblKeahlian = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.PanelInput = New System.Windows.Forms.Panel()
        Me.txtIdTeknisi = New System.Windows.Forms.TextBox()
        Me.lblIdTeknisi = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.PanelGride.SuspendLayout()
        CType(Me.dgvDtTeknisi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelHeader.SuspendLayout()
        Me.PanelInput.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelGride
        '
        Me.PanelGride.Controls.Add(Me.dgvDtTeknisi)
        Me.PanelGride.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelGride.Location = New System.Drawing.Point(0, 353)
        Me.PanelGride.Name = "PanelGride"
        Me.PanelGride.Size = New System.Drawing.Size(671, 184)
        Me.PanelGride.TabIndex = 2
        '
        'dgvDtTeknisi
        '
        Me.dgvDtTeknisi.AllowUserToAddRows = False
        Me.dgvDtTeknisi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDtTeknisi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDtTeknisi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDtTeknisi.Location = New System.Drawing.Point(0, 0)
        Me.dgvDtTeknisi.Name = "dgvDtTeknisi"
        Me.dgvDtTeknisi.ReadOnly = True
        Me.dgvDtTeknisi.Size = New System.Drawing.Size(671, 184)
        Me.dgvDtTeknisi.TabIndex = 0
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.SystemColors.Highlight
        Me.PanelHeader.Controls.Add(Me.Panel2)
        Me.PanelHeader.Controls.Add(Me.Panel1)
        Me.PanelHeader.Controls.Add(Me.lblDataTeknisi)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(671, 70)
        Me.PanelHeader.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.Location = New System.Drawing.Point(3, 106)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(172, 275)
        Me.Panel2.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(3, 106)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(217, 275)
        Me.Panel1.TabIndex = 1
        '
        'lblDataTeknisi
        '
        Me.lblDataTeknisi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDataTeknisi.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDataTeknisi.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblDataTeknisi.Location = New System.Drawing.Point(0, 0)
        Me.lblDataTeknisi.Name = "lblDataTeknisi"
        Me.lblDataTeknisi.Size = New System.Drawing.Size(671, 70)
        Me.lblDataTeknisi.TabIndex = 0
        Me.lblDataTeknisi.Text = "DATA TEKNISI"
        Me.lblDataTeknisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(154, 49)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(223, 20)
        Me.txtNama.TabIndex = 0
        '
        'txtNoHp
        '
        Me.txtNoHp.Location = New System.Drawing.Point(154, 90)
        Me.txtNoHp.Name = "txtNoHp"
        Me.txtNoHp.Size = New System.Drawing.Size(223, 20)
        Me.txtNoHp.TabIndex = 1
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(154, 126)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(223, 20)
        Me.txtEmail.TabIndex = 2
        '
        'cbKeahlian
        '
        Me.cbKeahlian.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbKeahlian.FormattingEnabled = True
        Me.cbKeahlian.Items.AddRange(New Object() {"Hardware", "Software", "Jaringan"})
        Me.cbKeahlian.Location = New System.Drawing.Point(154, 166)
        Me.cbKeahlian.Name = "cbKeahlian"
        Me.cbKeahlian.Size = New System.Drawing.Size(149, 21)
        Me.cbKeahlian.TabIndex = 3
        '
        'cbStatus
        '
        Me.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbStatus.FormattingEnabled = True
        Me.cbStatus.Items.AddRange(New Object() {"Aktif", "Tidak Aktif"})
        Me.cbStatus.Location = New System.Drawing.Point(154, 202)
        Me.cbStatus.Name = "cbStatus"
        Me.cbStatus.Size = New System.Drawing.Size(149, 21)
        Me.cbStatus.TabIndex = 4
        '
        'lblNamaTeknisi
        '
        Me.lblNamaTeknisi.AutoSize = True
        Me.lblNamaTeknisi.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaTeknisi.Location = New System.Drawing.Point(23, 56)
        Me.lblNamaTeknisi.Name = "lblNamaTeknisi"
        Me.lblNamaTeknisi.Size = New System.Drawing.Size(89, 13)
        Me.lblNamaTeknisi.TabIndex = 5
        Me.lblNamaTeknisi.Text = "NAMA TEKNIISI"
        '
        'lblNoHp
        '
        Me.lblNoHp.AutoSize = True
        Me.lblNoHp.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNoHp.Location = New System.Drawing.Point(23, 90)
        Me.lblNoHp.Name = "lblNoHp"
        Me.lblNoHp.Size = New System.Drawing.Size(42, 13)
        Me.lblNoHp.TabIndex = 6
        Me.lblNoHp.Text = "NO HP"
        '
        'lblKeahlian
        '
        Me.lblKeahlian.AutoSize = True
        Me.lblKeahlian.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKeahlian.Location = New System.Drawing.Point(23, 169)
        Me.lblKeahlian.Name = "lblKeahlian"
        Me.lblKeahlian.Size = New System.Drawing.Size(62, 13)
        Me.lblKeahlian.TabIndex = 7
        Me.lblKeahlian.Text = "KEAHLIAN"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.Location = New System.Drawing.Point(24, 126)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(41, 13)
        Me.lblEmail.TabIndex = 8
        Me.lblEmail.Text = "EMAIL"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(25, 205)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(45, 13)
        Me.lblStatus.TabIndex = 9
        Me.lblStatus.Text = "STATUS"
        '
        'btnSimpan
        '
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.Location = New System.Drawing.Point(78, 246)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(84, 23)
        Me.btnSimpan.TabIndex = 10
        Me.btnSimpan.Text = "SIMPAN"
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'btnUbah
        '
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUbah.Location = New System.Drawing.Point(195, 246)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(88, 23)
        Me.btnUbah.TabIndex = 11
        Me.btnUbah.Text = "UBAH"
        Me.btnUbah.UseVisualStyleBackColor = True
        '
        'btnHapus
        '
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHapus.Location = New System.Drawing.Point(327, 205)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(84, 23)
        Me.btnHapus.TabIndex = 12
        Me.btnHapus.Text = "HAPUS"
        Me.btnHapus.UseVisualStyleBackColor = True
        '
        'btnBersihkan
        '
        Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBersihkan.Location = New System.Drawing.Point(325, 246)
        Me.btnBersihkan.Name = "btnBersihkan"
        Me.btnBersihkan.Size = New System.Drawing.Size(86, 23)
        Me.btnBersihkan.TabIndex = 13
        Me.btnBersihkan.Text = "BERSIHKAN"
        Me.btnBersihkan.UseVisualStyleBackColor = True
        '
        'PanelInput
        '
        Me.PanelInput.Controls.Add(Me.btnRefresh)
        Me.PanelInput.Controls.Add(Me.txtIdTeknisi)
        Me.PanelInput.Controls.Add(Me.lblIdTeknisi)
        Me.PanelInput.Controls.Add(Me.btnBersihkan)
        Me.PanelInput.Controls.Add(Me.btnHapus)
        Me.PanelInput.Controls.Add(Me.btnUbah)
        Me.PanelInput.Controls.Add(Me.btnSimpan)
        Me.PanelInput.Controls.Add(Me.lblStatus)
        Me.PanelInput.Controls.Add(Me.lblEmail)
        Me.PanelInput.Controls.Add(Me.lblKeahlian)
        Me.PanelInput.Controls.Add(Me.lblNoHp)
        Me.PanelInput.Controls.Add(Me.lblNamaTeknisi)
        Me.PanelInput.Controls.Add(Me.cbStatus)
        Me.PanelInput.Controls.Add(Me.cbKeahlian)
        Me.PanelInput.Controls.Add(Me.txtEmail)
        Me.PanelInput.Controls.Add(Me.txtNoHp)
        Me.PanelInput.Controls.Add(Me.txtNama)
        Me.PanelInput.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelInput.Location = New System.Drawing.Point(0, 70)
        Me.PanelInput.Name = "PanelInput"
        Me.PanelInput.Size = New System.Drawing.Size(671, 283)
        Me.PanelInput.TabIndex = 1
        '
        'txtIdTeknisi
        '
        Me.txtIdTeknisi.Location = New System.Drawing.Point(154, 10)
        Me.txtIdTeknisi.Name = "txtIdTeknisi"
        Me.txtIdTeknisi.Size = New System.Drawing.Size(223, 20)
        Me.txtIdTeknisi.TabIndex = 15
        '
        'lblIdTeknisi
        '
        Me.lblIdTeknisi.AutoSize = True
        Me.lblIdTeknisi.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIdTeknisi.Location = New System.Drawing.Point(25, 13)
        Me.lblIdTeknisi.Name = "lblIdTeknisi"
        Me.lblIdTeknisi.Size = New System.Drawing.Size(61, 13)
        Me.lblIdTeknisi.TabIndex = 14
        Me.lblIdTeknisi.Text = "ID TEKNISI"
        '
        'btnRefresh
        '
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(327, 169)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(84, 23)
        Me.btnRefresh.TabIndex = 16
        Me.btnRefresh.Text = "REFRESH"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'FormDataTeknisi
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(671, 537)
        Me.Controls.Add(Me.PanelGride)
        Me.Controls.Add(Me.PanelInput)
        Me.Controls.Add(Me.PanelHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormDataTeknisi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormDataTeknisi"
        Me.PanelGride.ResumeLayout(False)
        CType(Me.dgvDtTeknisi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelInput.ResumeLayout(False)
        Me.PanelInput.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelGride As System.Windows.Forms.Panel
    Friend WithEvents dgvDtTeknisi As System.Windows.Forms.DataGridView
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblDataTeknisi As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents txtNoHp As System.Windows.Forms.TextBox
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents cbKeahlian As System.Windows.Forms.ComboBox
    Friend WithEvents cbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblNamaTeknisi As System.Windows.Forms.Label
    Friend WithEvents lblNoHp As System.Windows.Forms.Label
    Friend WithEvents lblKeahlian As System.Windows.Forms.Label
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnBersihkan As System.Windows.Forms.Button
    Friend WithEvents PanelInput As System.Windows.Forms.Panel
    Friend WithEvents txtIdTeknisi As System.Windows.Forms.TextBox
    Friend WithEvents lblIdTeknisi As System.Windows.Forms.Label
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
End Class
