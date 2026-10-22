Public Class frmLogin

    ' Estado visual de los campos con icono
    Private _usuarioActivo As Boolean = False
    Private _contrasenaActiva As Boolean = False

    ' Animaciones
    Private ReadOnly _animBordeUsuario As New Animador()
    Private ReadOnly _animBordeContrasena As New Animador()
    Private ReadOnly _animError As New Animador()
    Private ReadOnly _animIngresar As AnimadorBoton

    Private _colorBordeUsuario As Color = Tema.Borde
    Private _colorBordeContrasena As Color = Tema.Borde
    Private _bordeDesdeUsuario As Color = Tema.Borde
    Private _bordeHaciaUsuario As Color = Tema.Borde
    Private _bordeDesdeContrasena As Color = Tema.Borde
    Private _bordeHaciaContrasena As Color = Tema.Borde

    Private _colorError As Color = Tema.ErrorColor
    Private _errorDesde As Color = Tema.FondoPanel
    Private _errorHacia As Color = Tema.ErrorColor

    Public Sub New()
        InitializeComponent()
        CargarIconos()
        CargarFondo()

        _animIngresar = New AnimadorBoton(btnIngresar, Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)

        AddHandler _animBordeUsuario.Frame, AddressOf AlFrameBordeUsuario
        AddHandler _animBordeContrasena.Frame, AddressOf AlFrameBordeContrasena
        AddHandler _animError.Frame, AddressOf AlFrameError

        lblError.ForeColor = _colorError

        FadeFormulario.Aplicar(Me, 260, soloPrimeraVez:=True)
    End Sub

    ' Carga el fondo del login desde el recurso embebido del ensamblado.
    ' Si el resx del formulario perdio la entrada (VS lo regenera), este
    ' metodo lo restaura desde el archivo embebido Resources\background.jpeg.
    Private Sub CargarFondo()
        If pnlFondo.BackgroundImage IsNot Nothing Then Return
        Dim fondo As Image = UtilidadesImagen.CargarRecurso("background.jpeg")
        If fondo IsNot Nothing Then
            pnlFondo.BackgroundImage = fondo
            pnlFondo.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub CargarIconos()
        picUsuario.Image = Iconos.ObtenerIconoUsuario(Iconos.EstadoIcono.Inactivo)
        picContrasena.Image = Iconos.ObtenerIconoContrasena(Iconos.EstadoIcono.Inactivo)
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
            ' Acceso correcto: abre el menu y oculta el login
            Me.Hide()
            frmMenu.MostrarMenu()
        Else
            MostrarError("Usuario o contraseña incorrectos.")
            txtContrasena.Clear()
            txtContrasena.Focus()
        End If
    End Sub

    Private Sub MostrarError(mensaje As String)
        lblError.Text = mensaje
        lblError.Visible = True

        _errorDesde = _colorError
        _errorHacia = Tema.ErrorColor

        If Not SystemInformation.UIEffectsEnabled Then
            _colorError = Tema.ErrorColor
            lblError.ForeColor = _colorError
            Return
        End If

        _colorError = Tema.FondoPanel
        lblError.ForeColor = _colorError
        _animError.Iniciar(180)
    End Sub

    Private Sub AlFrameError(progreso As Double)
        _colorError = Colores.Mezclar(_errorDesde, _errorHacia, progreso)
        If Not lblError.IsDisposed Then lblError.ForeColor = _colorError
    End Sub

    ' Metodo usado por frmMenu para volver al login
    Friend Sub RegresarDelMenu()
        txtUsuario.Clear()
        txtContrasena.Clear()

        _animError.Detener()
        _colorError = Tema.ErrorColor
        lblError.ForeColor = _colorError
        lblError.Visible = False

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
        _bordeDesdeUsuario = _colorBordeUsuario
        _bordeHaciaUsuario = If(activo, Tema.VinotintoHover, Tema.Borde)

        If Not SystemInformation.UIEffectsEnabled Then
            _colorBordeUsuario = _bordeHaciaUsuario
            pnlUsuario.Invalidate()
            Return
        End If

        _animBordeUsuario.Iniciar(150)
    End Sub

    Private Sub AnimarBordeContrasena(activo As Boolean)
        _bordeDesdeContrasena = _colorBordeContrasena
        _bordeHaciaContrasena = If(activo, Tema.VinotintoHover, Tema.Borde)

        If Not SystemInformation.UIEffectsEnabled Then
            _colorBordeContrasena = _bordeHaciaContrasena
            pnlContrasena.Invalidate()
            Return
        End If

        _animBordeContrasena.Iniciar(150)
    End Sub

    Private Sub AlFrameBordeUsuario(progreso As Double)
        _colorBordeUsuario = Colores.Mezclar(_bordeDesdeUsuario, _bordeHaciaUsuario, progreso)
        pnlUsuario.Invalidate()
    End Sub

    Private Sub AlFrameBordeContrasena(progreso As Double)
        _colorBordeContrasena = Colores.Mezclar(_bordeDesdeContrasena, _bordeHaciaContrasena, progreso)
        pnlContrasena.Invalidate()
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
        DibujarBorde(e.Graphics, pnlUsuario.ClientRectangle, _colorBordeUsuario)
    End Sub

    Private Sub pnlContrasena_Paint(sender As Object, e As PaintEventArgs) Handles pnlContrasena.Paint
        DibujarBorde(e.Graphics, pnlContrasena.ClientRectangle, _colorBordeContrasena)
    End Sub

    Private Sub DibujarBorde(g As Graphics, rect As Rectangle, color As Color)
        Using lapiz As New Pen(color, 1.0F)
            g.DrawRectangle(lapiz, rect.X, rect.Y, rect.Width - 1, rect.Height - 1)
        End Using
    End Sub

    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _animBordeUsuario.Dispose()
        _animBordeContrasena.Dispose()
        _animError.Dispose()
        If _animIngresar IsNot Nothing Then _animIngresar.Dispose()
    End Sub

End Class
