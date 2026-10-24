Public Class frmLogin

    ' Estado visual de los campos con icono
    Private _usuarioActivo As Boolean = False
    Private _contrasenaActiva As Boolean = False

    ' Animaciones
    Private ReadOnly _animBordeUsuario As New Animador()
    Private ReadOnly _animBordeContrasena As New Animador()
    Private ReadOnly _animError As New Animador()
    Private ReadOnly _animErrorShake As New Animador()
    Private ReadOnly _animEntrada As New Animador()

    Private _colorBordeUsuario As Color = Tema.Borde
    Private _colorBordeContrasena As Color = Tema.Borde
    Private _bordeDesdeUsuario As Color = Tema.Borde
    Private _bordeHaciaUsuario As Color = Tema.Borde
    Private _bordeDesdeContrasena As Color = Tema.Borde
    Private _bordeHaciaContrasena As Color = Tema.Borde

    Private _colorError As Color = Tema.ErrorColor
    Private _errorDesde As Color = Tema.FondoPanel
    Private _errorHacia As Color = Tema.ErrorColor

    Private _focoUsuario As Boolean = False
    Private _focoContrasena As Boolean = False
    Private _progresoFocoUsuario As Double = 0.0
    Private _progresoFocoContrasena As Double = 0.0

    Private _entradaIniciada As Boolean
    Private _ingresando As Boolean

    Public Sub New()
        InitializeComponent()
        CargarIconos()
        CargarFondo()

        btnIngresar.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnIngresar.MostrarChevron = False
        btnIngresar.DesplazamientoHover = 3

        AddHandler _animBordeUsuario.Frame, AddressOf AlFrameBordeUsuario
        AddHandler _animBordeContrasena.Frame, AddressOf AlFrameBordeContrasena
        AddHandler _animError.Frame, AddressOf AlFrameError
        AddHandler _animErrorShake.Frame, AddressOf AlFrameErrorShake
        AddHandler _animEntrada.Frame, AddressOf AlFrameEntrada
        AddHandler Me.VisibleChanged, AddressOf frmLogin_VisibleChanged
        AddHandler Me.Resize, AddressOf ReposicionarAcento
        AddHandler Me.Resize, AddressOf AjustarProporciones

        lblError.ForeColor = _colorError
        ReposicionarAcento(Me, EventArgs.Empty)
        AjustarProporciones(Me, EventArgs.Empty)

        TransicionFormulario.Aplicar(Me, 260, animarCierre:=True)
    End Sub

    ' Carga el fondo del login desde el recurso embebido del ensamblado.
    ' Si el resx del formulario perdio la entrada (VS lo regenera), este
    ' metodo lo restaura desde el archivo embebido Resources\background.jpeg.
    Private Sub CargarFondo()
        If pnlFondo.BackgroundImage Is Nothing Then
            Dim fondo As Image = UtilidadesImagen.CargarRecurso("background.jpeg")
            If fondo IsNot Nothing Then
                pnlFondo.BackgroundImage = fondo
                pnlFondo.BackgroundImageLayout = ImageLayout.Stretch
            End If
        End If

        pnlFondo.OpacidadVelo = 25
        ' Fondo estable: el movimiento queda en la entrada, el destello y el foco.
        pnlFondo.AnimarFondo = False
        pnlFondo.Logo = UtilidadesImagen.CargarRecurso("encarta-logo.png")
        pnlFondo.TamanoLogo = 64
        pnlFondo.PosicionLogo = ContentAlignment.BottomLeft
        pnlFondo.MarcaTexto = "ARCHIVO CRIMINAL"
    End Sub

    Private Sub pnlLogin_Paint(sender As Object, e As PaintEventArgs)
        Using borde As New Pen(Tema.Borde, 1.0F)
            e.Graphics.DrawRectangle(borde, 0, 0,
                                     Math.Max(0, pnlLogin.Width - 1),
                                     Math.Max(0, pnlLogin.Height - 1))
        End Using
        Using acento As New SolidBrush(Tema.VinotintoHover)
            e.Graphics.FillRectangle(acento, 0, 0, pnlLogin.Width, 2)
        End Using
    End Sub

    Private Sub CargarIconos()
        picUsuario.Image = Iconos.ObtenerIconoUsuario(Iconos.EstadoIcono.Inactivo)
        picContrasena.Image = Iconos.ObtenerIconoContrasena(Iconos.EstadoIcono.Inactivo)
    End Sub

    Private Sub frmLogin_VisibleChanged(sender As Object, e As EventArgs)
        If Me.Visible Then
            IniciarEntrada()
        Else
            _entradaIniciada = False
            _animEntrada.Detener()
            _pnlAcento.Visible = False
            AudioEncarta.CortarGrito()
        End If
    End Sub

    Private Sub IniciarEntrada()
        If _entradaIniciada Then Return
        _entradaIniciada = True
        _pnlAcento.Visible = True

        If Not SystemInformation.UIEffectsEnabled Then
            AplicarEntrada(620.0)
            btnIngresar.Entrar(Tema.FondoPanel, 0)
            Return
        End If

        AplicarEntrada(0.0)
        _animEntrada.Iniciar(620, 0, AddressOf Easing.Lineal)
        pnlFondo.Destello(1000)
        btnIngresar.Entrar(Tema.FondoPanel, 320)
        AudioEncarta.IniciarGrito()
    End Sub

    Private Sub AlFrameEntrada(progreso As Double)
        AplicarEntrada(progreso * 620.0)
    End Sub

    ' t se mide en milisegundos desde el inicio de la entrada.
    Private Sub AplicarEntrada(t As Double)
        Dim lTitulo As Double = Easing.SalidaCubica(Movimiento.Acotar(t / 220.0))
        Dim lSubtitulo As Double = Easing.SalidaCubica(Movimiento.Acotar((t - 60.0) / 240.0))
        Dim lUsuario As Double = Easing.SalidaCubica(Movimiento.Acotar((t - 140.0) / 240.0))
        Dim lContrasena As Double = Easing.SalidaCubica(Movimiento.Acotar((t - 210.0) / 240.0))
        Dim lAcento As Double = Easing.SalidaCubica(Movimiento.Acotar((t - 120.0) / 320.0))

        lblTitulo.ForeColor = Colores.Mezclar(Tema.FondoPanel, Tema.TextoPrincipal, lTitulo)
        lblSubtitulo.ForeColor = Colores.Mezclar(Tema.FondoPanel, Tema.TextoSecundario, lSubtitulo)
        lblUsuario.ForeColor = Colores.Mezclar(Tema.FondoPanel, Tema.TextoSecundario, lUsuario)
        lblContrasena.ForeColor = Colores.Mezclar(Tema.FondoPanel, Tema.TextoSecundario, lContrasena)

        Dim colorUsuario As Color = Colores.Mezclar(Tema.FondoPanel, Tema.FondoCampo, lUsuario)
        pnlUsuario.BackColor = colorUsuario
        picUsuario.BackColor = colorUsuario
        txtUsuario.BackColor = colorUsuario

        Dim colorContrasena As Color = Colores.Mezclar(Tema.FondoPanel, Tema.FondoCampo, lContrasena)
        pnlContrasena.BackColor = colorContrasena
        picContrasena.BackColor = colorContrasena
        txtContrasena.BackColor = colorContrasena

        Dim dxUsuario As Integer = CInt(Math.Round((1.0 - lUsuario) * 6.0))
        Dim zoomUsuario As Integer = CInt(Math.Round(2.0 * _progresoFocoUsuario))
        picUsuario.Left = 12 - dxUsuario - zoomUsuario
        txtUsuario.Left = 46 - dxUsuario

        Dim dxContrasena As Integer = CInt(Math.Round((1.0 - lContrasena) * 6.0))
        Dim zoomContrasena As Integer = CInt(Math.Round(2.0 * _progresoFocoContrasena))
        picContrasena.Left = 12 - dxContrasena - zoomContrasena
        txtContrasena.Left = 46 - dxContrasena

        _pnlAcento.Width = CInt(Math.Round(80.0 * lAcento))
        ReposicionarAcento(Me, EventArgs.Empty)
    End Sub

    Private Sub ReposicionarAcento(sender As Object, e As EventArgs)
        If _pnlAcento Is Nothing Then Return
        Dim ancho As Integer = _pnlAcento.Width
        _pnlAcento.Left = CInt((pnlFormulario.ClientSize.Width - ancho) / 2)
        _pnlAcento.Top = Math.Max(0, lblTitulo.Bottom - 8)
    End Sub

    Private Sub AjustarProporciones(sender As Object, e As EventArgs)
        If Diseno.EnDiseno OrElse pnlLogin Is Nothing Then Return

        Dim escala As Double = Math.Max(1.0R, DeviceDpi / 96.0R)
        Dim minimo As Integer = CInt(Math.Round(354 * escala))
        Dim maximo As Integer = CInt(Math.Round(520 * escala))
        Dim objetivo As Integer = CInt(ClientSize.Width * 0.36R)
        Dim ancho As Integer = Math.Min(maximo, Math.Max(minimo, objetivo))

        If pnlLogin.Width <> ancho Then pnlLogin.Width = ancho
    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Autenticar()
    End Sub

    Private Sub txtUsuario_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Autenticar()
        End If
    End Sub

    Private Sub txtContrasena_KeyDown(sender As Object, e As KeyEventArgs) Handles txtContrasena.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Autenticar()
        End If
    End Sub

    Private Sub Autenticar()
        If _ingresando Then Return

        ' Validacion basica
        If txtUsuario.Text.Trim().Length = 0 AndAlso txtContrasena.Text.Length = 0 Then
            MostrarError("Ingrese usuario y contraseña.")
            Return
        End If
        If txtUsuario.Text.Trim().Length = 0 Then
            MostrarError("Ingrese el usuario.")
            txtUsuario.Focus()
            Return
        End If
        If txtContrasena.Text.Length = 0 Then
            MostrarError("Ingrese la contraseña.")
            txtContrasena.Focus()
            Return
        End If

        If Credenciales.Validar(txtUsuario.Text.Trim(), txtContrasena.Text) Then
            _ingresando = True
            btnIngresar.Enabled = False

            TransicionFormulario.Ocultar(Me, Sub()
                                                   Me.Hide()
                                                   btnIngresar.Enabled = True
                                                   _ingresando = False
                                                   frmMenu.MostrarMenu()
                                               End Sub, 180)
        Else
            MostrarError("Usuario o contraseña incorrectos.")
            txtContrasena.Clear()
            txtContrasena.Focus()
        End If
    End Sub

    Private Sub MostrarError(mensaje As String)
        lblError.Text = mensaje
        lblError.Visible = True
        lblError.Padding = New Padding(0)

        _errorDesde = _colorError
        _errorHacia = Tema.ErrorColor

        If Not SystemInformation.UIEffectsEnabled Then
            _colorError = Tema.ErrorColor
            lblError.ForeColor = _colorError
            lblError.Padding = New Padding(0)
            Return
        End If

        _colorError = Tema.FondoPanel
        lblError.ForeColor = _colorError
        _animError.Iniciar(180)
        _animErrorShake.Detener()
        _animErrorShake.Iniciar(320, 0, AddressOf Easing.Lineal)
    End Sub

    Private Sub AlFrameError(progreso As Double)
        _colorError = Colores.Mezclar(_errorDesde, _errorHacia, progreso)
        If Not lblError.IsDisposed Then lblError.ForeColor = _colorError
    End Sub

    Private Sub AlFrameErrorShake(progreso As Double)
        If lblError.IsDisposed Then Return

        Dim amplitud As Double = 6.0 * (1.0 - progreso)
        Dim dx As Integer = CInt(Math.Round(Math.Sin(progreso * Math.PI * 6.0) * amplitud))
        If dx >= 0 Then
            lblError.Padding = New Padding(dx, 0, 0, 0)
        Else
            lblError.Padding = New Padding(0, 0, -dx, 0)
        End If

        If progreso >= 1.0 Then lblError.Padding = New Padding(0)
    End Sub

    ' Metodo usado por frmMenu para volver al login
    Friend Sub RegresarDelMenu()
        txtUsuario.Clear()
        txtContrasena.Clear()

        _animError.Detener()
        _animErrorShake.Detener()
        lblError.Padding = New Padding(0)
        _colorError = Tema.ErrorColor
        lblError.ForeColor = _colorError
        lblError.Visible = False

        _entradaIniciada = False
        _ingresando = False
        btnIngresar.Enabled = True

        _animEntrada.Detener()
        _pnlAcento.Width = 0
        _pnlAcento.Visible = False

        _usuarioActivo = False
        _contrasenaActiva = False
        _focoUsuario = False
        _focoContrasena = False
        _progresoFocoUsuario = 0.0
        _progresoFocoContrasena = 0.0
        picUsuario.Image = Iconos.ObtenerIconoUsuario(Iconos.EstadoIcono.Inactivo)
        picContrasena.Image = Iconos.ObtenerIconoContrasena(Iconos.EstadoIcono.Inactivo)
        AplicarZoomIcono(picUsuario, 0.0)
        AplicarZoomIcono(picContrasena, 0.0)

        If SystemInformation.UIEffectsEnabled Then
            Me.Opacity = 0.0R
            AplicarEntrada(0.0)
        Else
            Me.Opacity = 1.0R
            AplicarEntrada(620.0)
        End If

        Me.Show()
        Me.BringToFront()
        txtUsuario.Focus()
    End Sub

    ' ------------------------------------------------------------------
    ' Efecto de foco en los campos con icono
    ' ------------------------------------------------------------------

    Private Sub txtUsuario_Enter(sender As Object, e As EventArgs) Handles txtUsuario.Enter
        _usuarioActivo = True
        picUsuario.Image = Iconos.ObtenerIconoUsuario(Iconos.EstadoIcono.Activo)
        AnimarBordeUsuario(True)
    End Sub

    Private Sub txtUsuario_Leave(sender As Object, e As EventArgs) Handles txtUsuario.Leave
        _usuarioActivo = False
        picUsuario.Image = Iconos.ObtenerIconoUsuario(Iconos.EstadoIcono.Inactivo)
        AnimarBordeUsuario(False)
    End Sub

    Private Sub txtContrasena_Enter(sender As Object, e As EventArgs) Handles txtContrasena.Enter
        _contrasenaActiva = True
        picContrasena.Image = Iconos.ObtenerIconoContrasena(Iconos.EstadoIcono.Activo)
        AnimarBordeContrasena(True)
    End Sub

    Private Sub txtContrasena_Leave(sender As Object, e As EventArgs) Handles txtContrasena.Leave
        _contrasenaActiva = False
        picContrasena.Image = Iconos.ObtenerIconoContrasena(Iconos.EstadoIcono.Inactivo)
        AnimarBordeContrasena(False)
    End Sub

    Private Sub AnimarBordeUsuario(activo As Boolean)
        _focoUsuario = activo
        _bordeDesdeUsuario = _colorBordeUsuario
        _bordeHaciaUsuario = If(activo, Tema.VinotintoHover, Tema.Borde)

        If Not SystemInformation.UIEffectsEnabled Then
            _colorBordeUsuario = _bordeHaciaUsuario
            _progresoFocoUsuario = If(activo, 1.0, 0.0)
            AplicarZoomIcono(picUsuario, _progresoFocoUsuario)
            pnlUsuario.Invalidate()
            Return
        End If

        _animBordeUsuario.Iniciar(150, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AnimarBordeContrasena(activo As Boolean)
        _focoContrasena = activo
        _bordeDesdeContrasena = _colorBordeContrasena
        _bordeHaciaContrasena = If(activo, Tema.VinotintoHover, Tema.Borde)

        If Not SystemInformation.UIEffectsEnabled Then
            _colorBordeContrasena = _bordeHaciaContrasena
            _progresoFocoContrasena = If(activo, 1.0, 0.0)
            AplicarZoomIcono(picContrasena, _progresoFocoContrasena)
            pnlContrasena.Invalidate()
            Return
        End If

        _animBordeContrasena.Iniciar(150, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameBordeUsuario(progreso As Double)
        _colorBordeUsuario = Colores.Mezclar(_bordeDesdeUsuario, _bordeHaciaUsuario, progreso)
        _progresoFocoUsuario = If(_focoUsuario, progreso, 1.0 - progreso)
        AplicarZoomIcono(picUsuario, _progresoFocoUsuario)
        pnlUsuario.Invalidate()
    End Sub

    Private Sub AlFrameBordeContrasena(progreso As Double)
        _colorBordeContrasena = Colores.Mezclar(_bordeDesdeContrasena, _bordeHaciaContrasena, progreso)
        _progresoFocoContrasena = If(_focoContrasena, progreso, 1.0 - progreso)
        AplicarZoomIcono(picContrasena, _progresoFocoContrasena)
        pnlContrasena.Invalidate()
    End Sub

    Private Sub AplicarZoomIcono(pic As PictureBox, progreso As Double)
        Dim tamano As Integer = 26 + CInt(Math.Round(4.0 * progreso))
        pic.Size = New Size(tamano, tamano)
        pic.Left = 12 - CInt(Math.Round(2.0 * progreso))
        pic.Top = 6 - CInt(Math.Round(2.0 * progreso))
    End Sub

    ' Clic en el panel o el icono => enfocar el campo
    Private Sub pnlUsuario_Click(sender As Object, e As EventArgs) Handles pnlUsuario.Click, picUsuario.Click
        txtUsuario.Focus()
    End Sub

    Private Sub pnlContrasena_Click(sender As Object, e As EventArgs) Handles pnlContrasena.Click, picContrasena.Click
        txtContrasena.Focus()
    End Sub

    ' Dibuja el borde del campo según su estado de foco
    Private Sub pnlUsuario_Paint(sender As Object, e As PaintEventArgs) Handles pnlUsuario.Paint
        DibujarBorde(e.Graphics, pnlUsuario.ClientRectangle, _colorBordeUsuario, _progresoFocoUsuario)
    End Sub

    Private Sub pnlContrasena_Paint(sender As Object, e As PaintEventArgs) Handles pnlContrasena.Paint
        DibujarBorde(e.Graphics, pnlContrasena.ClientRectangle, _colorBordeContrasena, _progresoFocoContrasena)
    End Sub

    Private Sub DibujarBorde(g As Graphics, rect As Rectangle, color As Color, glow As Double)
        Using lapiz As New Pen(color, 1.0F)
            g.DrawRectangle(lapiz, rect.X, rect.Y, rect.Width - 1, rect.Height - 1)
        End Using

        If glow > 0.01 Then
            Using brillo As New Pen(Color.FromArgb(CInt(70 * glow), Tema.VinotintoActivo), 2.0F)
                g.DrawRectangle(brillo, rect.X + 1, rect.Y + 1,
                                Math.Max(0, rect.Width - 3), Math.Max(0, rect.Height - 3))
            End Using
        End If
    End Sub

    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        AudioEncarta.DetenerTodo()
        _animBordeUsuario.Dispose()
        _animBordeContrasena.Dispose()
        _animError.Dispose()
        _animErrorShake.Dispose()
        _animEntrada.Dispose()
    End Sub

End Class
