<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormInputTiket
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
        Me.PanelBody = New System.Windows.Forms.Panel()
        Me.lblJudull = New System.Windows.Forms.Label()
        Me.txtJudul = New System.Windows.Forms.TextBox()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.KELUHAN = New System.Windows.Forms.RichTextBox()
        Me.cbTeknisi = New System.Windows.Forms.ComboBox()
        Me.lblTeknisi = New System.Windows.Forms.Label()
        Me.cbOPD = New System.Windows.Forms.ComboBox()
        Me.lblOPD = New System.Windows.Forms.Label()
        Me.txtPelapor = New System.Windows.Forms.TextBox()
        Me.lblPelapor = New System.Windows.Forms.Label()
        Me.dtTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.txtNoTket = New System.Windows.Forms.TextBox()
        Me.lblNoTiket = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.PanelHeader.SuspendLayout()
        Me.PanelBody.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.SystemColors.Highlight
        Me.PanelHeader.Controls.Add(Me.lblJudul)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(799, 100)
        Me.PanelHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(131, 47)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(134, 24)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "INPUT TIKET"
        '
        'PanelBody
        '
        Me.PanelBody.Controls.Add(Me.btnRefresh)
        Me.PanelBody.Controls.Add(Me.lblJudull)
        Me.PanelBody.Controls.Add(Me.txtJudul)
        Me.PanelBody.Controls.Add(Me.btnSimpan)
        Me.PanelBody.Controls.Add(Me.KELUHAN)
        Me.PanelBody.Controls.Add(Me.cbTeknisi)
        Me.PanelBody.Controls.Add(Me.lblTeknisi)
        Me.PanelBody.Controls.Add(Me.cbOPD)
        Me.PanelBody.Controls.Add(Me.lblOPD)
        Me.PanelBody.Controls.Add(Me.txtPelapor)
        Me.PanelBody.Controls.Add(Me.lblPelapor)
        Me.PanelBody.Controls.Add(Me.dtTanggal)
        Me.PanelBody.Controls.Add(Me.lblTanggal)
        Me.PanelBody.Controls.Add(Me.txtNoTket)
        Me.PanelBody.Controls.Add(Me.lblNoTiket)
        Me.PanelBody.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelBody.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelBody.Location = New System.Drawing.Point(0, 100)
        Me.PanelBody.Name = "PanelBody"
        Me.PanelBody.Size = New System.Drawing.Size(799, 409)
        Me.PanelBody.TabIndex = 1
        '
        'lblJudull
        '
        Me.lblJudull.AutoSize = True
        Me.lblJudull.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudull.Location = New System.Drawing.Point(10, 55)
        Me.lblJudull.Name = "lblJudull"
        Me.lblJudull.Size = New System.Drawing.Size(49, 17)
        Me.lblJudull.TabIndex = 15
        Me.lblJudull.Text = "JUDUL"
        '
        'txtJudul
        '
        Me.txtJudul.Location = New System.Drawing.Point(83, 55)
        Me.txtJudul.Name = "txtJudul"
        Me.txtJudul.Size = New System.Drawing.Size(497, 25)
        Me.txtJudul.TabIndex = 14
        '
        'btnSimpan
        '
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Location = New System.Drawing.Point(83, 328)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(75, 40)
        Me.btnSimpan.TabIndex = 13
        Me.btnSimpan.Text = "SIMPAN"
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'KELUHAN
        '
        Me.KELUHAN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.KELUHAN.Location = New System.Drawing.Point(611, 13)
        Me.KELUHAN.Name = "KELUHAN"
        Me.KELUHAN.Size = New System.Drawing.Size(176, 289)
        Me.KELUHAN.TabIndex = 12
        Me.KELUHAN.Text = ""
        '
        'cbTeknisi
        '
        Me.cbTeknisi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbTeknisi.FormattingEnabled = True
        Me.cbTeknisi.Items.AddRange(New Object() {"SUHEN", "FAJRI ", "ARII"})
        Me.cbTeknisi.Location = New System.Drawing.Point(83, 247)
        Me.cbTeknisi.Name = "cbTeknisi"
        Me.cbTeknisi.Size = New System.Drawing.Size(190, 25)
        Me.cbTeknisi.TabIndex = 9
        '
        'lblTeknisi
        '
        Me.lblTeknisi.AutoSize = True
        Me.lblTeknisi.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeknisi.Location = New System.Drawing.Point(13, 247)
        Me.lblTeknisi.Name = "lblTeknisi"
        Me.lblTeknisi.Size = New System.Drawing.Size(56, 17)
        Me.lblTeknisi.TabIndex = 8
        Me.lblTeknisi.Text = "TEKNISI"
        '
        'cbOPD
        '
        Me.cbOPD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbOPD.FormattingEnabled = True
        Me.cbOPD.Items.AddRange(New Object() {"Kecamatan Barangin", "Kecamatan Talawi", "Kecamatan Lembah Segar", "Kecamatan Silungkang"})
        Me.cbOPD.Location = New System.Drawing.Point(87, 183)
        Me.cbOPD.Name = "cbOPD"
        Me.cbOPD.Size = New System.Drawing.Size(186, 25)
        Me.cbOPD.TabIndex = 7
        '
        'lblOPD
        '
        Me.lblOPD.AutoSize = True
        Me.lblOPD.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOPD.Location = New System.Drawing.Point(14, 191)
        Me.lblOPD.Name = "lblOPD"
        Me.lblOPD.Size = New System.Drawing.Size(36, 17)
        Me.lblOPD.TabIndex = 6
        Me.lblOPD.Text = "OPD"
        '
        'txtPelapor
        '
        Me.txtPelapor.Location = New System.Drawing.Point(83, 140)
        Me.txtPelapor.Name = "txtPelapor"
        Me.txtPelapor.Size = New System.Drawing.Size(291, 25)
        Me.txtPelapor.TabIndex = 5
        '
        'lblPelapor
        '
        Me.lblPelapor.AutoSize = True
        Me.lblPelapor.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPelapor.Location = New System.Drawing.Point(13, 140)
        Me.lblPelapor.Name = "lblPelapor"
        Me.lblPelapor.Size = New System.Drawing.Size(65, 17)
        Me.lblPelapor.TabIndex = 4
        Me.lblPelapor.Text = "PELAPOR"
        '
        'dtTanggal
        '
        Me.dtTanggal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtTanggal.Location = New System.Drawing.Point(87, 95)
        Me.dtTanggal.Name = "dtTanggal"
        Me.dtTanggal.Size = New System.Drawing.Size(108, 25)
        Me.dtTanggal.TabIndex = 3
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTanggal.Location = New System.Drawing.Point(10, 95)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(68, 17)
        Me.lblTanggal.TabIndex = 2
        Me.lblTanggal.Text = "TANGGAL"
        '
        'txtNoTket
        '
        Me.txtNoTket.Location = New System.Drawing.Point(83, 12)
        Me.txtNoTket.Name = "txtNoTket"
        Me.txtNoTket.ReadOnly = True
        Me.txtNoTket.Size = New System.Drawing.Size(112, 25)
        Me.txtNoTket.TabIndex = 1
        '
        'lblNoTiket
        '
        Me.lblNoTiket.AutoSize = True
        Me.lblNoTiket.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNoTiket.Location = New System.Drawing.Point(10, 12)
        Me.lblNoTiket.Name = "lblNoTiket"
        Me.lblNoTiket.Size = New System.Drawing.Size(67, 17)
        Me.lblNoTiket.TabIndex = 0
        Me.lblNoTiket.Text = "NO TIKET"
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(214, 328)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 40)
        Me.btnRefresh.TabIndex = 16
        Me.btnRefresh.Text = "REFRESH"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'FormInputTiket
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(799, 509)
        Me.Controls.Add(Me.PanelBody)
        Me.Controls.Add(Me.PanelHeader)
        Me.Name = "FormInputTiket"
        Me.Text = "FormInputTiket"
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        Me.PanelBody.ResumeLayout(False)
        Me.PanelBody.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents PanelBody As System.Windows.Forms.Panel
    Friend WithEvents cbTeknisi As System.Windows.Forms.ComboBox
    Friend WithEvents lblTeknisi As System.Windows.Forms.Label
    Friend WithEvents cbOPD As System.Windows.Forms.ComboBox
    Friend WithEvents lblOPD As System.Windows.Forms.Label
    Friend WithEvents txtPelapor As System.Windows.Forms.TextBox
    Friend WithEvents lblPelapor As System.Windows.Forms.Label
    Friend WithEvents dtTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents txtNoTket As System.Windows.Forms.TextBox
    Friend WithEvents lblNoTiket As System.Windows.Forms.Label
    Friend WithEvents KELUHAN As System.Windows.Forms.RichTextBox
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents lblJudull As System.Windows.Forms.Label
    Friend WithEvents txtJudul As System.Windows.Forms.TextBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
End Class
