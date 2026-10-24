Imports System.Windows.Forms

' Reloj único para todas las animaciones. Evita decenas de timers
' independientes y mantiene los frames sincronizados.
Friend NotInheritable Class RelojAnimacion

    Private Sub New()
    End Sub

    Private Shared ReadOnly _temporizador As New Timer()
    Private Shared ReadOnly _activos As New List(Of Animador)()
    Private Shared ReadOnly _copia As New List(Of Animador)()

    Shared Sub New()
        _temporizador.Interval = 15
        AddHandler _temporizador.Tick, AddressOf AlTic
    End Sub

    Friend Shared Sub Registrar(animador As Animador)
        If animador Is Nothing Then Return
        If Not _activos.Contains(animador) Then _activos.Add(animador)
        If Not _temporizador.Enabled Then _temporizador.Start()
    End Sub

    Friend Shared Sub Desregistrar(animador As Animador)
        If animador Is Nothing Then Return
        _activos.Remove(animador)
        If _activos.Count = 0 Then _temporizador.Stop()
    End Sub

    Private Shared Sub AlTic(sender As Object, e As EventArgs)
        If _activos.Count = 0 Then
            _temporizador.Stop()
            Return
        End If

        _copia.Clear()
        _copia.AddRange(_activos)

        For Each animador As Animador In _copia
            Try
                animador.Tick()
            Catch
                ' Una animación rota no debe detener todo el reloj.
                animador.Detener()
            End Try
        Next
    End Sub

End Class
