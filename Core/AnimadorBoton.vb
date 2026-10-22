Imports System.Drawing
Imports System.Windows.Forms

' Anima el color de un botón plano en hover y pressed sin cambiar su tipo
' ni la disposición del formulario.
Friend Class AnimadorBoton
    Implements IDisposable

    Private ReadOnly _boton As Button
    Private ReadOnly _base As Color
    Private ReadOnly _hover As Color
    Private ReadOnly _presionado As Color
    Private ReadOnly _animador As New Animador()

    Private _actual As Color
    Private _desde As Color
    Private _hacia As Color
    Private _sobre As Boolean
    Private _disposed As Boolean

    Public Sub New(boton As Button, colorBase As Color, colorHover As Color, colorPresionado As Color)
        _boton = boton
        _base = colorBase
        _hover = colorHover
        _presionado = colorPresionado
        _actual = colorBase

        AddHandler _animador.Frame, AddressOf AlFrame
        AddHandler _boton.MouseEnter, AddressOf AlEntrar
        AddHandler _boton.MouseLeave, AddressOf AlSalir
        AddHandler _boton.MouseDown, AddressOf AlPresionar
        AddHandler _boton.MouseUp, AddressOf AlSoltar
        AddHandler _boton.Disposed, AddressOf AlDispose

        Aplicar(_base)
    End Sub

    ' Aparición desde un color inicial (por ejemplo, el fondo del formulario).
    Public Sub Entrar(desde As Color, Optional retardo As Integer = 0)
        If _disposed Then Return

        _actual = desde
        Aplicar(desde)

        If Not SystemInformation.UIEffectsEnabled Then
            _actual = _base
            Aplicar(_base)
            Return
        End If

        AnimarHacia(_base, 300, retardo)
    End Sub

    Private Sub AlEntrar(sender As Object, e As EventArgs)
        _sobre = True
        AnimarHacia(_hover, 120)
    End Sub

    Private Sub AlSalir(sender As Object, e As EventArgs)
        _sobre = False
        AnimarHacia(_base, 150)
    End Sub

    Private Sub AlPresionar(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        AnimarHacia(_presionado, 80)
    End Sub

    Private Sub AlSoltar(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        AnimarHacia(If(_sobre, _hover, _base), 130)
    End Sub

    Private Sub AnimarHacia(color As Color, duracion As Integer, Optional retardo As Integer = 0)
        If _disposed Then Return

        If Not SystemInformation.UIEffectsEnabled Then
            _actual = color
            Aplicar(color)
            Return
        End If

        _desde = _actual
        _hacia = color
        _animador.Iniciar(duracion, retardo)
    End Sub

    Private Sub AlFrame(progreso As Double)
        If _disposed Then Return
        _actual = Colores.Mezclar(_desde, _hacia, progreso)
        Aplicar(_actual)
    End Sub

    Private Sub Aplicar(color As Color)
        If _disposed OrElse _boton.IsDisposed Then Return
        _boton.BackColor = color
        _boton.FlatAppearance.MouseOverBackColor = color
        _boton.FlatAppearance.MouseDownBackColor = color
        _boton.Invalidate()
    End Sub

    Private Sub AlDispose(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True

        _animador.Dispose()

        RemoveHandler _boton.MouseEnter, AddressOf AlEntrar
        RemoveHandler _boton.MouseLeave, AddressOf AlSalir
        RemoveHandler _boton.MouseDown, AddressOf AlPresionar
        RemoveHandler _boton.MouseUp, AddressOf AlSoltar
        RemoveHandler _boton.Disposed, AddressOf AlDispose
    End Sub

End Class
