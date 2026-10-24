Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Panel de fondo con un zoom/desplazamiento muy lento tipo Ken Burns.
' Mantiene la imagen y la paleta actuales; solo cambia la forma de dibujarla.
Public Class PanelFondoAnimado
    Inherits Panel

    Private ReadOnly _temporizador As New Timer()
    Private ReadOnly _temporizadorAmbiente As New Timer() With {.Interval = 180}
    Private ReadOnly _reloj As New Stopwatch()
    Private ReadOnly _destello As New Animador()
    Private _animar As Boolean
    Private _animarAmbiente As Boolean
    Private _puntoCursor As Point?
    Private _disposed As Boolean
    Private Shared ReadOnly _fuenteMarca As New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)

    Private _opacidadVelo As Integer
    Private _progresoDestello As Double = 1.0
    Private _cacheFondo As Bitmap
    Private _cacheOverlay As Bitmap
    Private _logo As Image
    Private _marcaTexto As String = String.Empty
    Private _tamanoLogo As Integer = 64
    Private _posicionLogo As ContentAlignment = ContentAlignment.BottomLeft

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
        ' El fondo se mueve muy despacio: 8 fps bastan y ahorran CPU.
        _temporizador.Interval = 120
        _animar = SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno

        AddHandler _temporizador.Tick, AddressOf AlTic
        AddHandler _temporizadorAmbiente.Tick, AddressOf AlTicAmbiente
        AddHandler _destello.Frame, AddressOf AlFrameDestello
        AddHandler Me.VisibleChanged, AddressOf AlCambiarVisibilidad
        AddHandler Me.Disposed, AddressOf AlDispose
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property AnimarAmbiente As Boolean
        Get
            Return _animarAmbiente
        End Get
        Set(value As Boolean)
            _animarAmbiente = value AndAlso Not Diseno.EnDiseno
            If _animarAmbiente AndAlso Visible Then
                _temporizadorAmbiente.Start()
            Else
                _temporizadorAmbiente.Stop()
            End If
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property OpacidadVelo As Integer
        Get
            Return _opacidadVelo
        End Get
        Set(value As Integer)
            _opacidadVelo = Math.Max(0, Math.Min(255, value))
            InvalidarCache()
            Me.Invalidate(True)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Logo As Image
        Get
            Return _logo
        End Get
        Set(value As Image)
            _logo = value
            InvalidarCache()
            Me.Invalidate(True)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property MarcaTexto As String
        Get
            Return _marcaTexto
        End Get
        Set(value As String)
            _marcaTexto = If(value, String.Empty)
            InvalidarCache()
            Me.Invalidate(True)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property TamanoLogo As Integer
        Get
            Return _tamanoLogo
        End Get
        Set(value As Integer)
            _tamanoLogo = Math.Max(16, value)
            InvalidarCache()
            Me.Invalidate(True)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property PosicionLogo As ContentAlignment
        Get
            Return _posicionLogo
        End Get
        Set(value As ContentAlignment)
            _posicionLogo = value
            InvalidarCache()
            Me.Invalidate(True)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property AnimarFondo As Boolean
        Get
            Return _animar
        End Get
        Set(value As Boolean)
            _animar = value AndAlso Not Diseno.EnDiseno
            If _animar AndAlso Me.Visible Then
                _temporizador.Start()
            Else
                _temporizador.Stop()
            End If
            Me.Invalidate(True)
        End Set
    End Property

    ''' <summary>
    ''' Barrido de luz diagonal de entrada. Se usa una sola vez por pantalla.
    ''' </summary>
    Public Sub Destello(Optional duracion As Integer = 900)
        If Not Me.Visible OrElse Diseno.EnDiseno Then
            _progresoDestello = 1.0
            Me.Invalidate(True)
            Return
        End If

        _progresoDestello = 0.0
        _destello.Iniciar(Math.Max(duracion, 1), 0, AddressOf Easing.EntradaSalidaCubica)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        _reloj.Restart()
        If _animar AndAlso Me.Visible AndAlso Not Diseno.EnDiseno Then _temporizador.Start()
        If _animarAmbiente AndAlso Me.Visible AndAlso Not Diseno.EnDiseno Then _temporizadorAmbiente.Start()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        InvalidarCache()
    End Sub

    Protected Overrides Sub OnBackgroundImageChanged(e As EventArgs)
        MyBase.OnBackgroundImageChanged(e)
        InvalidarCache()
    End Sub

    Private Sub InvalidarCache()
        If _cacheFondo IsNot Nothing Then
            _cacheFondo.Dispose()
            _cacheFondo = Nothing
        End If
        If _cacheOverlay IsNot Nothing Then
            _cacheOverlay.Dispose()
            _cacheOverlay = Nothing
        End If
    End Sub

    Private Sub AsegurarOverlay(ancho As Integer, alto As Integer)
        If _cacheOverlay IsNot Nothing Then Return

        If Diseno.EnDiseno AndAlso _logo Is Nothing Then
            _logo = UtilidadesImagen.CargarRecurso("encarta-logo.png")
        End If

        Dim bmp As New Bitmap(Math.Max(1, ancho), Math.Max(1, alto))
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.HighQuality

            If _opacidadVelo > 0 Then
                Using velo As New SolidBrush(Color.FromArgb(_opacidadVelo, 0, 0, 0))
                    g.FillRectangle(velo, 0, 0, ancho, alto)
                End Using
            End If

            Using vineta As Bitmap = Textura.CrearVineta(ancho, alto, 90)
                g.DrawImage(vineta, 0, 0, ancho, alto)
            End Using

            Textura.DibujarGrano(g, New Rectangle(0, 0, ancho, alto))
            DibujarMarca(g, ancho, alto)
        End Using
        _cacheOverlay = bmp
    End Sub

    Private Sub AsegurarCache(ancho As Integer, alto As Integer)
        Dim imagen As Image = Me.BackgroundImage
        If imagen Is Nothing OrElse ancho <= 0 OrElse alto <= 0 Then Return
        If _cacheFondo IsNot Nothing Then Return

        Dim escala As Double = Math.Max(ancho / CDbl(imagen.Width), alto / CDbl(imagen.Height)) * 1.12
        Dim anchoCache As Integer = Math.Max(1, CInt(Math.Ceiling(imagen.Width * escala)))
        Dim altoCache As Integer = Math.Max(1, CInt(Math.Ceiling(imagen.Height * escala)))

        Dim bmp As New Bitmap(anchoCache, altoCache)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.SmoothingMode = SmoothingMode.HighQuality
            g.DrawImage(imagen, 0, 0, anchoCache, altoCache)
        End Using
        _cacheFondo = bmp
    End Sub

    Private Sub AlCambiarVisibilidad(sender As Object, e As EventArgs)
        If Diseno.EnDiseno Then
            _temporizador.Stop()
            Return
        End If

        If _animar AndAlso Me.Visible Then
            _temporizador.Start()
        Else
            _temporizador.Stop()
            _destello.Detener()
        End If

        If _animarAmbiente AndAlso Me.Visible Then
            _temporizadorAmbiente.Start()
        Else
            _temporizadorAmbiente.Stop()
            _puntoCursor = Nothing
        End If
    End Sub

    Private Sub AlTic(sender As Object, e As EventArgs)
        Me.Invalidate(True)
    End Sub

    Private Sub AlTicAmbiente(sender As Object, e As EventArgs)
        If Not _animarAmbiente OrElse Not Visible Then Return
        Try
            Dim punto As Point = PointToClient(Cursor.Position)
            _puntoCursor = If(ClientRectangle.Contains(punto), punto, CType(Nothing, Point?))
        Catch
            _puntoCursor = Nothing
        End Try
        Invalidate()
    End Sub

    Private Sub AlFrameDestello(progreso As Double)
        _progresoDestello = progreso
        Me.Invalidate(True)
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        e.Graphics.Clear(Me.BackColor)
        DibujarFondo(e.Graphics)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
    End Sub

    Private Sub DibujarFondo(g As Graphics)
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

        AsegurarCache(ancho, alto)
        Dim fuente As Image = If(_cacheFondo, imagen)

        g.InterpolationMode = InterpolationMode.Bilinear
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.SmoothingMode = SmoothingMode.HighQuality
        g.DrawImage(fuente, CSng(desplazamientoX), CSng(desplazamientoY),
                    CSng(anchoDibujo), CSng(altoDibujo))

        AsegurarOverlay(ancho, alto)
        If _cacheOverlay IsNot Nothing Then
            g.DrawImage(_cacheOverlay, 0, 0, ancho, alto)
        End If

        DibujarAmbiente(g, ancho, alto)

        If _progresoDestello < 1.0 Then
            Dim centro As Integer = CInt(-180 + (ancho + 360) * _progresoDestello)
            Dim puntos As Point() = {
                New Point(centro - 90, 0),
                New Point(centro - 20, 0),
                New Point(centro + 80, alto),
                New Point(centro + 10, alto)
            }
            Using brillo As New SolidBrush(Color.FromArgb(20, 255, 255, 255))
                g.FillPolygon(brillo, puntos)
            End Using
        End If
    End Sub

    Private Sub DibujarAmbiente(g As Graphics, ancho As Integer, alto As Integer)
        If Not _animarAmbiente Then Return

        Dim tiempo As Double = _reloj.Elapsed.TotalSeconds
        Using polvo As New SolidBrush(Color.FromArgb(22, 220, 220, 225))
            For i As Integer = 0 To 15
                Dim fase As Double = (tiempo / 18.0 + i * 0.137) Mod 1.0
                Dim x As Integer = CInt(((i * 73 + 41) Mod Math.Max(1, ancho)) +
                                        Math.Sin(tiempo * 0.25 + i) * 5.0)
                Dim y As Integer = CInt((alto + 40) - fase * (alto + 80) + (i Mod 3) * 11)
                Dim radio As Integer = If(i Mod 5 = 0, 2, 1)
                polvo.Color = Color.FromArgb(If(i Mod 4 = 0, 30, 16), 220, 220, 225)
                g.FillEllipse(polvo, x, y, radio, radio)
            Next
        End Using

        If _puntoCursor.HasValue Then
            Dim p As Point = _puntoCursor.Value
            Dim radio As Integer = 180
            Using ruta As New GraphicsPath()
                ruta.AddEllipse(p.X - radio, p.Y - radio, radio * 2, radio * 2)
                Using halo As New PathGradientBrush(ruta)
                    halo.CenterColor = Color.FromArgb(18, 255, 255, 255)
                    halo.SurroundColors = {Color.FromArgb(0, 255, 255, 255)}
                    g.FillPath(halo, ruta)
                End Using
            End Using
        End If
    End Sub

    Private Sub DibujarMarca(g As Graphics, ancho As Integer, alto As Integer)
        If _logo Is Nothing AndAlso String.IsNullOrWhiteSpace(_marcaTexto) Then Return

        Dim tamano As Integer = _tamanoLogo
        Dim x As Integer = 24
        Dim y As Integer = alto - tamano - 24

        Select Case _posicionLogo
            Case ContentAlignment.TopLeft
                x = 24
                y = 18
            Case ContentAlignment.TopRight
                x = ancho - tamano - 24
                y = 18
            Case ContentAlignment.BottomRight
                x = ancho - tamano - 24
                y = alto - tamano - 24
            Case ContentAlignment.MiddleCenter
                x = (ancho - tamano) \ 2
                y = (alto - tamano) \ 2
            Case Else
                x = 24
                y = alto - tamano - 24
        End Select

        If _logo IsNot Nothing Then
            g.DrawImage(_logo, x, y, tamano, tamano)
        End If

        If Not String.IsNullOrWhiteSpace(_marcaTexto) Then
            Dim xTexto As Integer = If(_logo IsNot Nothing, x + tamano + 12, x)
            Using pincel As New SolidBrush(Color.FromArgb(165, Tema.TextoPrincipal))
                g.DrawString(_marcaTexto, _fuenteMarca, pincel,
                             CSng(xTexto), CSng(y + tamano \ 2 - 9))
            End Using
            Using linea As New Pen(Color.FromArgb(120, Tema.VinotintoHover), 1.0F)
                g.DrawLine(linea, xTexto, y + tamano \ 2 + 9,
                           xTexto + tamano * 2, y + tamano \ 2 + 9)
            End Using
        End If
    End Sub

    Private Sub AlDispose(sender As Object, e As EventArgs)
        If _disposed Then Return
        _disposed = True
        _temporizador.Stop()
        _temporizadorAmbiente.Stop()
        RemoveHandler _temporizador.Tick, AddressOf AlTic
        RemoveHandler _temporizadorAmbiente.Tick, AddressOf AlTicAmbiente
        _temporizador.Dispose()
        _temporizadorAmbiente.Dispose()
        _destello.Dispose()
        InvalidarCache()
    End Sub

End Class
