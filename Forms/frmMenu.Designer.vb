<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMenu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMenu))
        lblTitulo = New Label()
        lblSubtitulo = New Label()
        btnNacionales = New BotonAnimado()
        btnInternacionales = New BotonAnimado()
        btnSalir = New BotonAnimado()
        tblCentro = New TableLayoutPanel()
        tblOpciones = New TableLayoutPanel()
        ctlAudio = New ControlAudio()
        _fondo = New PanelFondoAnimado()
        _pnlAcento = New Panel()
        _lblFooter = New Label()
        tblCentro.SuspendLayout()
        tblOpciones.SuspendLayout()
        _fondo.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.Anchor = AnchorStyles.Top
        lblTitulo.AutoSize = True
        lblTitulo.BackColor = Color.Transparent
        lblTitulo.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitulo.ForeColor = Color.FromArgb(CByte(237), CByte(237), CByte(240))
        lblTitulo.Location = New Point(255, 42)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(246, 45)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "Menu Principal"
        ' 
        ' lblSubtitulo
        ' 
        lblSubtitulo.Anchor = AnchorStyles.Top
        lblSubtitulo.AutoSize = True
        lblSubtitulo.BackColor = Color.Transparent
        lblSubtitulo.ForeColor = Color.FromArgb(CByte(154), CByte(154), CByte(163))
        lblSubtitulo.Location = New Point(217, 92)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Size = New Size(226, 15)
        lblSubtitulo.TabIndex = 1
        lblSubtitulo.Text = "Seleccione una de las siguientes opciones"
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnNacionales
        ' 
        btnNacionales.BackColor = Color.FromArgb(CByte(110), CByte(0), CByte(21))
        btnNacionales.Cursor = Cursors.Hand
        btnNacionales.Dock = DockStyle.Fill
        btnNacionales.FlatAppearance.BorderSize = 0
        btnNacionales.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        btnNacionales.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(155), CByte(0), CByte(32))
        btnNacionales.FlatStyle = FlatStyle.Flat
        btnNacionales.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNacionales.ForeColor = Color.White
        btnNacionales.Icono = IconoLinea.Carpeta
        btnNacionales.Location = New Point(0, 0)
        btnNacionales.Margin = New Padding(0, 0, 0, 12)
        btnNacionales.MostrarChevron = True
        btnNacionales.Name = "btnNacionales"
        btnNacionales.Size = New Size(500, 56)
        btnNacionales.TabIndex = 0
        btnNacionales.Text = "Nacionales"
        btnNacionales.UseVisualStyleBackColor = False
        ' 
        ' btnInternacionales
        ' 
        btnInternacionales.BackColor = Color.FromArgb(CByte(110), CByte(0), CByte(21))
        btnInternacionales.Cursor = Cursors.Hand
        btnInternacionales.Dock = DockStyle.Fill
        btnInternacionales.FlatAppearance.BorderSize = 0
        btnInternacionales.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        btnInternacionales.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(155), CByte(0), CByte(32))
        btnInternacionales.FlatStyle = FlatStyle.Flat
        btnInternacionales.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnInternacionales.ForeColor = Color.White
        btnInternacionales.Icono = IconoLinea.Globo
        btnInternacionales.Location = New Point(0, 68)
        btnInternacionales.Margin = New Padding(0, 0, 0, 12)
        btnInternacionales.MostrarChevron = True
        btnInternacionales.Name = "btnInternacionales"
        btnInternacionales.Size = New Size(500, 56)
        btnInternacionales.TabIndex = 1
        btnInternacionales.Text = "Internacionales"
        btnInternacionales.UseVisualStyleBackColor = False
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.FromArgb(CByte(46), CByte(46), CByte(52))
        btnSalir.Cursor = Cursors.Hand
        btnSalir.Dock = DockStyle.Fill
        btnSalir.FlatAppearance.BorderSize = 0
        btnSalir.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(110), CByte(0), CByte(21))
        btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(155), CByte(0), CByte(32))
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSalir.ForeColor = Color.FromArgb(CByte(237), CByte(237), CByte(240))
        btnSalir.Icono = IconoLinea.Apagado
        btnSalir.Location = New Point(0, 136)
        btnSalir.Margin = New Padding(0)
        btnSalir.MostrarChevron = True
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(500, 56)
        btnSalir.TabIndex = 2
        btnSalir.Text = "Salir"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' tblCentro
        ' 
        tblCentro.BackColor = Color.Transparent
        tblCentro.ColumnCount = 3
        tblCentro.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblCentro.ColumnStyles.Add(New ColumnStyle())
        tblCentro.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblCentro.Controls.Add(tblOpciones, 1, 1)
        tblCentro.Dock = DockStyle.Fill
        tblCentro.Location = New Point(0, 0)
        tblCentro.Name = "tblCentro"
        tblCentro.RowCount = 3
        tblCentro.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblCentro.RowStyles.Add(New RowStyle())
        tblCentro.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblCentro.Size = New Size(800, 500)
        tblCentro.TabIndex = 2
        ' 
        ' tblOpciones
        ' 
        tblOpciones.AutoSize = True
        tblOpciones.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tblOpciones.BackColor = Color.Transparent
        tblOpciones.ColumnCount = 1
        tblOpciones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 500.0F))
        tblOpciones.Controls.Add(btnNacionales, 0, 0)
        tblOpciones.Controls.Add(btnInternacionales, 0, 1)
        tblOpciones.Controls.Add(btnSalir, 0, 2)
        tblOpciones.Location = New Point(150, 154)
        tblOpciones.Name = "tblOpciones"
        tblOpciones.RowCount = 3
        tblOpciones.RowStyles.Add(New RowStyle(SizeType.Absolute, 68.0F))
        tblOpciones.RowStyles.Add(New RowStyle(SizeType.Absolute, 68.0F))
        tblOpciones.RowStyles.Add(New RowStyle(SizeType.Absolute, 56.0F))
        tblOpciones.Size = New Size(500, 192)
        tblOpciones.TabIndex = 0
        ' 
        ' ctlAudio
        ' 
        ctlAudio.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ctlAudio.Location = New Point(740, 16)
        ctlAudio.Name = "ctlAudio"
        ctlAudio.Size = New Size(44, 30)
        ctlAudio.TabIndex = 5
        ' 
        ' _pnlAcento
        ' 
        _pnlAcento.BackColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        _pnlAcento.Location = New Point(360, 112)
        _pnlAcento.Name = "_pnlAcento"
        _pnlAcento.Size = New Size(80, 3)
        _pnlAcento.TabIndex = 3
        ' 
        ' _lblFooter
        ' 
        _lblFooter.AutoSize = True
        _lblFooter.BackColor = Color.Transparent
        _lblFooter.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        _lblFooter.ForeColor = Color.FromArgb(CByte(140), CByte(130), CByte(130))
        _lblFooter.Location = New Point(295, 462)
        _lblFooter.Name = "_lblFooter"
        _lblFooter.Size = New Size(210, 15)
        _lblFooter.TabIndex = 4
        _lblFooter.Text = "ARCHIVO ENCARTA   ·   22 EXPEDIENTES"
        ' 
        ' _fondo
        ' 
        _fondo.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        _fondo.BackgroundImageLayout = ImageLayout.Stretch
        _fondo.Dock = DockStyle.Fill
        _fondo.Location = New Point(0, 0)
        _fondo.Name = "_fondo"
        _fondo.OpacidadVelo = 155
        _fondo.AnimarFondo = False
        _fondo.AnimarAmbiente = True
        _fondo.TamanoLogo = 30
        _fondo.PosicionLogo = ContentAlignment.TopLeft
        _fondo.Size = New Size(800, 500)
        _fondo.TabIndex = 0
        btnNacionales.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnInternacionales.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnSalir.Configurar(Tema.Borde, Tema.VinotintoHover, Tema.Vinotinto)

        _fondo.Controls.Add(tblCentro)
        _fondo.Controls.Add(lblTitulo)
        _fondo.Controls.Add(lblSubtitulo)
        _fondo.Controls.Add(_pnlAcento)
        _fondo.Controls.Add(_lblFooter)
        _fondo.Controls.Add(ctlAudio)
        _pnlAcento.BringToFront()
        lblSubtitulo.BringToFront()
        lblTitulo.BringToFront()
        _lblFooter.BringToFront()
        ctlAudio.BringToFront()
        ' 
        ' frmMenu
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(11), CByte(11), CByte(13))
        ClientSize = New Size(800, 500)
        KeyPreview = True
        Controls.Add(_fondo)
        MinimumSize = New Size(640, 480)
        Name = "frmMenu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Encarta - Menu principal"
        tblCentro.ResumeLayout(False)
        tblCentro.PerformLayout()
        tblOpciones.ResumeLayout(False)
        _fondo.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents lblSubtitulo As System.Windows.Forms.Label
    Friend WithEvents tblCentro As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents tblOpciones As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnNacionales As BotonAnimado
    Friend WithEvents btnInternacionales As BotonAnimado
    Friend WithEvents btnSalir As BotonAnimado
    Friend WithEvents ctlAudio As ControlAudio
    Friend WithEvents _fondo As PanelFondoAnimado
    Friend WithEvents _pnlAcento As System.Windows.Forms.Panel
    Friend WithEvents _lblFooter As System.Windows.Forms.Label

End Class

