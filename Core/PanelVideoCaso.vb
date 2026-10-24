Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Póster interactivo de la sección Video. Mantiene la imagen del caso,
' muestra la duración y abre el reproductor sin cargar WebView2 en la lista.
Friend Class PanelVideoCaso
    Inherits Control

    Private Shared ReadOnly _fuenteTitulo As New Font("Segoe UI", 11.5F, FontStyle.Bold)
    Private Shared ReadOnly _fuenteCredito As New Font("Segoe UI", 8.5F, FontStyle.Italic)
    Private Shared ReadOnly _fuenteEtiqueta As New Font("Segoe UI", 8.0F, FontStyle.Bold)

    Private _imagen As Image
    Private _titulo As String = "Video del caso"
    Private _duracion As String = "00:12"
    Private _credito As String = String.Empty
    Private _urlBusqueda As String = String.Empty
    Private _disponible As Boolean = True
    Private _sobre As Boolean
    Private ReadOnly _pulso As New Timer() With {.Interval = 100}
    Private _fasePulso As Double

    Public Event ReproducirSolicitado()
    Public Event BuscarSolicitado()

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Tema.FondoDetalle
        Cursor = Cursors.Hand
        TabStop = False
        AddHandler _pulso.Tick, AddressOf AlTicPulso
        AddHandler Me.VisibleChanged, AddressOf AlCambiarVisibilidad
    End Sub

    Private Sub AlTicPulso(sender As Object, e As EventArgs)
        _fasePulso += 0.16
        If _fasePulso > Math.PI * 2.0 Then _fasePulso -= Math.PI * 2.0
        Invalidate()
    End Sub

    Private Sub AlCambiarVisibilidad(sender As Object, e As EventArgs)
        If _disponible AndAlso Visible AndAlso SystemInformation.UIEffectsEnabled AndAlso
           Not Diseno.EnDiseno Then
            _pulso.Start()
        Else
            _pulso.Stop()
        End If
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Imagen As Image
        Get
            Return _imagen
        End Get
        Set(value As Image)
            _imagen = value
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Titulo As String
        Get
            Return _titulo
        End Get
        Set(value As String)
            _titulo = If(value, "Video del caso")
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Duracion As String
        Get
            Return _duracion
        End Get
        Set(value As String)
            _duracion = If(value, "00:12")
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Credito As String
        Get
            Return _credito
        End Get
        Set(value As String)
            _credito = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Disponible As Boolean
        Get
            Return _disponible
        End Get
        Set(value As Boolean)
            _disponible = value
            Cursor = If(value OrElse Not String.IsNullOrWhiteSpace(_urlBusqueda), Cursors.Hand, Cursors.Default)
            If value AndAlso Visible AndAlso SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno Then
                _pulso.Start()
            Else
                _pulso.Stop()
            End If
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property UrlBusqueda As String
        Get
            Return _urlBusqueda
        End Get
        Set(value As String)
            _urlBusqueda = If(value, String.Empty)
            Cursor = If(_disponible OrElse Not String.IsNullOrWhiteSpace(_urlBusqueda), Cursors.Hand, Cursors.Default)
            Invalidate()
        End Set
    End Property

    Friend Shared Function CalcularAlto(ancho As Integer, Optional escala As Double = 1.0R) As Integer
        Dim altoVideo As Integer = CInt(ancho * 9.0R / 16.0R)
        altoVideo = Math.Min(Math.Max(altoVideo, CInt(Math.Round(200 * escala))),
                             CInt(Math.Round(620 * escala)))
        Return altoVideo + 48
    End Function

    Private ReadOnly Property AltoVideo As Integer
        Get
            Return Math.Max(1, Height - 48)
        End Get
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.Clear(BackColor)

        Dim area As New Rectangle(0, 0, Math.Max(1, Width - 1), AltoVideo)
        Using ruta As GraphicsPath = CrearRutaRedondeada(area, 8)
            Dim estado As GraphicsState = g.Save()
            Try
                g.SetClip(ruta)
                DibujarFondo(g, area)
                DibujarDegradado(g, area)
                DibujarEtiqueta(g, area)
                DibujarBoton(g, area)
                DibujarDuracion(g, area)
            Finally
                g.Restore(estado)
            End Try

            Using borde As New Pen(Color.FromArgb(90, Tema.Borde), 1.0F)
                g.DrawPath(borde, ruta)
            End Using
        End Using

        DibujarPie(g)
    End Sub

    Private Sub DibujarFondo(g As Graphics, area As Rectangle)
        If _imagen Is Nothing Then
            Using b As New SolidBrush(Color.FromArgb(18, 18, 22))
                g.FillRectangle(b, area)
            End Using
            Return
        End If

        Dim escala As Double = Math.Max(area.Width / CDbl(_imagen.Width),
                                        area.Height / CDbl(_imagen.Height))
        Dim ancho As Double = _imagen.Width * escala
        Dim alto As Double = _imagen.Height * escala
        Dim x As Double = area.X + (area.Width - ancho) / 2.0R
        Dim y As Double = area.Y + (area.Height - alto) / 2.0R
        g.DrawImage(_imagen, CSng(x), CSng(y), CSng(ancho), CSng(alto))
    End Sub

    Private Sub DibujarDegradado(g As Graphics, area As Rectangle)
        Using b As New LinearGradientBrush(
            New Rectangle(area.X, area.Y, area.Width, area.Height),
            Color.FromArgb(30, 0, 0, 0), Color.FromArgb(225, 5, 5, 7),
            LinearGradientMode.Vertical)
            Dim mezcla As New ColorBlend(3)
            mezcla.Colors = {Color.FromArgb(20, 0, 0, 0), Color.FromArgb(75, 0, 0, 0),
                             Color.FromArgb(225, 5, 5, 7)}
            mezcla.Positions = {0.0F, 0.55F, 1.0F}
            b.InterpolationColors = mezcla
            g.FillRectangle(b, area)
        End Using

        If Not _disponible Then
            Using b As New SolidBrush(Color.FromArgb(185, 5, 5, 7))
                g.FillRectangle(b, area)
            End Using
        End If
    End Sub

    Private Sub DibujarEtiqueta(g As Graphics, area As Rectangle)
        Dim texto As String = If(_disponible, "VIDEO · YOUTUBE", "VIDEO NO DISPONIBLE")
        Dim ancho As Integer = TextRenderer.MeasureText(texto, _fuenteEtiqueta).Width + 22
        Dim rect As New Rectangle(14, 14, ancho, 24)
        Using ruta As GraphicsPath = CrearRutaRedondeada(rect, 12)
            Using b As New SolidBrush(Color.FromArgb(205, Tema.Vinotinto))
                g.FillPath(b, ruta)
            End Using
        End Using
        TextRenderer.DrawText(g, texto, _fuenteEtiqueta, rect, Color.White,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.NoPrefix)
    End Sub

    Private Sub DibujarBoton(g As Graphics, area As Rectangle)
        If Not _disponible Then Return

        Dim pulso As Double = If(_pulso.Enabled, (Math.Sin(_fasePulso) + 1.0) / 2.0, 0.0)
        Dim diametro As Integer = If(_sobre, 66, 62 + CInt(Math.Round(pulso * 2.0)))
        Dim rect As New Rectangle((area.Width - diametro) \ 2,
                                  (area.Height - diametro) \ 2,
                                  diametro, diametro)
        If pulso > 0 Then
            Using halo As New Pen(Color.FromArgb(CInt(28 * pulso), Tema.VinotintoActivo), 2.0F)
                g.DrawEllipse(halo, rect.X - 7, rect.Y - 7, rect.Width + 14, rect.Height + 14)
            End Using
        End If
        Using sombra As New SolidBrush(Color.FromArgb(95, 0, 0, 0))
            g.FillEllipse(sombra, rect.X + 3, rect.Y + 4, rect.Width, rect.Height)
        End Using
        Using b As New SolidBrush(If(_sobre, Tema.VinotintoActivo, Tema.VinotintoHover))
            g.FillEllipse(b, rect)
        End Using
        Using borde As New Pen(Color.FromArgb(220, 255, 255, 255), 1.2F)
            g.DrawEllipse(borde, rect)
        End Using

        Dim lado As Integer = If(_sobre, 21, 19)
        Dim x As Integer = rect.X + rect.Width \ 2 - lado \ 2 + 2
        Dim y As Integer = rect.Y + rect.Height \ 2 - lado \ 2
        Using b As New SolidBrush(Color.White)
            g.FillPolygon(b, {New Point(x, y), New Point(x + lado, y + lado \ 2),
                              New Point(x, y + lado)})
        End Using
    End Sub

    Private Sub DibujarDuracion(g As Graphics, area As Rectangle)
        If String.IsNullOrWhiteSpace(_duracion) Then Return
        Dim ancho As Integer = TextRenderer.MeasureText(_duracion, _fuenteEtiqueta).Width + 18
        Dim rect As New Rectangle(area.Right - ancho - 14, area.Bottom - 34, ancho, 22)
        Using ruta As GraphicsPath = CrearRutaRedondeada(rect, 5)
            Using b As New SolidBrush(Color.FromArgb(205, 0, 0, 0))
                g.FillPath(b, ruta)
            End Using
        End Using
        TextRenderer.DrawText(g, _duracion, _fuenteEtiqueta, rect, Color.White,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.NoPrefix)
    End Sub

    Private Sub DibujarPie(g As Graphics)
        Dim y As Integer = AltoVideo + 7
        TextRenderer.DrawText(g, _titulo, _fuenteTitulo,
            New Rectangle(2, y, Math.Max(1, Width - 4), 20),
            If(_disponible, Tema.TextoPrincipal, Tema.TextoSecundario),
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)

        Dim credito As String = If(_disponible, _credito, "No hay un video completo disponible en YouTube.")
        TextRenderer.DrawText(g, credito, _fuenteCredito,
            New Rectangle(2, y + 20, Math.Max(1, Width - 4), 17),
            Tema.TextoTenue,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        If Not _disponible Then Return
        _sobre = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If Not _sobre Then Return
        _sobre = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left OrElse e.Y > AltoVideo Then Return
        If _disponible Then
            RaiseEvent ReproducirSolicitado()
        ElseIf Not String.IsNullOrWhiteSpace(_urlBusqueda) Then
            RaiseEvent BuscarSolicitado()
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _pulso.Stop()
            _pulso.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Shared Function CrearRutaRedondeada(rect As Rectangle, radio As Integer) As GraphicsPath
        Dim ruta As New GraphicsPath()
        Dim r As Integer = Math.Max(0, Math.Min(radio, Math.Min(rect.Width, rect.Height) \ 2))
        If r <= 0 Then
            ruta.AddRectangle(rect)
            Return ruta
        End If

        Dim d As Integer = r * 2
        ruta.AddArc(rect.X, rect.Y, d, d, 180, 90)
        ruta.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        ruta.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        ruta.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        ruta.CloseFigure()
        Return ruta
    End Function

End Class
