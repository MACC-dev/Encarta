<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        pnlFondo = New PanelFondoAnimado()
        pnlLogin = New Panel()
        ctlAudio = New ControlAudio()
        tblCentro = New TableLayoutPanel()
        pnlFormulario = New Panel()
        tblForm = New TableLayoutPanel()
        lblTitulo = New Label()
        lblSubtitulo = New Label()
        lblUsuario = New Label()
        pnlUsuario = New Panel()
        picUsuario = New PictureBox()
        txtUsuario = New TextBox()
        lblContrasena = New Label()
        pnlContrasena = New Panel()
        picContrasena = New PictureBox()
        txtContrasena = New TextBox()
        lblError = New Label()
        btnIngresar = New BotonAnimado()
        _pnlAcento = New Panel()
        pnlFondo.SuspendLayout()
        pnlLogin.SuspendLayout()
        tblCentro.SuspendLayout()
        pnlFormulario.SuspendLayout()
        tblForm.SuspendLayout()
        pnlUsuario.SuspendLayout()
        CType(picUsuario, ComponentModel.ISupportInitialize).BeginInit()
        pnlContrasena.SuspendLayout()
        CType(picContrasena, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlFondo
        ' 
        pnlFondo.BackColor = Color.FromArgb(CByte(11), CByte(11), CByte(13))
        pnlFondo.BackgroundImage = CType(resources.GetObject("pnlFondo.BackgroundImage"), Image)
        pnlFondo.BackgroundImageLayout = ImageLayout.Stretch
        pnlFondo.Dock = DockStyle.Fill
        pnlFondo.Location = New Point(0, 0)
        pnlFondo.Name = "pnlFondo"
        pnlFondo.Size = New Size(430, 500)
        pnlFondo.TabIndex = 1
        pnlFondo.OpacidadVelo = 25
        pnlFondo.AnimarFondo = False
        pnlFondo.AnimarAmbiente = True
        pnlFondo.TamanoLogo = 64
        pnlFondo.PosicionLogo = ContentAlignment.BottomLeft
        pnlFondo.MarcaTexto = "ARCHIVO CRIMINAL"
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.FromArgb(CByte(28), CByte(28), CByte(33))
        pnlLogin.Controls.Add(tblCentro)
        pnlLogin.Controls.Add(ctlAudio)
        ctlAudio.BringToFront()
        pnlLogin.Dock = DockStyle.Right
        pnlLogin.Location = New Point(430, 0)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(354, 500)
        pnlLogin.TabIndex = 0
        ' 
        ' ctlAudio
        ' 
        ctlAudio.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ctlAudio.Location = New Point(296, 8)
        ctlAudio.Name = "ctlAudio"
        ctlAudio.Size = New Size(44, 30)
        ctlAudio.TabIndex = 10
        ' 
        ' tblCentro
        ' 
        tblCentro.ColumnCount = 1
        tblCentro.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblCentro.Controls.Add(pnlFormulario, 0, 1)
        tblCentro.Dock = DockStyle.Fill
        tblCentro.Location = New Point(0, 0)
        tblCentro.Name = "tblCentro"
        tblCentro.RowCount = 3
        tblCentro.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblCentro.RowStyles.Add(New RowStyle())
        tblCentro.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblCentro.Size = New Size(354, 500)
        tblCentro.TabIndex = 0
        ' 
        ' pnlFormulario
        ' 
        pnlFormulario.Controls.Add(tblForm)
        pnlFormulario.Controls.Add(_pnlAcento)
        _pnlAcento.BringToFront()
        pnlFormulario.Dock = DockStyle.Fill
        pnlFormulario.Location = New Point(3, 77)
        pnlFormulario.Name = "pnlFormulario"
        pnlFormulario.Size = New Size(348, 346)
        pnlFormulario.TabIndex = 0
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 1
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblForm.Controls.Add(lblTitulo, 0, 0)
        tblForm.Controls.Add(lblSubtitulo, 0, 1)
        tblForm.Controls.Add(lblUsuario, 0, 2)
        tblForm.Controls.Add(pnlUsuario, 0, 3)
        tblForm.Controls.Add(lblContrasena, 0, 4)
        tblForm.Controls.Add(pnlContrasena, 0, 5)
        tblForm.Controls.Add(lblError, 0, 6)
        tblForm.Controls.Add(btnIngresar, 0, 7)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(0, 0)
        tblForm.Name = "tblForm"
        tblForm.Padding = New Padding(38, 0, 38, 0)
        tblForm.RowCount = 8
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tblForm.RowStyles.Add(New RowStyle())
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0F))
        tblForm.RowStyles.Add(New RowStyle())
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
        tblForm.Size = New Size(348, 346)
        tblForm.TabIndex = 0
        ' 
        ' _pnlAcento
        ' 
        _pnlAcento.BackColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        _pnlAcento.Location = New Point(134, 36)
        _pnlAcento.Name = "_pnlAcento"
        _pnlAcento.Size = New Size(80, 2)
        _pnlAcento.TabIndex = 9
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.BackColor = Color.Transparent
        lblTitulo.Font = New Font("Segoe UI", 18.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitulo.ForeColor = Color.FromArgb(CByte(237), CByte(237), CByte(240))
        lblTitulo.Location = New Point(41, 4)
        lblTitulo.Margin = New Padding(3, 4, 3, 0)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(252, 35)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "Expediente Criminal"
        ' 
        ' lblSubtitulo
        ' 
        lblSubtitulo.BackColor = Color.Transparent
        lblSubtitulo.Dock = DockStyle.Fill
        lblSubtitulo.ForeColor = Color.FromArgb(CByte(154), CByte(154), CByte(163))
        lblSubtitulo.Location = New Point(41, 44)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Size = New Size(266, 44)
        lblSubtitulo.TabIndex = 1
        lblSubtitulo.Text = """Detrás de cada caso hay una historia que cambió el mundo"""
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsuario
        ' 
        lblUsuario.AutoSize = True
        lblUsuario.BackColor = Color.Transparent
        lblUsuario.ForeColor = Color.FromArgb(CByte(154), CByte(154), CByte(163))
        lblUsuario.Location = New Point(41, 94)
        lblUsuario.Margin = New Padding(3, 6, 3, 2)
        lblUsuario.Name = "lblUsuario"
        lblUsuario.Size = New Size(47, 15)
        lblUsuario.TabIndex = 2
        lblUsuario.Text = "Usuario"
        ' 
        ' pnlUsuario
        ' 
        pnlUsuario.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        pnlUsuario.Controls.Add(picUsuario)
        pnlUsuario.Controls.Add(txtUsuario)
        pnlUsuario.Dock = DockStyle.Fill
        pnlUsuario.Location = New Point(41, 115)
        pnlUsuario.Margin = New Padding(3, 4, 3, 4)
        pnlUsuario.Name = "pnlUsuario"
        pnlUsuario.Size = New Size(266, 38)
        pnlUsuario.TabIndex = 3
        ' 
        ' picUsuario
        ' 
        picUsuario.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        picUsuario.Location = New Point(12, 6)
        picUsuario.Name = "picUsuario"
        picUsuario.Size = New Size(26, 26)
        picUsuario.SizeMode = PictureBoxSizeMode.Zoom
        picUsuario.TabIndex = 0
        picUsuario.TabStop = False
        ' 
        ' txtUsuario
        ' 
        txtUsuario.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        txtUsuario.BorderStyle = BorderStyle.None
        txtUsuario.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsuario.ForeColor = Color.FromArgb(CByte(237), CByte(237), CByte(240))
        txtUsuario.Location = New Point(46, 9)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(210, 19)
        txtUsuario.TabIndex = 1
        ' 
        ' lblContrasena
        ' 
        lblContrasena.AutoSize = True
        lblContrasena.BackColor = Color.Transparent
        lblContrasena.ForeColor = Color.FromArgb(CByte(154), CByte(154), CByte(163))
        lblContrasena.Location = New Point(41, 163)
        lblContrasena.Margin = New Padding(3, 6, 3, 2)
        lblContrasena.Name = "lblContrasena"
        lblContrasena.Size = New Size(67, 15)
        lblContrasena.TabIndex = 4
        lblContrasena.Text = "Contraseña"
        ' 
        ' pnlContrasena
        ' 
        pnlContrasena.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        pnlContrasena.Controls.Add(picContrasena)
        pnlContrasena.Controls.Add(txtContrasena)
        pnlContrasena.Dock = DockStyle.Fill
        pnlContrasena.Location = New Point(41, 184)
        pnlContrasena.Margin = New Padding(3, 4, 3, 4)
        pnlContrasena.Name = "pnlContrasena"
        pnlContrasena.Size = New Size(266, 38)
        pnlContrasena.TabIndex = 5
        ' 
        ' picContrasena
        ' 
        picContrasena.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        picContrasena.Location = New Point(12, 6)
        picContrasena.Name = "picContrasena"
        picContrasena.Size = New Size(26, 26)
        picContrasena.SizeMode = PictureBoxSizeMode.Zoom
        picContrasena.TabIndex = 0
        picContrasena.TabStop = False
        ' 
        ' txtContrasena
        ' 
        txtContrasena.BackColor = Color.FromArgb(CByte(12), CByte(12), CByte(15))
        txtContrasena.BorderStyle = BorderStyle.None
        txtContrasena.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtContrasena.ForeColor = Color.FromArgb(CByte(237), CByte(237), CByte(240))
        txtContrasena.Location = New Point(46, 9)
        txtContrasena.Name = "txtContrasena"
        txtContrasena.Size = New Size(210, 19)
        txtContrasena.TabIndex = 6
        txtContrasena.UseSystemPasswordChar = True
        ' 
        ' lblError
        ' 
        lblError.Dock = DockStyle.Fill
        lblError.ForeColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        lblError.Location = New Point(38, 226)
        lblError.Margin = New Padding(0)
        lblError.Name = "lblError"
        lblError.Size = New Size(272, 22)
        lblError.TabIndex = 7
        lblError.Text = " "
        lblError.Visible = False
        ' 
        ' btnIngresar
        ' 
        btnIngresar.BackColor = Color.FromArgb(CByte(110), CByte(0), CByte(21))
        btnIngresar.Cursor = Cursors.Hand
        btnIngresar.Dock = DockStyle.Fill
        btnIngresar.FlatAppearance.BorderSize = 0
        btnIngresar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(193), CByte(0), CByte(40))
        btnIngresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(155), CByte(0), CByte(32))
        btnIngresar.FlatStyle = FlatStyle.Flat
        btnIngresar.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnIngresar.ForeColor = Color.White
        btnIngresar.Location = New Point(41, 248)
        btnIngresar.Margin = New Padding(3, 0, 3, 0)
        btnIngresar.Name = "btnIngresar"
        btnIngresar.Size = New Size(266, 98)
        btnIngresar.TabIndex = 8
        btnIngresar.Text = "Ingresar"
        btnIngresar.UseVisualStyleBackColor = False
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(11), CByte(11), CByte(13))
        ClientSize = New Size(784, 500)
        Controls.Add(pnlFondo)
        Controls.Add(pnlLogin)
        MinimumSize = New Size(740, 480)
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Encarta - Inicio de sesion"
        pnlFondo.ResumeLayout(False)
        pnlFondo.PerformLayout()
        pnlLogin.ResumeLayout(False)
        tblCentro.ResumeLayout(False)
        pnlFormulario.ResumeLayout(False)
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        AddHandler Me.pnlLogin.Paint, AddressOf Me.pnlLogin_Paint
        pnlUsuario.ResumeLayout(False)
        pnlUsuario.PerformLayout()
        CType(picUsuario, ComponentModel.ISupportInitialize).EndInit()
        pnlContrasena.ResumeLayout(False)
        pnlContrasena.PerformLayout()
        CType(picContrasena, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlFondo As PanelFondoAnimado
    Friend WithEvents pnlLogin As System.Windows.Forms.Panel
    Friend WithEvents ctlAudio As ControlAudio
    Friend WithEvents tblCentro As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlFormulario As System.Windows.Forms.Panel
    Friend WithEvents tblForm As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents lblSubtitulo As System.Windows.Forms.Label
    Friend WithEvents lblUsuario As System.Windows.Forms.Label
    Friend WithEvents pnlUsuario As System.Windows.Forms.Panel
    Friend WithEvents picUsuario As System.Windows.Forms.PictureBox
    Friend WithEvents txtUsuario As System.Windows.Forms.TextBox
    Friend WithEvents lblContrasena As System.Windows.Forms.Label
    Friend WithEvents pnlContrasena As System.Windows.Forms.Panel
    Friend WithEvents picContrasena As System.Windows.Forms.PictureBox
    Friend WithEvents txtContrasena As System.Windows.Forms.TextBox
    Friend WithEvents lblError As System.Windows.Forms.Label
    Friend WithEvents btnIngresar As BotonAnimado
    Friend WithEvents _pnlAcento As System.Windows.Forms.Panel

End Class

