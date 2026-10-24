Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports NAudio.Wave

' Motor de audio compartido por todas las vistas.
' Usa NAudio para reproducir MP3/WAV con volumen y fundidos.
Friend Module AudioEncarta

    Private _grito As WaveOutEvent
    Private _gritoReproducido As Boolean

    Private _musica As WaveOutEvent
    Private _musicaStream As LoopStream
    Private _musicaIniciada As Boolean
    Private _musicaActiva As Boolean = True
    Private _volumenMusica As Single = 0.28F
    Private _musicaSuspendidaPorVideo As Boolean

    Private ReadOnly _temporizadorGrito As New Timer() With {.Interval = 5000}
    Private ReadOnly _temporizadorFade As New Timer() With {.Interval = 30}
    Private _fadeDesde As Single
    Private _fadeHacia As Single
    Private _fadePaso As Integer
    Private _pausarAlTerminar As Boolean
    Private _inicializado As Boolean
    Private _filtroAtajos As FiltroAtajosAudio
    Private Const PasosFade As Integer = 12

    Friend Event EstadoAudioCambiado()

    Friend ReadOnly Property MusicaActiva As Boolean
        Get
            Return _musicaActiva
        End Get
    End Property

    Friend ReadOnly Property VolumenMusica As Single
        Get
            Return _volumenMusica
        End Get
    End Property

    Private Sub AsegurarInicializado()
        If _inicializado Then Return
        _inicializado = True
        AddHandler _temporizadorGrito.Tick, AddressOf AlTicGrito
        AddHandler _temporizadorFade.Tick, AddressOf AlTicFade

        If Not Diseno.EnDiseno Then
            _filtroAtajos = New FiltroAtajosAudio()
            Application.AddMessageFilter(_filtroAtajos)
        End If
    End Sub

    ''' <summary>
    ''' Grito de apertura: suena una sola vez por proceso.
    ''' </summary>
    Friend Sub IniciarGrito()
        AsegurarInicializado()
        If Diseno.EnDiseno OrElse _gritoReproducido Then Return
        _gritoReproducido = True

        Try
            Dim lector As WaveStream = CrearLector("grito.mp3")
            If lector Is Nothing Then
                IniciarMusica()
                Return
            End If

            _grito = New WaveOutEvent()
            _grito.Volume = 0.78F
            AddHandler _grito.PlaybackStopped, AddressOf AlTerminarGrito
            _grito.Init(lector)
            _grito.Play()
            _temporizadorGrito.Start()
        Catch
            IniciarMusica()
        End Try
    End Sub

    ''' <summary>
    ''' Inicia la música de fondo en loop si está activa.
    ''' </summary>
    Friend Sub IniciarMusica()
        AsegurarInicializado()
        If Diseno.EnDiseno OrElse _musicaIniciada Then Return
        _musicaIniciada = True

        If Not _musicaActiva Then Return

        Try
            Dim lector As WaveStream = CrearLector("musica-suspenso.mp3")
            If lector Is Nothing Then Return

            _musicaStream = New LoopStream(lector)
            _musica = New WaveOutEvent()
            _musica.Volume = _volumenMusica
            _musica.Init(_musicaStream)
            _musica.Play()
        Catch
            ' Sin asset o sin salida de audio: la app sigue funcionando.
        End Try
    End Sub

    ''' <summary>
    ''' Corta el grito y deja la música lista para el menú.
    ''' </summary>
    Friend Sub CortarGrito()
        _temporizadorGrito.Stop()
        If _grito IsNot Nothing Then _grito.Stop()
        IniciarMusica()
    End Sub

    Friend Sub AlternarMusica()
        EstablecerMusica(Not _musicaActiva)
    End Sub

    Friend Sub EstablecerMusica(activa As Boolean)
        AsegurarInicializado()
        _musicaActiva = activa

        If activa AndAlso _volumenMusica <= 0.001F Then
            _volumenMusica = 0.28F
        End If

        RaiseEvent EstadoAudioCambiado()

        If Diseno.EnDiseno OrElse _musicaSuspendidaPorVideo Then Return

        If activa Then
            If Not _musicaIniciada Then
                IniciarMusica()
            ElseIf _musica IsNot Nothing Then
                _musica.Play()
                IniciarFade(_musica.Volume, _volumenMusica)
            End If
        Else
            If _musica IsNot Nothing Then
                IniciarFade(_musica.Volume, 0.0F, pausarAlTerminar:=True)
            End If
        End If
    End Sub

    ''' <summary>
    ''' Ajusta el volumen de la música entre 0 y 1.
    ''' </summary>
    Friend Sub EstablecerVolumen(valor As Single)
        AsegurarInicializado()
        _volumenMusica = Math.Max(0.0F, Math.Min(1.0F, valor))
        _musicaActiva = _volumenMusica > 0.001F

        RaiseEvent EstadoAudioCambiado()

        If Diseno.EnDiseno OrElse _musicaSuspendidaPorVideo OrElse _musica Is Nothing Then Return

        If _musicaActiva Then
            _musica.Play()
            IniciarFade(_musica.Volume, _volumenMusica)
        Else
            IniciarFade(_musica.Volume, 0.0F, pausarAlTerminar:=True)
        End If
    End Sub

    Friend Sub AjustarVolumen(delta As Single)
        EstablecerVolumen(_volumenMusica + delta)
    End Sub

    ''' <summary>
    ''' Silencia temporalmente la música mientras se reproduce un video.
    ''' No cambia el estado de mute ni el volumen elegido por el usuario.
    ''' </summary>
    Friend Sub PausarMusicaParaVideo()
        AsegurarInicializado()
        If Diseno.EnDiseno Then Return
        _musicaSuspendidaPorVideo = True
        If _musica Is Nothing Then Return
        Try
            _temporizadorFade.Stop()
            _musica.Pause()
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Reanuda la música al cerrar el reproductor, respetando mute y volumen.
    ''' </summary>
    Friend Sub ReanudarMusicaDespuesDeVideo()
        AsegurarInicializado()
        If Diseno.EnDiseno Then Return
        _musicaSuspendidaPorVideo = False
        If _musica Is Nothing Then Return
        If Not _musicaActiva OrElse _volumenMusica <= 0.001F Then Return

        Try
            _musica.Volume = 0.0F
            _musica.Play()
            IniciarFade(0.0F, _volumenMusica)
        Catch
        End Try
    End Sub

    Private Sub IniciarFade(desde As Single, hacia As Single, Optional pausarAlTerminar As Boolean = False)
        _fadeDesde = desde
        _fadeHacia = hacia
        _fadePaso = 0
        _pausarAlTerminar = pausarAlTerminar
        _temporizadorFade.Stop()
        _temporizadorFade.Start()
    End Sub

    Private Sub AlTicFade(sender As Object, e As EventArgs)
        _fadePaso += 1
        Dim t As Single = CSng(_fadePaso) / PasosFade
        If t >= 1.0F Then
            t = 1.0F
            _temporizadorFade.Stop()
        End If

        If _musica IsNot Nothing Then
            Try
                _musica.Volume = _fadeDesde + (_fadeHacia - _fadeDesde) * t
                If t >= 1.0F AndAlso _pausarAlTerminar Then _musica.Pause()
            Catch
            End Try
        End If
    End Sub

    Private Sub AlTicGrito(sender As Object, e As EventArgs)
        _temporizadorGrito.Stop()
        If _grito IsNot Nothing Then _grito.Stop()
        IniciarMusica()
    End Sub

    Private Sub AlTerminarGrito(sender As Object, e As StoppedEventArgs)
        _temporizadorGrito.Stop()
        Try
            If _grito IsNot Nothing Then
                _grito.Dispose()
                _grito = Nothing
            End If
        Catch
        End Try
        IniciarMusica()
    End Sub

    Friend Sub DetenerTodo()
        Try
            _temporizadorGrito.Stop()
            _temporizadorFade.Stop()

            If _filtroAtajos IsNot Nothing Then
                Application.RemoveMessageFilter(_filtroAtajos)
                _filtroAtajos = Nothing
            End If

            If _grito IsNot Nothing Then
                _grito.Stop()
                _grito.Dispose()
                _grito = Nothing
            End If

            If _musica IsNot Nothing Then
                _musica.Stop()
                _musica.Dispose()
                _musica = Nothing
            End If

            If _musicaStream IsNot Nothing Then
                _musicaStream.Dispose()
                _musicaStream = Nothing
            End If
        Catch
        End Try
    End Sub

    Private Function CrearLector(nombreRecurso As String) As WaveStream
        Dim stream As MemoryStream = CargarRecurso(nombreRecurso)
        If stream Is Nothing Then Return Nothing

        If nombreRecurso.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) Then
            Return New Mp3FileReader(stream)
        End If
        Return New WaveFileReader(stream)
    End Function

    Private Function CargarRecurso(nombre As String) As MemoryStream
        Try
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            For Each recurso As String In asm.GetManifestResourceNames()
                If recurso.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    Using original As Stream = asm.GetManifestResourceStream(recurso)
                        If original Is Nothing Then Continue For
                        Dim memoria As New MemoryStream()
                        original.CopyTo(memoria)
                        memoria.Position = 0
                        Return memoria
                    End Using
                End If
            Next
        Catch
        End Try
        Return Nothing
    End Function

End Module

' Atajos globales de audio: M, + y -.
Friend Class FiltroAtajosAudio
    Implements IMessageFilter

    Private Const WM_KEYDOWN As Integer = &H100

    <DllImport("user32.dll")>
    Private Shared Function GetFocus() As IntPtr
    End Function

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg <> WM_KEYDOWN Then Return False
        If Diseno.EnDiseno Then Return False
        If (Control.ModifierKeys And (Keys.Control Or Keys.Alt)) <> Keys.None Then Return False

        Dim foco As Control = Control.FromHandle(GetFocus())
        If TypeOf foco Is TextBoxBase Then Return False

        Select Case m.WParam.ToInt32()
            Case 77 ' M
                AudioEncarta.AlternarMusica()
                Return True
            Case 187, 107 ' = / + y teclado numérico +
                AudioEncarta.AjustarVolumen(0.05F)
                Return True
            Case 189, 109 ' - y teclado numérico -
                AudioEncarta.AjustarVolumen(-0.05F)
                Return True
        End Select

        Return False
    End Function

End Class

' Envoltorio para reproducir un WaveStream en bucle sin cortes.
Friend Class LoopStream
    Inherits WaveStream

    Private ReadOnly _origen As WaveStream

    Public Sub New(origen As WaveStream)
        _origen = origen
    End Sub

    Public Overrides ReadOnly Property WaveFormat As WaveFormat
        Get
            Return _origen.WaveFormat
        End Get
    End Property

    Public Overrides ReadOnly Property Length As Long
        Get
            Return _origen.Length
        End Get
    End Property

    Public Overrides Property Position As Long
        Get
            Return _origen.Position
        End Get
        Set(value As Long)
            _origen.Position = value
        End Set
    End Property

    Public Overrides Function Read(buffer() As Byte, offset As Integer, count As Integer) As Integer
        Dim leidos As Integer = _origen.Read(buffer, offset, count)
        If leidos = 0 Then
            _origen.Position = 0
            leidos = _origen.Read(buffer, offset, count)
        End If
        Return leidos
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _origen.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
