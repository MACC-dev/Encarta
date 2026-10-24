Imports System.Drawing
Imports System.Windows.Forms

' Transición común de formularios: fundido + un desplazamiento vertical
' muy corto. También pinta la barra de título oscura de Windows.
Friend Class TransicionFormulario
    Implements IDisposable

    Private ReadOnly _form As Form
    Private ReadOnly _animador As New Animador()
    Private ReadOnly _animCierre As New Animador()
    Private ReadOnly _duracion As Integer
    Private ReadOnly _animarCierre As Boolean

    Private _topOriginal As Integer
    Private _leftOriginal As Integer
    Private _cierreTop As Integer
    Private _cierreLeft As Integer
    Private _cerrando As Boolean
    Private _disposed As Boolean

    Private Const DesplazamientoEntrada As Integer = 10
    Private Const DesplazamientoCierre As Integer = 8

    Private Sub New(form As Form, duracion As Integer, animarCierre As Boolean)
        _form = form
        _duracion = Math.Max(duracion, 1)
        _animarCierre = animarCierre

        AddHandler _animador.Frame, AddressOf AlFrameEntrada
        AddHandler _animador.Finalizado, AddressOf AlFinEntrada
        AddHandler _animCierre.Frame, AddressOf AlFrameCierre
        AddHandler _animCierre.Finalizado, AddressOf AlFinCierre

        AddHandler _form.VisibleChanged, AddressOf AlCambiarVisibilidad
        AddHandler _form.FormClosing, AddressOf AlCerrar
        AddHandler _form.FormClosed, AddressOf AlLiberar
        AddHandler _form.Disposed, AddressOf AlLiberar
        AddHandler _form.HandleCreated, AddressOf AlCrearHandle

        If _form.IsHandleCreated Then BarraTituloOscura.Aplicar(_form)
        If SystemInformation.UIEffectsEnabled Then _form.Opacity = 0.0R
    End Sub

    Friend Shared Sub Aplicar(form As Form, Optional duracion As Integer = 240,
                              Optional animarCierre As Boolean = True)
        If form Is Nothing Then Return
        Dim transicion As New TransicionFormulario(form, duracion, animarCierre)
        ' La instancia queda viva a través de los manejadores del formulario.
        GC.KeepAlive(transicion)
    End Sub

    ' Oculta un formulario con fundido. La acción se ejecuta al terminar.
    Friend Shared Sub Ocultar(form As Form, accion As System.Action,
                              Optional duracion As Integer = 180)
        If form Is Nothing Then Return

        If Not SystemInformation.UIEffectsEnabled OrElse Not form.Visible Then
            accion()
            Return
        End If

        Dim top As Integer = form.Top
        form.Opacity = 1.0R

        Dim animador As New Animador()
        AddHandler animador.Frame, Sub(progreso As Double)
                                     If form.IsDisposed Then Return
                                     form.Opacity = 1.0R - progreso
                                     If form.WindowState = FormWindowState.Normal Then
                                         form.Top = top + CInt(Math.Round(progreso * DesplazamientoCierre))
                                     End If
                                 End Sub
        AddHandler animador.Finalizado, Sub()
                                           If Not form.IsDisposed Then
                                               form.Opacity = 1.0R
                                               form.Top = top
                                           End If
                                           accion()
                                           animador.Dispose()
                                       End Sub
        animador.Iniciar(duracion)
    End Sub

    Private Sub AlCrearHandle(sender As Object, e As EventArgs)
        If _disposed Then Return
        BarraTituloOscura.Aplicar(_form)
    End Sub

    Private Sub AlCambiarVisibilidad(sender As Object, e As EventArgs)
        If _disposed Then Return
        If Not _form.Visible Then Return
        AlMostrar()
    End Sub

    Private Sub AlMostrar()
        If _disposed OrElse Not _form.Visible Then Return
        _animCierre.Detener()
        _cerrando = False

        If Not SystemInformation.UIEffectsEnabled Then
            _form.Opacity = 1.0R
            _form.Invalidate(True)
            Return
        End If

        _form.Opacity = 0.0R
        _topOriginal = _form.Top
        _leftOriginal = _form.Left
        If _form.WindowState = FormWindowState.Normal Then
            _form.Top = _topOriginal + DesplazamientoEntrada
        End If
        _animador.Iniciar(_duracion, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameEntrada(progreso As Double)
        If _disposed OrElse _form.IsDisposed Then Return
        _form.Opacity = progreso
        If _form.WindowState = FormWindowState.Normal Then
            _form.Top = _topOriginal + CInt(Math.Round((1.0 - progreso) * DesplazamientoEntrada))
        End If
    End Sub

    Private Sub AlFinEntrada()
        If _disposed OrElse _form.IsDisposed Then Return
        _form.Opacity = 1.0R
        _form.Top = _topOriginal
        _form.Left = _leftOriginal
        _form.Invalidate(True)
    End Sub

    Private Sub AlCerrar(sender As Object, e As FormClosingEventArgs)
        If _disposed OrElse _cerrando Then Return
        If Not _animarCierre OrElse Not SystemInformation.UIEffectsEnabled Then Return
        If Not _form.Visible Then Return
        If e.CloseReason <> CloseReason.UserClosing Then Return

        e.Cancel = True
        _cerrando = True
        _animador.Detener()
        _cierreTop = _form.Top
        _cierreLeft = _form.Left
        _form.Opacity = 1.0R
        _animCierre.Iniciar(160, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameCierre(progreso As Double)
        If _disposed OrElse _form.IsDisposed Then Return
        _form.Opacity = 1.0R - progreso
        If _form.WindowState = FormWindowState.Normal Then
            _form.Top = _cierreTop + CInt(Math.Round(progreso * DesplazamientoCierre))
        End If
    End Sub

    Private Sub AlFinCierre()
        If _disposed OrElse _form.IsDisposed Then Return
        _form.Opacity = 1.0R
        _form.Top = _cierreTop
        _form.Left = _cierreLeft
        _form.Close()
    End Sub

    Private Sub AlLiberar(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True

        _animador.Dispose()
        _animCierre.Dispose()

        If _form IsNot Nothing AndAlso Not _form.IsDisposed Then
            RemoveHandler _form.VisibleChanged, AddressOf AlCambiarVisibilidad
            RemoveHandler _form.FormClosing, AddressOf AlCerrar
            RemoveHandler _form.FormClosed, AddressOf AlLiberar
            RemoveHandler _form.Disposed, AddressOf AlLiberar
            RemoveHandler _form.HandleCreated, AddressOf AlCrearHandle
        End If
    End Sub

End Class
