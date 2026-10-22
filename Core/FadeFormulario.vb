Imports System.Windows.Forms

' Aplica un fundido de entrada a un formulario. En formularios que se
' vuelven a mostrar (como el login) solo se anima la primera vez.
Friend Class FadeFormulario
    Implements IDisposable

    Private ReadOnly _form As Form
    Private ReadOnly _animador As New Animador()
    Private ReadOnly _duracion As Integer
    Private ReadOnly _soloPrimeraVez As Boolean
    Private _yaMostrado As Boolean
    Private _disposed As Boolean

    Private Sub New(form As Form, duracion As Integer, soloPrimeraVez As Boolean)
        _form = form
        _duracion = Math.Max(duracion, 1)
        _soloPrimeraVez = soloPrimeraVez

        AddHandler _animador.Frame, AddressOf AlFrame
        AddHandler _form.Shown, AddressOf AlMostrar
        AddHandler _form.FormClosed, AddressOf AlCerrar
        AddHandler _form.Disposed, AddressOf AlCerrar

        If SystemInformation.UIEffectsEnabled Then
            _form.Opacity = 0.0R
        End If
    End Sub

    Friend Shared Sub Aplicar(form As Form, Optional duracion As Integer = 240,
                              Optional soloPrimeraVez As Boolean = True)
        Dim fade As New FadeFormulario(form, duracion, soloPrimeraVez)
        ' La instancia queda referenciada por los manejadores de eventos del formulario.
        GC.KeepAlive(fade)
    End Sub

    Private Sub AlMostrar(sender As Object, e As EventArgs)
        If _disposed Then Return

        If Not SystemInformation.UIEffectsEnabled Then
            _form.Opacity = 1.0R
            Return
        End If

        If _soloPrimeraVez AndAlso _yaMostrado Then
            _form.Opacity = 1.0R
            Return
        End If

        _yaMostrado = True
        _form.Opacity = 0.0R
        _animador.Iniciar(_duracion)
    End Sub

    Private Sub AlFrame(progreso As Double)
        If _disposed OrElse _form.IsDisposed Then Return
        _form.Opacity = progreso
    End Sub

    Private Sub AlCerrar(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True

        _animador.Dispose()

        RemoveHandler _form.Shown, AddressOf AlMostrar
        RemoveHandler _form.FormClosed, AddressOf AlCerrar
        RemoveHandler _form.Disposed, AddressOf AlCerrar
    End Sub

End Class
