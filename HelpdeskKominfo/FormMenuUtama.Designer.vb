<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenuUtama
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
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.lnlJudul = New System.Windows.Forms.Label()
        Me.PanelMenu = New System.Windows.Forms.Panel()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.btnInputTiket = New System.Windows.Forms.Button()
        Me.btndsbrd = New System.Windows.Forms.Button()
        Me.PanelKonten = New System.Windows.Forms.Panel()
        Me.PanelHeader.SuspendLayout()
        Me.PanelMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(509, 405)
        Me.ShapeContainer1.TabIndex = 1
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape1
        '
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = -43
        Me.LineShape1.X2 = -47
        Me.LineShape1.Y1 = 114
        Me.LineShape1.Y2 = 95
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.SystemColors.HotTrack
        Me.PanelHeader.Controls.Add(Me.lnlJudul)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(509, 100)
        Me.PanelHeader.TabIndex = 13
        '
        'lnlJudul
        '
        Me.lnlJudul.AutoSize = True
        Me.lnlJudul.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnlJudul.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lnlJudul.Location = New System.Drawing.Point(71, 36)
        Me.lnlJudul.Name = "lnlJudul"
        Me.lnlJudul.Size = New System.Drawing.Size(311, 25)
        Me.lnlJudul.TabIndex = 0
        Me.lnlJudul.Text = "SISTEM HELPDESK KOMINFO"
        '
        'PanelMenu
        '
        Me.PanelMenu.Controls.Add(Me.Button3)
        Me.PanelMenu.Controls.Add(Me.Button8)
        Me.PanelMenu.Controls.Add(Me.Button7)
        Me.PanelMenu.Controls.Add(Me.Button6)
        Me.PanelMenu.Controls.Add(Me.Button5)
        Me.PanelMenu.Controls.Add(Me.Button4)
        Me.PanelMenu.Controls.Add(Me.btnInputTiket)
        Me.PanelMenu.Controls.Add(Me.btndsbrd)
        Me.PanelMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelMenu.Location = New System.Drawing.Point(0, 100)
        Me.PanelMenu.Name = "PanelMenu"
        Me.PanelMenu.Size = New System.Drawing.Size(200, 305)
        Me.PanelMenu.TabIndex = 14
        '
        'Button3
        '
        Me.Button3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(0, 266)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(200, 38)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "LOG OUT"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button8.Location = New System.Drawing.Point(0, 228)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(200, 38)
        Me.Button8.TabIndex = 8
        Me.Button8.Text = "LAPORAN"
        Me.Button8.UseVisualStyleBackColor = True
        '
        'Button7
        '
        Me.Button7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.Location = New System.Drawing.Point(0, 190)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(200, 38)
        Me.Button7.TabIndex = 7
        Me.Button7.Text = "DATA OPD"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.Location = New System.Drawing.Point(0, 152)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(200, 38)
        Me.Button6.TabIndex = 6
        Me.Button6.Text = "DATA TEKNISI"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(0, 114)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(200, 38)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "UPDATE STATUS"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Location = New System.Drawing.Point(0, 76)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(200, 38)
        Me.Button4.TabIndex = 4
        Me.Button4.Text = "MONITORING TIKET"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'btnInputTiket
        '
        Me.btnInputTiket.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnInputTiket.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInputTiket.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInputTiket.Location = New System.Drawing.Point(0, 38)
        Me.btnInputTiket.Name = "btnInputTiket"
        Me.btnInputTiket.Size = New System.Drawing.Size(200, 38)
        Me.btnInputTiket.TabIndex = 1
        Me.btnInputTiket.Text = "INPUT TIKET"
        Me.btnInputTiket.UseVisualStyleBackColor = True
        '
        'btndsbrd
        '
        Me.btndsbrd.Dock = System.Windows.Forms.DockStyle.Top
        Me.btndsbrd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndsbrd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndsbrd.Location = New System.Drawing.Point(0, 0)
        Me.btndsbrd.Name = "btndsbrd"
        Me.btndsbrd.Size = New System.Drawing.Size(200, 38)
        Me.btndsbrd.TabIndex = 0
        Me.btndsbrd.Text = "DASHBOARD"
        Me.btndsbrd.UseVisualStyleBackColor = True
        '
        'PanelKonten
        '
        Me.PanelKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelKonten.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelKonten.Location = New System.Drawing.Point(200, 100)
        Me.PanelKonten.Name = "PanelKonten"
        Me.PanelKonten.Size = New System.Drawing.Size(309, 305)
        Me.PanelKonten.TabIndex = 15
        '
        'FormMenuUtama
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(509, 405)
        Me.Controls.Add(Me.PanelKonten)
        Me.Controls.Add(Me.PanelMenu)
        Me.Controls.Add(Me.PanelHeader)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.IsMdiContainer = True
        Me.Name = "FormMenuUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormMenuUtama"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        Me.PanelMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents PanelMenu As System.Windows.Forms.Panel
    Friend WithEvents PanelKonten As System.Windows.Forms.Panel
    Friend WithEvents lnlJudul As System.Windows.Forms.Label
    Friend WithEvents Button8 As System.Windows.Forms.Button
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents btnInputTiket As System.Windows.Forms.Button
    Friend WithEvents btndsbrd As System.Windows.Forms.Button
End Class
