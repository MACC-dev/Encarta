Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms

Friend Module Easing

    Friend Function Lineal(t As Double) As Double
        Return t
    End Function

    Friend Function SalidaCubica(t As Double) As Double
        Dim invertido As Double = 1.0 - t
        Return 1.0 - invertido * invertido * invertido
    End Function

    Friend Function EntradaSalidaCubica(t As Double) As Double
        If t < 0.5 Then Return 4.0 * t * t * t
        Return 1.0 - Math.Pow(-2.0 * t + 2.0, 3.0) / 2.0
    End Function

    Friend Function SalidaQuinta(t As Double) As Double
        Dim invertido As Double = 1.0 - t
        Return 1.0 - invertido * invertido * invertido * invertido * invertido
    End Function

    ' Rebote muy sutil: supera levemente el 1.0 y vuelve. Se usa con moderación.
    Friend Function SalidaBack(t As Double) As Double
        Const c1 As Double = 1.20158
        Const c3 As Double = c1 + 1.0
        Dim x As Double = t - 1.0
        Return 1.0 + c3 * x * x * x + c1 * x * x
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

    Private ReadOnly _reloj As New Stopwatch()
    Private _duracion As Integer = 1
    Private _retardo As Integer
    Private _easing As Func(Of Double, Double)
    Private _activo As Boolean
    Private _disposed As Boolean

    Public Event Frame(progreso As Double)
    Public Event Finalizado()

    Public Sub New()
        _easing = AddressOf Easing.SalidaCubica
    End Sub

    Public ReadOnly Property Activo As Boolean
        Get
            Return _activo
        End Get
    End Property

    Public Sub Iniciar(duracion As Integer, Optional retardo As Integer = 0,
                       Optional curva As Func(Of Double, Double) = Nothing)
        If _disposed Then Return

        _duracion = Math.Max(duracion, 1)
        _retardo = Math.Max(retardo, 0)
        If curva Is Nothing Then
            _easing = AddressOf Easing.SalidaCubica
        Else
            _easing = curva
        End If

        _reloj.Restart()
        _activo = True
        RelojAnimacion.Registrar(Me)
    End Sub

    Friend Sub Tick()
        If _disposed OrElse Not _activo Then Return

        Dim transcurrido As Long = _reloj.ElapsedMilliseconds
        If transcurrido < _retardo Then Return

        Dim t As Double = CDbl(transcurrido - _retardo) / Math.Max(_duracion, 1)
        If Double.IsNaN(t) OrElse Double.IsInfinity(t) Then t = 1.0

        If t >= 1.0 Then
            _activo = False
            _reloj.Stop()
            RelojAnimacion.Desregistrar(Me)
            RaiseEvent Frame(1.0)
            RaiseEvent Finalizado()
        Else
            Dim valor As Double = _easing(t)
            If Double.IsNaN(valor) OrElse Double.IsInfinity(valor) Then valor = t
            RaiseEvent Frame(valor)
        End If
    End Sub

    Public Sub Detener()
        _reloj.Stop()
        If Not _activo Then Return
        _activo = False
        RelojAnimacion.Desregistrar(Me)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True
        _activo = False
        _reloj.Stop()
        RelojAnimacion.Desregistrar(Me)
    End Sub

End Class
