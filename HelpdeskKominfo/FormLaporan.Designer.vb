<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLaporan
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormLaporan))
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.PanelBody = New System.Windows.Forms.Panel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.btnCetak = New System.Windows.Forms.Button()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.PanelData = New System.Windows.Forms.Panel()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PanelHeader.SuspendLayout()
        Me.PanelBody.SuspendLayout()
        Me.PanelData.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.Color.RoyalBlue
        Me.PanelHeader.Controls.Add(Me.lblJudul)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(900, 70)
        Me.PanelHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudul.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(0, 0)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(190, 25)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "LAPORAN TIKET"
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelBody
        '
        Me.PanelBody.Controls.Add(Me.txtCari)
        Me.PanelBody.Controls.Add(Me.lblCari)
        Me.PanelBody.Controls.Add(Me.btnCetak)
        Me.PanelBody.Controls.Add(Me.btnTampilkan)
        Me.PanelBody.Controls.Add(Me.dtpSampai)
        Me.PanelBody.Controls.Add(Me.dtpDari)
        Me.PanelBody.Controls.Add(Me.lblSampai)
        Me.PanelBody.Controls.Add(Me.lblDari)
        Me.PanelBody.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBody.Location = New System.Drawing.Point(0, 70)
        Me.PanelBody.Name = "PanelBody"
        Me.PanelBody.Size = New System.Drawing.Size(900, 170)
        Me.PanelBody.TabIndex = 1
        '
        'txtCari
        '
        Me.txtCari.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCari.Location = New System.Drawing.Point(150, 110)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(180, 21)
        Me.txtCari.TabIndex = 7
        '
        'lblCari
        '
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCari.Location = New System.Drawing.Point(40, 115)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(38, 15)
        Me.lblCari.TabIndex = 6
        Me.lblCari.Text = "CARI"
        '
        'btnCetak
        '
        Me.btnCetak.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnCetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCetak.Location = New System.Drawing.Point(380, 75)
        Me.btnCetak.Name = "btnCetak"
        Me.btnCetak.Size = New System.Drawing.Size(140, 35)
        Me.btnCetak.TabIndex = 5
        Me.btnCetak.Text = "CETAK LAPORAN"
        Me.btnCetak.UseVisualStyleBackColor = False
        '
        'btnTampilkan
        '
        Me.btnTampilkan.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkan.Location = New System.Drawing.Point(380, 35)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(140, 35)
        Me.btnTampilkan.TabIndex = 4
        Me.btnTampilkan.Text = "TAMPILKAN DATA"
        Me.btnTampilkan.UseVisualStyleBackColor = False
        '
        'dtpSampai
        '
        Me.dtpSampai.Location = New System.Drawing.Point(150, 75)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(180, 20)
        Me.dtpSampai.TabIndex = 3
        '
        'dtpDari
        '
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDari.Location = New System.Drawing.Point(150, 35)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(180, 20)
        Me.dtpDari.TabIndex = 2
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSampai.Location = New System.Drawing.Point(40, 80)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(57, 15)
        Me.lblSampai.TabIndex = 1
        Me.lblSampai.Text = "SAMPAI"
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDari.Location = New System.Drawing.Point(40, 40)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(39, 15)
        Me.lblDari.TabIndex = 0
        Me.lblDari.Text = "DARI"
        '
        'PanelData
        '
        Me.PanelData.Controls.Add(Me.dgvLaporan)
        Me.PanelData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelData.Location = New System.Drawing.Point(0, 240)
        Me.PanelData.Name = "PanelData"
        Me.PanelData.Size = New System.Drawing.Size(900, 360)
        Me.PanelData.TabIndex = 2
        '
        'dgvLaporan
        '
        Me.dgvLaporan.AllowUserToAddRows = False
        Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvLaporan.Location = New System.Drawing.Point(0, 0)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.ReadOnly = True
        Me.dgvLaporan.RowHeadersVisible = False
        Me.dgvLaporan.Size = New System.Drawing.Size(900, 360)
        Me.dgvLaporan.TabIndex = 0
        '
        'PrintDocument1
        '
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'FormLaporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.PanelData)
        Me.Controls.Add(Me.PanelBody)
        Me.Controls.Add(Me.PanelHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimumSize = New System.Drawing.Size(420, 600)
        Me.Name = "FormLaporan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormLaporan"
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        Me.PanelBody.ResumeLayout(False)
        Me.PanelBody.PerformLayout()
        Me.PanelData.ResumeLayout(False)
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents PanelBody As System.Windows.Forms.Panel
    Friend WithEvents PanelData As System.Windows.Forms.Panel
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView
    Friend WithEvents btnCetak As System.Windows.Forms.Button
    Friend WithEvents btnTampilkan As System.Windows.Forms.Button
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
End Class
