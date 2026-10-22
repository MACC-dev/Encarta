Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Panel de fondo con un zoom/desplazamiento muy lento tipo Ken Burns.
' Mantiene la imagen y la paleta actuales; solo cambia la forma de dibujarla.
Public Class PanelFondoAnimado
    Inherits Panel

    Private ReadOnly _temporizador As New Timer()
    Private ReadOnly _reloj As New Stopwatch()
    Private _animar As Boolean
    Private _disposed As Boolean

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
        _temporizador.Interval = 50
        _animar = SystemInformation.UIEffectsEnabled

        AddHandler _temporizador.Tick, AddressOf AlTic
        AddHandler Me.VisibleChanged, AddressOf AlCambiarVisibilidad
        AddHandler Me.Disposed, AddressOf AlDispose
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        _reloj.Restart()
        If _animar AndAlso Me.Visible Then _temporizador.Start()
    End Sub

    Private Sub AlCambiarVisibilidad(sender As Object, e As EventArgs)
        If _animar AndAlso Me.Visible Then
            _temporizador.Start()
        Else
            _temporizador.Stop()
        End If
    End Sub

    Private Sub AlTic(sender As Object, e As EventArgs)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        e.Graphics.Clear(Me.BackColor)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim imagen As Image = Me.BackgroundImage
        If imagen Is Nothing Then Return

        Dim ancho As Integer = Me.ClientSize.Width
        Dim alto As Integer = Me.ClientSize.Height
        If ancho <= 0 OrElse alto <= 0 Then Return

        Dim tiempo As Double = If(_animar, _reloj.Elapsed.TotalSeconds, 0.0)
        Dim fase As Double = (Math.Sin(tiempo * 2.0 * Math.PI / 18.0) + 1.0) / 2.0
        Dim zoom As Double = 1.02R + 0.04R * fase

        Dim escala As Double = Math.Max(ancho / CDbl(imagen.Width), alto / CDbl(imagen.Height)) * zoom
        Dim anchoDibujo As Double = imagen.Width * escala
        Dim altoDibujo As Double = imagen.Height * escala

        Dim desplazamientoX As Double = (ancho - anchoDibujo) / 2.0R +
            Math.Sin(tiempo * 2.0 * Math.PI / 26.0) * 8.0R
        Dim desplazamientoY As Double = (alto - altoDibujo) / 2.0R +
            Math.Cos(tiempo * 2.0 * Math.PI / 31.0) * 6.0R

        Dim g As Graphics = e.Graphics
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.SmoothingMode = SmoothingMode.HighQuality
        g.DrawImage(imagen, CSng(desplazamientoX), CSng(desplazamientoY),
                    CSng(anchoDibujo), CSng(altoDibujo))
    End Sub

    Private Sub AlDispose(sender As Object, e As EventArgs)
        If _disposed Then Return
        _disposed = True
        _temporizador.Stop()
        RemoveHandler _temporizador.Tick, AddressOf AlTic
        _temporizador.Dispose()
    End Sub

End Class
