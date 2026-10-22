Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms

Friend Module Easing

    Friend Function SalidaCubica(t As Double) As Double
        Dim invertido As Double = 1.0 - t
        Return 1.0 - invertido * invertido * invertido
    End Function

    Friend Function EntradaSalidaCubica(t As Double) As Double
        If t < 0.5 Then Return 4.0 * t * t * t
        Return 1.0 - Math.Pow(-2.0 * t + 2.0, 3.0) / 2.0
    End Function

End Module

Friend Module Colores

    ''' <summary>
    ''' Mezcla dos colores; t=0 devuelve "desde" y t=1 devuelve "hacia".
    ''' </summary>
    Friend Function Mezclar(desde As Color, hacia As Color, progreso As Double) As Color
        Dim t As Double = progreso
        If Double.IsNaN(t) OrElse Double.IsInfinity(t) Then t = 0.0
        t = Math.Max(0.0, Math.Min(1.0, t))

        Return Color.FromArgb(
            Componente(desde.A, hacia.A, t),
            Componente(desde.R, hacia.R, t),
            Componente(desde.G, hacia.G, t),
            Componente(desde.B, hacia.B, t))
    End Function

    Private Function Componente(desde As Integer, hacia As Integer, t As Double) As Integer
        Dim valor As Double = desde + (hacia - desde) * t
        If Double.IsNaN(valor) OrElse Double.IsInfinity(valor) Then Return desde
        Return Math.Max(0, Math.Min(255, CInt(Math.Round(valor))))
    End Function

End Module

Friend Class Animador
    Implements IDisposable

    Private ReadOnly _temporizador As New Timer()
    Private ReadOnly _reloj As New Stopwatch()
    Private _duracion As Integer = 1
    Private _retardo As Integer
    Private _disposed As Boolean

    Public Event Frame(progreso As Double)
    Public Event Finalizado()

    Public Sub New()
        _temporizador.Interval = 15
        AddHandler _temporizador.Tick, AddressOf AlTic
    End Sub

    Public ReadOnly Property Activo As Boolean
        Get
            Return _temporizador.Enabled
        End Get
    End Property

    Public Sub Iniciar(duracion As Integer, Optional retardo As Integer = 0)
        If _disposed Then Return
        _duracion = Math.Max(duracion, 1)
        _retardo = Math.Max(retardo, 0)
        _temporizador.Stop()
        _reloj.Restart()
        _temporizador.Start()
    End Sub

    Public Sub Detener()
        _temporizador.Stop()
        _reloj.Stop()
    End Sub

    Private Sub AlTic(sender As Object, e As EventArgs)
        Dim transcurrido As Long = _reloj.ElapsedMilliseconds
        If transcurrido < _retardo Then Return

        Dim t As Double = CDbl(transcurrido - _retardo) / Math.Max(_duracion, 1)
        If Double.IsNaN(t) OrElse Double.IsInfinity(t) Then t = 1.0
        If t >= 1.0 Then
            _temporizador.Stop()
            _reloj.Stop()
            RaiseEvent Frame(1.0)
            RaiseEvent Finalizado()
        Else
            RaiseEvent Frame(Easing.SalidaCubica(t))
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True
        _temporizador.Stop()
        RemoveHandler _temporizador.Tick, AddressOf AlTic
        _temporizador.Dispose()
    End Sub

End Class
