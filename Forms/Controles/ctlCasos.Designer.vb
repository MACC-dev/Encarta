<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ctlCasos
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.splCasos = New System.Windows.Forms.SplitContainer()
        Me.lstCasos = New System.Windows.Forms.ListBox()
        Me.pnlScroll = New PanelScrollAnimado()
        Me.pnlCabecera = New PanelDobleBuffer()
        Me.btnVolver = New BotonAnimado()
        Me.ctlAudio = New ControlAudio()
        Me.lblCabecera = New System.Windows.Forms.Label()
        CType(Me.splCasos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splCasos.Panel1.SuspendLayout()
        Me.splCasos.Panel2.SuspendLayout()
        Me.splCasos.SuspendLayout()
        Me.pnlCabecera.SuspendLayout()
        Me.pnlScroll.SuspendLayout()
        Me.SuspendLayout()
        '
        'splCasos
        '
        Me.splCasos.BackColor = System.Drawing.Color.FromArgb(CType(46, Byte), CType(46, Byte), CType(52, Byte))
        Me.splCasos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splCasos.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.splCasos.Location = New System.Drawing.Point(0, 56)
        Me.splCasos.Name = "splCasos"
        '
        'splCasos.Panel1
        '
        Me.splCasos.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(28, Byte), CType(28, Byte), CType(33, Byte))
        Me.splCasos.Panel1.Controls.Add(Me.lstCasos)
        Me.splCasos.Panel1MinSize = 200
        '
        'splCasos.Panel2
        '
        Me.splCasos.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(28, Byte), CType(28, Byte), CType(33, Byte))
        Me.splCasos.Panel2.Controls.Add(Me.pnlScroll)
        Me.splCasos.Panel2MinSize = 380
        Me.splCasos.Size = New System.Drawing.Size(1024, 644)
        Me.splCasos.SplitterDistance = 300
        Me.splCasos.SplitterWidth = 8
        Me.splCasos.TabIndex = 0
        '
        'lstCasos
        '
        Me.lstCasos.BackColor = System.Drawing.Color.FromArgb(CType(17, Byte), CType(17, Byte), CType(20, Byte))
        Me.lstCasos.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstCasos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstCasos.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.lstCasos.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstCasos.ForeColor = System.Drawing.Color.FromArgb(CType(237, Byte), CType(237, Byte), CType(240, Byte))
        Me.lstCasos.FormattingEnabled = True
        Me.lstCasos.HorizontalScrollbar = False
        Me.lstCasos.IntegralHeight = False
        Me.lstCasos.ItemHeight = 54
        Me.lstCasos.Location = New System.Drawing.Point(0, 0)
        Me.lstCasos.Name = "lstCasos"
        Me.lstCasos.Size = New System.Drawing.Size(300, 644)
        Me.lstCasos.TabIndex = 0
        '
        'pnlScroll
        '
        Me.pnlScroll.AutoScroll = False
        Me.pnlScroll.BackColor = System.Drawing.Color.FromArgb(CType(20, Byte), CType(20, Byte), CType(24, Byte))
        Me.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlScroll.Location = New System.Drawing.Point(0, 0)
        Me.pnlScroll.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlScroll.Name = "pnlScroll"
        Me.pnlScroll.Padding = New System.Windows.Forms.Padding(24)
        Me.pnlScroll.Size = New System.Drawing.Size(716, 644)
        Me.pnlScroll.TabIndex = 0
        '
        'pnlCabecera
        '
        Me.pnlCabecera.BackColor = System.Drawing.Color.FromArgb(CType(110, Byte), CType(0, Byte), CType(21, Byte))
        Me.pnlCabecera.Controls.Add(Me.btnVolver)
        Me.pnlCabecera.Controls.Add(Me.ctlAudio)
        Me.pnlCabecera.Controls.Add(Me.lblCabecera)
        Me.pnlCabecera.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCabecera.Location = New System.Drawing.Point(0, 0)
        Me.pnlCabecera.Name = "pnlCabecera"
        Me.pnlCabecera.Size = New System.Drawing.Size(1024, 56)
        Me.pnlCabecera.TabIndex = 1
        '
        'btnVolver
        '
        Me.btnVolver.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnVolver.BackColor = System.Drawing.Color.FromArgb(CType(110, Byte), CType(0, Byte), CType(21, Byte))
        Me.btnVolver.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVolver.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(155, Byte), CType(0, Byte), CType(32, Byte))
        Me.btnVolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(193, Byte), CType(0, Byte), CType(40, Byte))
        Me.btnVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(155, Byte), CType(0, Byte), CType(32, Byte))
        Me.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVolver.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVolver.ForeColor = System.Drawing.Color.White
        Me.btnVolver.Location = New System.Drawing.Point(900, 9)
        Me.btnVolver.Name = "btnVolver"
        Me.btnVolver.Size = New System.Drawing.Size(100, 38)
        Me.btnVolver.TabIndex = 1
        Me.btnVolver.Text = "< Volver"
        Me.btnVolver.UseVisualStyleBackColor = False
        '
        'ctlAudio
        '
        Me.ctlAudio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ctlAudio.Location = New System.Drawing.Point(840, 13)
        Me.ctlAudio.Name = "ctlAudio"
        Me.ctlAudio.Size = New System.Drawing.Size(44, 30)
        Me.ctlAudio.TabIndex = 2
        '
        'lblCabecera
        '
        Me.lblCabecera.AutoSize = True
        Me.lblCabecera.BackColor = System.Drawing.Color.Transparent
        Me.lblCabecera.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblCabecera.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCabecera.ForeColor = System.Drawing.Color.White
        Me.lblCabecera.Location = New System.Drawing.Point(0, 0)
        Me.lblCabecera.Name = "lblCabecera"
        Me.lblCabecera.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.lblCabecera.Size = New System.Drawing.Size(200, 56)
        Me.lblCabecera.TabIndex = 0
        Me.lblCabecera.Text = "Casos"
        '
        'ctlCasos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(28, Byte), CType(28, Byte), CType(33, Byte))
        Me.Controls.Add(Me.splCasos)
        Me.Controls.Add(Me.pnlCabecera)
        Me.Name = "ctlCasos"
        Me.Size = New System.Drawing.Size(1024, 700)
        CType(Me.splCasos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splCasos.Panel1.ResumeLayout(False)
        Me.splCasos.Panel2.ResumeLayout(False)
        Me.splCasos.ResumeLayout(False)
        Me.pnlScroll.ResumeLayout(False)
        Me.pnlCabecera.ResumeLayout(False)
        Me.pnlCabecera.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents splCasos As System.Windows.Forms.SplitContainer
    Friend WithEvents lstCasos As System.Windows.Forms.ListBox
    Friend WithEvents pnlCabecera As PanelDobleBuffer
    Friend WithEvents btnVolver As BotonAnimado
    Friend WithEvents ctlAudio As ControlAudio
    Friend WithEvents lblCabecera As System.Windows.Forms.Label
    Friend WithEvents pnlScroll As PanelScrollAnimado

End Class