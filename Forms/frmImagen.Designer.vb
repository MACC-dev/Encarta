<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmImagen
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me._visor = New VisorImagen()
        Me._pnlPie = New System.Windows.Forms.Panel()
        Me._lblTitulo = New System.Windows.Forms.Label()
        Me._lblCredito = New System.Windows.Forms.Label()
        Me._lblAyuda = New System.Windows.Forms.Label()
        Me._btnCerrar = New BotonAnimado()
        Me.ctlAudio = New ControlAudio()
        Me._pnlPie.SuspendLayout()
        Me.SuspendLayout()
        '
        '_visor
        '
        Me._visor.Dock = System.Windows.Forms.DockStyle.Fill
        Me._visor.Location = New System.Drawing.Point(0, 0)
        Me._visor.Margen = New System.Windows.Forms.Padding(20, 20, 20, 70)
        Me._visor.Name = "_visor"
        Me._visor.Size = New System.Drawing.Size(1100, 702)
        Me._visor.TabIndex = 0
        '
        '_pnlPie
        '
        Me._pnlPie.BackColor = System.Drawing.Color.FromArgb(CType(10, Byte), CType(10, Byte), CType(12, Byte))
        Me._pnlPie.Controls.Add(Me._lblTitulo)
        Me._pnlPie.Controls.Add(Me._lblCredito)
        Me._pnlPie.Controls.Add(Me._lblAyuda)
        Me._pnlPie.Dock = System.Windows.Forms.DockStyle.Bottom
        Me._pnlPie.Location = New System.Drawing.Point(0, 702)
        Me._pnlPie.Name = "_pnlPie"
        Me._pnlPie.Size = New System.Drawing.Size(1100, 58)
        Me._pnlPie.TabIndex = 1
        '
        '_lblTitulo
        '
        Me._lblTitulo.AutoSize = False
        Me._lblTitulo.BackColor = System.Drawing.Color.Transparent
        Me._lblTitulo.Font = New System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._lblTitulo.ForeColor = Color.FromArgb(CType(237, Byte), CType(237, Byte), CType(240, Byte))
        Me._lblTitulo.Location = New System.Drawing.Point(20, 8)
        Me._lblTitulo.Name = "_lblTitulo"
        Me._lblTitulo.Size = New System.Drawing.Size(640, 22)
        Me._lblTitulo.TabIndex = 0
        Me._lblTitulo.Text = "Título del caso"
        '
        '_lblCredito
        '
        Me._lblCredito.AutoSize = False
        Me._lblCredito.BackColor = System.Drawing.Color.Transparent
        Me._lblCredito.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._lblCredito.ForeColor = Color.FromArgb(CType(130, Byte), CType(130, Byte), CType(140, Byte))
        Me._lblCredito.Location = New System.Drawing.Point(20, 31)
        Me._lblCredito.Name = "_lblCredito"
        Me._lblCredito.Size = New System.Drawing.Size(760, 18)
        Me._lblCredito.TabIndex = 1
        Me._lblCredito.Text = "Crédito de la imagen"
        '
        '_lblAyuda
        '
        Me._lblAyuda.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
        Me._lblAyuda.AutoSize = False
        Me._lblAyuda.BackColor = System.Drawing.Color.Transparent
        Me._lblAyuda.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._lblAyuda.ForeColor = Color.FromArgb(CType(130, Byte), CType(130, Byte), CType(140, Byte))
        Me._lblAyuda.Location = New System.Drawing.Point(640, 40)
        Me._lblAyuda.Name = "_lblAyuda"
        Me._lblAyuda.Size = New System.Drawing.Size(440, 16)
        Me._lblAyuda.TabIndex = 2
        Me._lblAyuda.Text = "Rueda: zoom   ·   Arrastrar: mover   ·   Esc: cerrar"
        Me._lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        '_btnCerrar
        '
        Me._btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
        Me._btnCerrar.Font = New System.Drawing.Font("Segoe UI", 16.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._btnCerrar.Location = New System.Drawing.Point(1042, 16)
        Me._btnCerrar.MostrarChevron = False
        Me._btnCerrar.Name = "_btnCerrar"
        Me._btnCerrar.Size = New System.Drawing.Size(42, 36)
        Me._btnCerrar.TabIndex = 3
        Me._btnCerrar.Text = "×"
        Me._btnCerrar.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        '
        'ctlAudio
        '
        Me.ctlAudio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ctlAudio.Location = New System.Drawing.Point(986, 16)
        Me.ctlAudio.Name = "ctlAudio"
        Me.ctlAudio.Size = New System.Drawing.Size(44, 30)
        Me.ctlAudio.TabIndex = 4
        '
        'frmImagen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1100, 760)
        Me.Controls.Add(Me._visor)
        Me.Controls.Add(Me._pnlPie)
        Me.Controls.Add(Me._btnCerrar)
        Me.Controls.Add(Me.ctlAudio)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(640, 480)
        Me.Name = "frmImagen"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Encarta - Imagen"
        Me._pnlPie.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents _visor As VisorImagen
    Friend WithEvents _pnlPie As System.Windows.Forms.Panel
    Friend WithEvents _lblTitulo As System.Windows.Forms.Label
    Friend WithEvents _lblCredito As System.Windows.Forms.Label
    Friend WithEvents _lblAyuda As System.Windows.Forms.Label
    Friend WithEvents _btnCerrar As BotonAnimado
    Friend WithEvents ctlAudio As ControlAudio

End Class
