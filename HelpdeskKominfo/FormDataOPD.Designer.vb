<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataOPD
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
        Me.PanelHEADER = New System.Windows.Forms.Panel()
        Me.lblDataOPD = New System.Windows.Forms.Label()
        Me.Panelbody = New System.Windows.Forms.Panel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.PanelDatagride = New System.Windows.Forms.Panel()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.lblTelepon = New System.Windows.Forms.Label()
        Me.txtTelepon = New System.Windows.Forms.TextBox()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.txtNamaOPD = New System.Windows.Forms.TextBox()
        Me.txtKodeOPD = New System.Windows.Forms.TextBox()
        Me.lblNamaOPD = New System.Windows.Forms.Label()
        Me.lblKodeOPD = New System.Windows.Forms.Label()
        Me.dgvOPD = New System.Windows.Forms.DataGridView()
        Me.PanelHEADER.SuspendLayout()
        Me.Panelbody.SuspendLayout()
        CType(Me.dgvOPD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelHEADER
        '
        Me.PanelHEADER.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.PanelHEADER.Controls.Add(Me.lblDataOPD)
        Me.PanelHEADER.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHEADER.Location = New System.Drawing.Point(0, 0)
        Me.PanelHEADER.Name = "PanelHEADER"
        Me.PanelHEADER.Size = New System.Drawing.Size(743, 100)
        Me.PanelHEADER.TabIndex = 10
        '
        'lblDataOPD
        '
        Me.lblDataOPD.AutoSize = True
        Me.lblDataOPD.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDataOPD.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblDataOPD.Location = New System.Drawing.Point(117, 43)
        Me.lblDataOPD.Name = "lblDataOPD"
        Me.lblDataOPD.Size = New System.Drawing.Size(106, 25)
        Me.lblDataOPD.TabIndex = 0
        Me.lblDataOPD.Text = "DATA OPD"
        '
        'Panelbody
        '
        Me.Panelbody.Controls.Add(Me.btnRefresh)
        Me.Panelbody.Controls.Add(Me.PanelDatagride)
        Me.Panelbody.Controls.Add(Me.btnBersihkan)
        Me.Panelbody.Controls.Add(Me.btnHapus)
        Me.Panelbody.Controls.Add(Me.btnUbah)
        Me.Panelbody.Controls.Add(Me.btnSimpan)
        Me.Panelbody.Controls.Add(Me.lblTelepon)
        Me.Panelbody.Controls.Add(Me.txtTelepon)
        Me.Panelbody.Controls.Add(Me.txtAlamat)
        Me.Panelbody.Controls.Add(Me.lblAlamat)
        Me.Panelbody.Controls.Add(Me.txtNamaOPD)
        Me.Panelbody.Controls.Add(Me.txtKodeOPD)
        Me.Panelbody.Controls.Add(Me.lblNamaOPD)
        Me.Panelbody.Controls.Add(Me.lblKodeOPD)
        Me.Panelbody.Location = New System.Drawing.Point(0, 100)
        Me.Panelbody.Name = "Panelbody"
        Me.Panelbody.Size = New System.Drawing.Size(743, 362)
        Me.Panelbody.TabIndex = 11
        '
        'btnRefresh
        '
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(358, 154)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(91, 30)
        Me.btnRefresh.TabIndex = 17
        Me.btnRefresh.Text = "REFRESH"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'PanelDatagride
        '
        Me.PanelDatagride.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelDatagride.Location = New System.Drawing.Point(0, 244)
        Me.PanelDatagride.Name = "PanelDatagride"
        Me.PanelDatagride.Size = New System.Drawing.Size(743, 118)
        Me.PanelDatagride.TabIndex = 13
        '
        'btnBersihkan
        '
        Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBersihkan.Location = New System.Drawing.Point(235, 208)
        Me.btnBersihkan.Name = "btnBersihkan"
        Me.btnBersihkan.Size = New System.Drawing.Size(90, 30)
        Me.btnBersihkan.TabIndex = 11
        Me.btnBersihkan.Text = "BERSIHKAN"
        Me.btnBersihkan.UseVisualStyleBackColor = True
        '
        'btnHapus
        '
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHapus.Location = New System.Drawing.Point(358, 208)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(91, 30)
        Me.btnHapus.TabIndex = 10
        Me.btnHapus.Text = "HAPUS"
        Me.btnHapus.UseVisualStyleBackColor = True
        '
        'btnUbah
        '
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUbah.Location = New System.Drawing.Point(122, 208)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(90, 30)
        Me.btnUbah.TabIndex = 9
        Me.btnUbah.Text = "UBAH"
        Me.btnUbah.UseVisualStyleBackColor = True
        '
        'btnSimpan
        '
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.Location = New System.Drawing.Point(12, 208)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(90, 30)
        Me.btnSimpan.TabIndex = 8
        Me.btnSimpan.Text = "SIMPAN"
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'lblTelepon
        '
        Me.lblTelepon.AutoSize = True
        Me.lblTelepon.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTelepon.Location = New System.Drawing.Point(34, 154)
        Me.lblTelepon.Name = "lblTelepon"
        Me.lblTelepon.Size = New System.Drawing.Size(64, 13)
        Me.lblTelepon.TabIndex = 7
        Me.lblTelepon.Text = "TELEPON"
        '
        'txtTelepon
        '
        Me.txtTelepon.Location = New System.Drawing.Point(122, 151)
        Me.txtTelepon.Name = "txtTelepon"
        Me.txtTelepon.Size = New System.Drawing.Size(226, 20)
        Me.txtTelepon.TabIndex = 6
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(122, 112)
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(226, 20)
        Me.txtAlamat.TabIndex = 5
        '
        'lblAlamat
        '
        Me.lblAlamat.AutoSize = True
        Me.lblAlamat.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAlamat.Location = New System.Drawing.Point(34, 112)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Size = New System.Drawing.Size(56, 13)
        Me.lblAlamat.TabIndex = 4
        Me.lblAlamat.Text = "ALAMAT"
        '
        'txtNamaOPD
        '
        Me.txtNamaOPD.Location = New System.Drawing.Point(122, 74)
        Me.txtNamaOPD.Name = "txtNamaOPD"
        Me.txtNamaOPD.Size = New System.Drawing.Size(226, 20)
        Me.txtNamaOPD.TabIndex = 3
        '
        'txtKodeOPD
        '
        Me.txtKodeOPD.Location = New System.Drawing.Point(122, 33)
        Me.txtKodeOPD.Name = "txtKodeOPD"
        Me.txtKodeOPD.Size = New System.Drawing.Size(164, 20)
        Me.txtKodeOPD.TabIndex = 2
        '
        'lblNamaOPD
        '
        Me.lblNamaOPD.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaOPD.Location = New System.Drawing.Point(34, 74)
        Me.lblNamaOPD.Name = "lblNamaOPD"
        Me.lblNamaOPD.Size = New System.Drawing.Size(64, 13)
        Me.lblNamaOPD.TabIndex = 1
        Me.lblNamaOPD.Text = "NAMA OPD"
        '
        'lblKodeOPD
        '
        Me.lblKodeOPD.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKodeOPD.Location = New System.Drawing.Point(34, 33)
        Me.lblKodeOPD.Name = "lblKodeOPD"
        Me.lblKodeOPD.Size = New System.Drawing.Size(63, 13)
        Me.lblKodeOPD.TabIndex = 0
        Me.lblKodeOPD.Text = "KODE OPD"
        '
        'dgvOPD
        '
        Me.dgvOPD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOPD.Location = New System.Drawing.Point(0, 386)
        Me.dgvOPD.Name = "dgvOPD"
        Me.dgvOPD.ReadOnly = True
        Me.dgvOPD.Size = New System.Drawing.Size(743, 146)
        Me.dgvOPD.TabIndex = 12
        '
        'FormDataOPD
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(743, 526)
        Me.Controls.Add(Me.dgvOPD)
        Me.Controls.Add(Me.Panelbody)
        Me.Controls.Add(Me.PanelHEADER)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "FormDataOPD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormDataOPD"
        Me.PanelHEADER.ResumeLayout(False)
        Me.PanelHEADER.PerformLayout()
        Me.Panelbody.ResumeLayout(False)
        Me.Panelbody.PerformLayout()
        CType(Me.dgvOPD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelHEADER As System.Windows.Forms.Panel
    Friend WithEvents lblDataOPD As System.Windows.Forms.Label
    Friend WithEvents Panelbody As System.Windows.Forms.Panel
    Friend WithEvents btnBersihkan As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents lblTelepon As System.Windows.Forms.Label
    Friend WithEvents txtTelepon As System.Windows.Forms.TextBox
    Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
    Friend WithEvents lblAlamat As System.Windows.Forms.Label
    Friend WithEvents txtNamaOPD As System.Windows.Forms.TextBox
    Friend WithEvents txtKodeOPD As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaOPD As System.Windows.Forms.Label
    Friend WithEvents lblKodeOPD As System.Windows.Forms.Label
    Friend WithEvents dgvOPD As System.Windows.Forms.DataGridView
    Friend WithEvents PanelDatagride As System.Windows.Forms.Panel
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
End Class
