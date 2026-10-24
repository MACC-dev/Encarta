Public Class frmMenu

    Private Shared _instancia As frmMenu

    Private ReadOnly _animCabecera As New Animador()
    Private ReadOnly _animOpacidad As New Animador()

    Private _topTituloFinal As Integer
    Private _topSubtituloFinal As Integer
    Private _entradaIniciada As Boolean
    Private _saliendo As Boolean
    Private _opacidadDesde As Double
    Private _opacidadHacia As Double
    Private _cierreForzado As Boolean

    Public Sub New()
        InitializeComponent()

        ' La tabla central ocupa todo el formulario; los títulos deben quedar
        ' por encima para que la transparencia no los tape.
        _pnlAcento.BringToFront()
        lblSubtitulo.BringToFront()
        lblTitulo.BringToFront()
        _lblFooter.BringToFront()

        btnNacionales.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnInternacionales.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnSalir.Configurar(Tema.Borde, Tema.VinotintoHover, Tema.Vinotinto)

        AddHandler _animCabecera.Frame, AddressOf AlFrameCabecera
        AddHandler _animOpacidad.Frame, AddressOf AlFrameOpacidad
        AddHandler _animOpacidad.Finalizado, AddressOf AlFinOpacidad
        AddHandler Me.Resize, AddressOf CentrarCabecera
        AddHandler Me.Resize, AddressOf AjustarProporciones
        AddHandler Me.VisibleChanged, AddressOf frmMenu_VisibleChanged

        ' Centra la cabecera de inmediato (el tamaño no cambia al mostrar -> no dispara Resize)
        AjustarProporciones(Me, EventArgs.Empty)
        CentrarCabecera(Me, EventArgs.Empty)
        _topTituloFinal = lblTitulo.Top
        _topSubtituloFinal = lblSubtitulo.Top

        CargarFondo()

        TransicionFormulario.Aplicar(Me, 260, animarCierre:=False)
    End Sub

    ' Fallback: si el diseñador no dejó la imagen cargada, se intenta aquí.
    Private Sub CargarFondo()
        If _fondo Is Nothing Then Return

        If _fondo.BackgroundImage Is Nothing Then
            _fondo.BackgroundImage = UtilidadesImagen.CargarRecurso("background-menu.jpg")
        End If
        If _fondo.Logo Is Nothing Then
            _fondo.Logo = UtilidadesImagen.CargarRecurso("encarta-logo.png")
        End If
    End Sub

    ' Metodo estatico para abrir el menu desde el login. Se reutiliza una
    ' sola instancia para no acumular ventanas ocultas.
    Friend Shared Sub MostrarMenu()
        If _instancia Is Nothing OrElse _instancia.IsDisposed Then
            _instancia = New frmMenu()
        End If

        If _instancia.Visible Then
            _instancia.BringToFront()
            Return
        End If

        _instancia.PrepararParaMostrar()
        _instancia.Show()
        _instancia.BringToFront()
    End Sub

    Private Sub PrepararParaMostrar()
        _saliendo = False
        _entradaIniciada = False
        _animCabecera.Detener()
        _animOpacidad.Detener()
        _pnlAcento.Width = 0
        _pnlAcento.Visible = False

        If SystemInformation.UIEffectsEnabled Then
            Me.Opacity = 0.0R
        Else
            Me.Opacity = 1.0R
        End If
    End Sub

    ' Centra horizontalmente el titulo y el subtitulo en la ventana
    ' para que ambos queden alineados sobre el mismo eje central.
    Private Sub AjustarProporciones(sender As Object, e As EventArgs)
        If Diseno.EnDiseno OrElse tblOpciones Is Nothing OrElse tblOpciones.ColumnStyles.Count = 0 Then Return

        Dim escala As Double = Math.Max(1.0R, DeviceDpi / 96.0R)
        Dim minimo As Integer = CInt(Math.Round(500 * escala))
        Dim maximo As Integer = CInt(Math.Round(620 * escala))
        Dim objetivo As Integer = CInt(ClientSize.Width * 0.42R)
        Dim ancho As Integer = Math.Min(maximo, Math.Max(minimo, objetivo))

        If CInt(tblOpciones.ColumnStyles(0).Width) <> ancho Then
            tblOpciones.ColumnStyles(0).Width = ancho
            tblOpciones.PerformLayout()
        End If
    End Sub

    Private Sub CentrarCabecera(sender As Object, e As EventArgs)
        lblTitulo.Left = CInt((Me.ClientSize.Width - lblTitulo.Width) / 2)
        lblSubtitulo.Left = CInt((Me.ClientSize.Width - lblSubtitulo.Width) / 2)

        _pnlAcento.Top = lblSubtitulo.Bottom + 10
        _pnlAcento.Left = CInt((Me.ClientSize.Width - _pnlAcento.Width) / 2)

        _lblFooter.Left = CInt((Me.ClientSize.Width - _lblFooter.Width) / 2)
        _lblFooter.Top = Math.Max(0, Me.ClientSize.Height - 30)
    End Sub

    Private Sub frmMenu_VisibleChanged(sender As Object, e As EventArgs)
        If Me.Visible Then
            IniciarEntradaMenu()
        Else
            _entradaIniciada = False
            _animCabecera.Detener()
            _pnlAcento.Visible = False
        End If
    End Sub

    Private Sub IniciarEntradaMenu()
        If _entradaIniciada Then Return
        _entradaIniciada = True

        If Not SystemInformation.UIEffectsEnabled Then
            lblTitulo.Top = _topTituloFinal
            lblSubtitulo.Top = _topSubtituloFinal
            lblTitulo.ForeColor = Tema.TextoPrincipal
            lblSubtitulo.ForeColor = Tema.TextoSecundario
            _pnlAcento.Width = 80
            _pnlAcento.Visible = True
            CentrarCabecera(Me, EventArgs.Empty)
            btnNacionales.Entrar(Tema.FondoPrincipal, 0)
            btnInternacionales.Entrar(Tema.FondoPrincipal, 0)
            btnSalir.Entrar(Tema.FondoPrincipal, 0)
            Return
        End If

        lblTitulo.Top = _topTituloFinal + 12
        lblSubtitulo.Top = _topSubtituloFinal + 12
        lblTitulo.ForeColor = Tema.FondoPrincipal
        lblSubtitulo.ForeColor = Tema.FondoPrincipal

        _pnlAcento.Width = 0
        _pnlAcento.Visible = True
        CentrarCabecera(Me, EventArgs.Empty)
        _animCabecera.Iniciar(280, 0, AddressOf Easing.SalidaCubica)

        btnNacionales.Entrar(Tema.FondoPrincipal, 80)
        btnInternacionales.Entrar(Tema.FondoPrincipal, 150)
        btnSalir.Entrar(Tema.FondoPrincipal, 220)

        If _fondo IsNot Nothing Then _fondo.Destello(1000)
    End Sub

    Private Sub AlFrameCabecera(progreso As Double)
        Dim desplazamiento As Integer = CInt(Math.Round((1.0 - progreso) * 12.0))
        lblTitulo.Top = _topTituloFinal + desplazamiento
        lblSubtitulo.Top = _topSubtituloFinal + desplazamiento

        lblTitulo.ForeColor = Colores.Mezclar(Tema.FondoPrincipal, Tema.TextoPrincipal, progreso)
        lblSubtitulo.ForeColor = Colores.Mezclar(Tema.FondoPrincipal, Tema.TextoSecundario, progreso)

        Dim ancho As Integer = CInt(Math.Round(80.0 * progreso))
        _pnlAcento.Width = ancho
        _pnlAcento.Top = lblSubtitulo.Bottom + 10
        _pnlAcento.Left = CInt((Me.ClientSize.Width - ancho) / 2)
    End Sub

    Private Sub AtenuarMenu(destino As Double)
        _animOpacidad.Detener()

        If Not SystemInformation.UIEffectsEnabled Then
            Me.Opacity = destino
            Return
        End If

        _opacidadDesde = Me.Opacity
        _opacidadHacia = destino
        _animOpacidad.Iniciar(180, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameOpacidad(progreso As Double)
        Me.Opacity = _opacidadDesde + (_opacidadHacia - _opacidadDesde) * progreso
    End Sub

    Private Sub AlFinOpacidad()
        Me.Opacity = _opacidadHacia
        Me.Invalidate(True)
        If _fondo IsNot Nothing AndAlso Not _fondo.IsDisposed Then _fondo.Invalidate(True)
    End Sub

    Private Sub btnNacionales_Click(sender As Object, e As EventArgs) Handles btnNacionales.Click
        If Me.Opacity < 0.99R Then Return
        AtenuarMenu(0.68)
        Try
            Using frm As New frmNacionales()
                frm.ShowDialog(Me)
            End Using
        Finally
            AtenuarMenu(1.0)
        End Try
    End Sub

    Private Sub btnInternacionales_Click(sender As Object, e As EventArgs) Handles btnInternacionales.Click
        If Me.Opacity < 0.99R Then Return
        AtenuarMenu(0.68)
        Try
            Using frm As New frmInternacionales()
                frm.ShowDialog(Me)
            End Using
        Finally
            AtenuarMenu(1.0)
        End Try
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        SalirAlLogin()
    End Sub

    'Si el usuario cierra la ventana con la X, se comporta como Salir
    Private Sub frmMenu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Select Case e.CloseReason
            Case CloseReason.ApplicationExitCall, CloseReason.WindowsShutDown
                ' El cierre forma parte de la salida de la aplicación.
            Case CloseReason.TaskManagerClosing
                ' Cierre forzado desde el sistema: se permite y se termina la app.
                _cierreForzado = True
            Case Else
                ' La X, Alt+F4 o cualquier cierre del usuario devuelve al login.
                e.Cancel = True
                SalirAlLogin()
        End Select
    End Sub

    Private Sub SalirAlLogin()
        If _saliendo OrElse Me.Opacity < 0.99R Then Return
        _saliendo = True

        _animCabecera.Detener()
        _animOpacidad.Detener()

        TransicionFormulario.Ocultar(Me, Sub()
                                             Me.Hide()
                                             _saliendo = False
                                             _entradaIniciada = False
                                             _pnlAcento.Width = 0
                                             _pnlAcento.Visible = False
                                             frmLogin.RegresarDelMenu()
                                         End Sub, 180)
    End Sub

    Private Sub frmMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _instancia Is Me Then _instancia = Nothing
        _animCabecera.Dispose()
        _animOpacidad.Dispose()
        If _cierreForzado Then Application.Exit()
    End Sub

End Class
