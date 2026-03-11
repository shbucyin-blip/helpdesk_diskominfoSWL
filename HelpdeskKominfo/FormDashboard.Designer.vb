<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDashboard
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
        Me.lbljudul = New System.Windows.Forms.Label()
        Me.PanelStatistik = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.PanelTotalTiket = New System.Windows.Forms.Panel()
        Me.lblTtlTiket = New System.Windows.Forms.Label()
        Me.lblTotalTiket = New System.Windows.Forms.Label()
        Me.PanelOpen = New System.Windows.Forms.Panel()
        Me.lblOpn = New System.Windows.Forms.Label()
        Me.lblOpen = New System.Windows.Forms.Label()
        Me.PanelProses = New System.Windows.Forms.Panel()
        Me.lblPrss = New System.Windows.Forms.Label()
        Me.lblProses = New System.Windows.Forms.Label()
        Me.PanelSelesai = New System.Windows.Forms.Panel()
        Me.lblSlsai = New System.Windows.Forms.Label()
        Me.lblSelesai = New System.Windows.Forms.Label()
        Me.PanelTabel = New System.Windows.Forms.Panel()
        Me.dgvDashboard = New System.Windows.Forms.DataGridView()
        Me.PanelHeader.SuspendLayout()
        Me.PanelStatistik.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.PanelTotalTiket.SuspendLayout()
        Me.PanelOpen.SuspendLayout()
        Me.PanelProses.SuspendLayout()
        Me.PanelSelesai.SuspendLayout()
        Me.PanelTabel.SuspendLayout()
        CType(Me.dgvDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.Color.DodgerBlue
        Me.PanelHeader.Controls.Add(Me.lbljudul)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(460, 100)
        Me.PanelHeader.TabIndex = 0
        '
        'lbljudul
        '
        Me.lbljudul.AutoSize = True
        Me.lbljudul.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbljudul.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbljudul.Location = New System.Drawing.Point(0, 0)
        Me.lbljudul.Name = "lbljudul"
        Me.lbljudul.Size = New System.Drawing.Size(299, 24)
        Me.lbljudul.TabIndex = 0
        Me.lbljudul.Text = "SISTEM HELPDESK KOMINFO"
        Me.lbljudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelStatistik
        '
        Me.PanelStatistik.Controls.Add(Me.TableLayoutPanel1)
        Me.PanelStatistik.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelStatistik.Location = New System.Drawing.Point(0, 100)
        Me.PanelStatistik.Name = "PanelStatistik"
        Me.PanelStatistik.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.PanelStatistik.Size = New System.Drawing.Size(460, 107)
        Me.PanelStatistik.TabIndex = 1
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.PanelTotalTiket, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.PanelOpen, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.PanelProses, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.PanelSelesai, 1, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(10, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(450, 107)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'PanelTotalTiket
        '
        Me.PanelTotalTiket.Controls.Add(Me.lblTtlTiket)
        Me.PanelTotalTiket.Controls.Add(Me.lblTotalTiket)
        Me.PanelTotalTiket.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTotalTiket.Location = New System.Drawing.Point(5, 5)
        Me.PanelTotalTiket.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelTotalTiket.Name = "PanelTotalTiket"
        Me.PanelTotalTiket.Size = New System.Drawing.Size(215, 43)
        Me.PanelTotalTiket.TabIndex = 0
        '
        'lblTtlTiket
        '
        Me.lblTtlTiket.AutoSize = True
        Me.lblTtlTiket.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTtlTiket.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTtlTiket.Location = New System.Drawing.Point(0, 15)
        Me.lblTtlTiket.Name = "lblTtlTiket"
        Me.lblTtlTiket.Size = New System.Drawing.Size(30, 31)
        Me.lblTtlTiket.TabIndex = 1
        Me.lblTtlTiket.Text = "0"
        '
        'lblTotalTiket
        '
        Me.lblTotalTiket.AutoSize = True
        Me.lblTotalTiket.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTotalTiket.Location = New System.Drawing.Point(0, 0)
        Me.lblTotalTiket.Name = "lblTotalTiket"
        Me.lblTotalTiket.Size = New System.Drawing.Size(80, 15)
        Me.lblTotalTiket.TabIndex = 0
        Me.lblTotalTiket.Text = "TOTAL TIKET"
        Me.lblTotalTiket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelOpen
        '
        Me.PanelOpen.Controls.Add(Me.lblOpn)
        Me.PanelOpen.Controls.Add(Me.lblOpen)
        Me.PanelOpen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelOpen.Location = New System.Drawing.Point(230, 5)
        Me.PanelOpen.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelOpen.Name = "PanelOpen"
        Me.PanelOpen.Size = New System.Drawing.Size(215, 43)
        Me.PanelOpen.TabIndex = 1
        '
        'lblOpn
        '
        Me.lblOpn.AutoSize = True
        Me.lblOpn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOpn.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpn.Location = New System.Drawing.Point(0, 15)
        Me.lblOpn.Name = "lblOpn"
        Me.lblOpn.Size = New System.Drawing.Size(30, 31)
        Me.lblOpn.TabIndex = 1
        Me.lblOpn.Text = "0"
        '
        'lblOpen
        '
        Me.lblOpen.AutoSize = True
        Me.lblOpen.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblOpen.Location = New System.Drawing.Point(0, 0)
        Me.lblOpen.Name = "lblOpen"
        Me.lblOpen.Size = New System.Drawing.Size(41, 15)
        Me.lblOpen.TabIndex = 0
        Me.lblOpen.Text = "OPEN"
        Me.lblOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelProses
        '
        Me.PanelProses.Controls.Add(Me.lblPrss)
        Me.PanelProses.Controls.Add(Me.lblProses)
        Me.PanelProses.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelProses.Location = New System.Drawing.Point(5, 58)
        Me.PanelProses.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelProses.Name = "PanelProses"
        Me.PanelProses.Size = New System.Drawing.Size(215, 44)
        Me.PanelProses.TabIndex = 2
        '
        'lblPrss
        '
        Me.lblPrss.AutoSize = True
        Me.lblPrss.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPrss.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrss.Location = New System.Drawing.Point(0, 15)
        Me.lblPrss.Name = "lblPrss"
        Me.lblPrss.Size = New System.Drawing.Size(30, 31)
        Me.lblPrss.TabIndex = 1
        Me.lblPrss.Text = "0"
        '
        'lblProses
        '
        Me.lblProses.AutoSize = True
        Me.lblProses.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblProses.Location = New System.Drawing.Point(0, 0)
        Me.lblProses.Name = "lblProses"
        Me.lblProses.Size = New System.Drawing.Size(57, 15)
        Me.lblProses.TabIndex = 0
        Me.lblProses.Text = "PROSES"
        Me.lblProses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelSelesai
        '
        Me.PanelSelesai.Controls.Add(Me.lblSlsai)
        Me.PanelSelesai.Controls.Add(Me.lblSelesai)
        Me.PanelSelesai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelSelesai.Location = New System.Drawing.Point(230, 58)
        Me.PanelSelesai.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelSelesai.Name = "PanelSelesai"
        Me.PanelSelesai.Size = New System.Drawing.Size(215, 44)
        Me.PanelSelesai.TabIndex = 3
        '
        'lblSlsai
        '
        Me.lblSlsai.AutoSize = True
        Me.lblSlsai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSlsai.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSlsai.Location = New System.Drawing.Point(0, 15)
        Me.lblSlsai.Name = "lblSlsai"
        Me.lblSlsai.Size = New System.Drawing.Size(30, 31)
        Me.lblSlsai.TabIndex = 1
        Me.lblSlsai.Text = "0"
        '
        'lblSelesai
        '
        Me.lblSelesai.AutoSize = True
        Me.lblSelesai.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblSelesai.Location = New System.Drawing.Point(0, 0)
        Me.lblSelesai.Name = "lblSelesai"
        Me.lblSelesai.Size = New System.Drawing.Size(56, 15)
        Me.lblSelesai.TabIndex = 0
        Me.lblSelesai.Text = "SELESAI"
        Me.lblSelesai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelTabel
        '
        Me.PanelTabel.Controls.Add(Me.dgvDashboard)
        Me.PanelTabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTabel.Location = New System.Drawing.Point(0, 207)
        Me.PanelTabel.Name = "PanelTabel"
        Me.PanelTabel.Padding = New System.Windows.Forms.Padding(10)
        Me.PanelTabel.Size = New System.Drawing.Size(460, 314)
        Me.PanelTabel.TabIndex = 2
        '
        'dgvDashboard
        '
        Me.dgvDashboard.AllowUserToAddRows = False
        Me.dgvDashboard.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDashboard.Location = New System.Drawing.Point(10, 10)
        Me.dgvDashboard.Name = "dgvDashboard"
        Me.dgvDashboard.ReadOnly = True
        Me.dgvDashboard.Size = New System.Drawing.Size(440, 294)
        Me.dgvDashboard.TabIndex = 0
        '
        'FormDashboard
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(460, 521)
        Me.Controls.Add(Me.PanelTabel)
        Me.Controls.Add(Me.PanelStatistik)
        Me.Controls.Add(Me.PanelHeader)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormDashbard"
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        Me.PanelStatistik.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.PanelTotalTiket.ResumeLayout(False)
        Me.PanelTotalTiket.PerformLayout()
        Me.PanelOpen.ResumeLayout(False)
        Me.PanelOpen.PerformLayout()
        Me.PanelProses.ResumeLayout(False)
        Me.PanelProses.PerformLayout()
        Me.PanelSelesai.ResumeLayout(False)
        Me.PanelSelesai.PerformLayout()
        Me.PanelTabel.ResumeLayout(False)
        CType(Me.dgvDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents lbljudul As System.Windows.Forms.Label
    Friend WithEvents PanelStatistik As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents PanelTotalTiket As System.Windows.Forms.Panel
    Friend WithEvents lblTtlTiket As System.Windows.Forms.Label
    Friend WithEvents lblTotalTiket As System.Windows.Forms.Label
    Friend WithEvents PanelOpen As System.Windows.Forms.Panel
    Friend WithEvents lblOpn As System.Windows.Forms.Label
    Friend WithEvents lblOpen As System.Windows.Forms.Label
    Friend WithEvents PanelProses As System.Windows.Forms.Panel
    Friend WithEvents lblPrss As System.Windows.Forms.Label
    Friend WithEvents lblProses As System.Windows.Forms.Label
    Friend WithEvents PanelSelesai As System.Windows.Forms.Panel
    Friend WithEvents lblSlsai As System.Windows.Forms.Label
    Friend WithEvents lblSelesai As System.Windows.Forms.Label
    Friend WithEvents PanelTabel As System.Windows.Forms.Panel
    Friend WithEvents dgvDashboard As System.Windows.Forms.DataGridView
End Class
