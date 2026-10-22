Public Class frmMenu

    Private ReadOnly _animCabecera As New Animador()
    Private ReadOnly _pnlAcento As New Panel()
    Private ReadOnly _animNacionales As AnimadorBoton
    Private ReadOnly _animInternacionales As AnimadorBoton
    Private ReadOnly _animSalir As AnimadorBoton

    Private _topTituloFinal As Integer
    Private _topSubtituloFinal As Integer
    Private _entradaIniciada As Boolean

    Public Sub New()
        InitializeComponent()

        ' Línea decorativa que crece bajo el subtítulo al abrir el menú.
        _pnlAcento.BackColor = Tema.VinotintoHover
        _pnlAcento.Size = New Size(0, 3)
        _pnlAcento.Visible = False
        Me.Controls.Add(_pnlAcento)

        ' La tabla central ocupa todo el formulario; los títulos deben quedar
        ' por encima para que la transparencia no los tape.
        _pnlAcento.BringToFront()
        lblSubtitulo.BringToFront()
        lblTitulo.BringToFront()

        _animNacionales = New AnimadorBoton(btnNacionales, Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        _animInternacionales = New AnimadorBoton(btnInternacionales, Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        _animSalir = New AnimadorBoton(btnSalir, Tema.Borde, Tema.VinotintoHover, Tema.Vinotinto)

        AddHandler _animCabecera.Frame, AddressOf AlFrameCabecera
        AddHandler Me.Resize, AddressOf CentrarCabecera
        AddHandler Me.Shown, AddressOf frmMenu_Shown

        ' Centra la cabecera de inmediato (el tamaño no cambia al mostrar -> no dispara Resize)
        CentrarCabecera(Me, EventArgs.Empty)

        ' Carga el fondo desde el recurso embebido si el resx del formulario lo perdio
        CargarFondo()

        FadeFormulario.Aplicar(Me, 260, soloPrimeraVez:=False)
    End Sub

    ' Carga el fondo del menu desde el recurso embebido Resources\background-Menu.jpg.
    Private Sub CargarFondo()
        If Me.BackgroundImage IsNot Nothing Then Return
        Dim fondo As Image = UtilidadesImagen.CargarRecurso("background-menu.jpg")
        If fondo IsNot Nothing Then
            Me.BackgroundImage = fondo
            Me.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    ' Metodo estatico para abrir el menu desde el login
    Friend Shared Sub MostrarMenu()
        Dim frm As New frmMenu()
        frm.Show()
    End Sub

    ' Centra horizontalmente el titulo y el subtitulo en la ventana
    ' para que ambos queden alineados sobre el mismo eje central.
    Private Sub CentrarCabecera(sender As Object, e As EventArgs)
        lblTitulo.Left = CInt((Me.ClientSize.Width - lblTitulo.Width) / 2)
        lblSubtitulo.Left = CInt((Me.ClientSize.Width - lblSubtitulo.Width) / 2)

        _pnlAcento.Top = lblSubtitulo.Bottom + 10
        _pnlAcento.Left = CInt((Me.ClientSize.Width - _pnlAcento.Width) / 2)
    End Sub

    Private Sub frmMenu_Shown(sender As Object, e As EventArgs)
        If _entradaIniciada Then Return
        _entradaIniciada = True

        If Not SystemInformation.UIEffectsEnabled Then
            _pnlAcento.Width = 80
            _pnlAcento.Visible = True
            CentrarCabecera(Me, EventArgs.Empty)
            Return
        End If

        _topTituloFinal = lblTitulo.Top
        _topSubtituloFinal = lblSubtitulo.Top
        lblTitulo.Top += 12
        lblSubtitulo.Top += 12

        _pnlAcento.Width = 0
        _pnlAcento.Visible = True
        _animCabecera.Iniciar(280)

        _animNacionales.Entrar(Tema.FondoPrincipal, 80)
        _animInternacionales.Entrar(Tema.FondoPrincipal, 150)
        _animSalir.Entrar(Tema.FondoPrincipal, 220)
    End Sub

    Private Sub AlFrameCabecera(progreso As Double)
        Dim desplazamiento As Integer = CInt(Math.Round((1.0 - progreso) * 12.0))
        lblTitulo.Top = _topTituloFinal - desplazamiento
        lblSubtitulo.Top = _topSubtituloFinal - desplazamiento

        Dim ancho As Integer = CInt(Math.Round(80.0 * progreso))
        _pnlAcento.Width = ancho
        _pnlAcento.Top = lblSubtitulo.Bottom + 10
        _pnlAcento.Left = CInt((Me.ClientSize.Width - ancho) / 2)
    End Sub

    Private Sub btnNacionales_Click(sender As Object, e As EventArgs) Handles btnNacionales.Click
        Using frm As New frmNacionales()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnInternacionales_Click(sender As Object, e As EventArgs) Handles btnInternacionales.Click
        Using frm As New frmInternacionales()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        SalirAlLogin()
    End Sub

    'Si el usuario cierra la ventana con la X, se comporta como Salir
    Private Sub frmMenu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            SalirAlLogin()
        End If
    End Sub

    Private Sub SalirAlLogin()
        'Ocultar (no cerrar) para evitar recursividad con FormClosing,
        'devolver el control al login limpio.
        Me.Hide()
        frmLogin.RegresarDelMenu()
    End Sub

    Private Sub frmMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _animCabecera.Dispose()
        If _animNacionales IsNot Nothing Then _animNacionales.Dispose()
        If _animInternacionales IsNot Nothing Then _animInternacionales.Dispose()
        If _animSalir IsNot Nothing Then _animSalir.Dispose()
    End Sub

End Class
