Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' PictureBox que revela la imagen con un barrido horizontal, esquinas
' redondeadas y un zoom posterior muy lento.
Friend Class PictureBoxReveal
    Inherits PictureBox

    Private Shared ReadOnly _fuenteCredito As New Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point)

    Private ReadOnly _animador As New Animador()
    Private ReadOnly _animZoom As New Animador()
    Private ReadOnly _relojZoom As New Stopwatch()
    Private _progreso As Double = 1.0
    Private _zoom As Double = 1.0
    Private _panX As Double
    Private _panY As Double
    Private _sobre As Boolean = False
    Private _disposed As Boolean
    Private _parallaxX As Single
    Private _parallaxY As Single

    Public Event ClicImagen As EventHandler

    Public Sub New()
        DoubleBuffered = True
        AddHandler _animador.Frame, AddressOf AlFrame
        AddHandler _animador.Finalizado, AddressOf AlRevelado
        AddHandler _animZoom.Frame, AddressOf AlFrameZoom
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Progreso As Double
        Get
            Return _progreso
        End Get
        Set(value As Double)
            _progreso = Math.Max(0.0, Math.Min(1.0, value))
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property RadioEsquina As Integer = 8

    ' Rellena los laterales con una copia oscurecida de la misma imagen
    ' para evitar barras negras cuando la foto no es 16:9.
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property FondoAmbiental As Boolean = True

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property PermitirParallax As Boolean = True

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property IntensidadParallax As Single = 3.0F

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Credito As String = String.Empty

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property MostrarIndicadorZoom As Boolean = True

    Public Sub Revelar(Optional duracion As Integer = 350)
        _animZoom.Detener()
        _zoom = 1.0
        _panX = 0
        _panY = 0

        If Not SystemInformation.UIEffectsEnabled OrElse Diseno.EsDiseno(Me) Then
            Progreso = 1.0
            Return
        End If

        Progreso = 0.0
        _animador.Iniciar(duracion, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Public Sub IniciarZoom()
        If _disposed OrElse Not SystemInformation.UIEffectsEnabled OrElse
           Diseno.EsDiseno(Me) OrElse Me.Image Is Nothing Then Return

        _zoom = 1.0
        _panX = 0
        _panY = 0
        _relojZoom.Restart()
        _animZoom.Iniciar(6000, 150, AddressOf Easing.Lineal)
    End Sub

    Private Sub AlFrame(valor As Double)
        Me.Progreso = valor
    End Sub

    Private Sub AlRevelado()
        IniciarZoom()
    End Sub

    Private Sub AlFrameZoom(progreso As Double)
        ' El zoom es muy lento: 5 fps sobran para que se vea fluido.
        If progreso < 1.0 AndAlso _relojZoom.ElapsedMilliseconds < 200 Then Return
        _relojZoom.Restart()

        _zoom = 1.0 + 0.03 * progreso
        _panX = (progreso - 0.5) * 6.0
        _panY = (progreso - 0.5) * 4.0
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Me.BackColor)

        Dim imagen As Image = Me.Image
        If imagen Is Nothing Then Return

        Dim ancho As Integer = Me.ClientSize.Width
        Dim alto As Integer = Me.ClientSize.Height
        If ancho <= 0 OrElse alto <= 0 Then Return

        Dim g As Graphics = e.Graphics
        g.InterpolationMode = If(_animZoom.Activo, InterpolationMode.Bilinear, InterpolationMode.HighQualityBicubic)
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim escala As Double = Math.Min(ancho / CDbl(imagen.Width), alto / CDbl(imagen.Height)) * _zoom
        Dim anchoDibujo As Double = imagen.Width * escala
        Dim altoDibujo As Double = imagen.Height * escala
        Dim x As Double = (ancho - anchoDibujo) / 2.0R + _panX + _parallaxX
        Dim y As Double = (alto - altoDibujo) / 2.0R + _panY + _parallaxY

        Dim areaControl As New Rectangle(0, 0, Math.Max(0, ancho - 1), Math.Max(0, alto - 1))
        Dim anchoVisibleControl As Integer = Math.Max(1, CInt(Math.Round(ancho * _progreso)))

        Using ruta As GraphicsPath = CrearRutaRedondeada(areaControl, RadioEsquina)
            Dim estado As GraphicsState = g.Save()
            Try
                g.SetClip(ruta)
                If _progreso < 1.0 Then
                    g.SetClip(New Rectangle(0, 0, anchoVisibleControl, alto), CombineMode.Intersect)
                End If

                If FondoAmbiental Then
                    Dim escalaFondo As Double = Math.Max(ancho / CDbl(imagen.Width),
                                                         alto / CDbl(imagen.Height)) * 1.02
                    Dim anchoFondo As Double = imagen.Width * escalaFondo
                    Dim altoFondo As Double = imagen.Height * escalaFondo
                    Dim xFondo As Double = (ancho - anchoFondo) / 2.0R
                    Dim yFondo As Double = (alto - altoFondo) / 2.0R
                    g.DrawImage(imagen, CSng(xFondo), CSng(yFondo),
                                CSng(anchoFondo), CSng(altoFondo))

                    Using velo As New SolidBrush(Color.FromArgb(155, 11, 11, 13))
                        g.FillRectangle(velo, 0, 0, ancho, alto)
                    End Using
                End If

                g.DrawImage(imagen, CSng(x), CSng(y), CSng(anchoDibujo), CSng(altoDibujo))
                DibujarTextura(g, areaControl)

                ' Degradado inferior para fundir la foto con el expediente.
                Dim altoDegradado As Integer = Math.Min(76, Math.Max(24, alto \ 4))
                Using degradado As New LinearGradientBrush(
                    New Rectangle(0, alto - altoDegradado, ancho, altoDegradado),
                    Color.Transparent, Tema.FondoDetalle, LinearGradientMode.Vertical)
                    g.FillRectangle(degradado, 0, alto - altoDegradado, ancho, altoDegradado)
                End Using

                DibujarCredito(g, ancho, alto)
            Finally
                g.Restore(estado)
            End Try

            Using lapiz As New Pen(Color.FromArgb(90, Tema.Borde), 1.0F)
                g.DrawPath(lapiz, ruta)
            End Using
        End Using

        If _progreso >= 0.99 Then
            DibujarEsquinas(g, areaControl)
            DibujarIndicadorZoom(g, ancho)
        End If

        If _progreso > 0.0 AndAlso _progreso < 1.0 Then
            Using lapiz As New Pen(Tema.VinotintoActivo, 2.0F)
                g.DrawLine(lapiz, CSng(anchoVisibleControl), 0,
                           CSng(anchoVisibleControl), CSng(alto))
            End Using
        End If
    End Sub

    Private Sub DibujarTextura(g As Graphics, area As Rectangle)
        If _progreso < 0.99 Then Return

        Using scan As New Pen(Color.FromArgb(7, 255, 255, 255), 1.0F)
            For y As Integer = area.Top + 2 To area.Bottom Step 4
                g.DrawLine(scan, area.Left, y, area.Right, y)
            Next
        End Using

        Using puntos As New SolidBrush(Color.FromArgb(16, 0, 0, 0))
            For i As Integer = 0 To 11
                Dim x As Integer = area.Left + ((i * 83 + 19) Mod Math.Max(1, area.Width))
                Dim y As Integer = area.Top + ((i * 47 + 31) Mod Math.Max(1, area.Height))
                g.FillRectangle(puntos, x, y, 1, 1)
            Next
        End Using
    End Sub

    Private Sub DibujarCredito(g As Graphics, ancho As Integer, alto As Integer)
        If String.IsNullOrWhiteSpace(Credito) Then Return

        Dim anchoMaximo As Integer = Math.Min(Math.Max(180, ancho - 24), 560)
        Dim tamano As Size = TextRenderer.MeasureText(Credito, _fuenteCredito,
            New Size(anchoMaximo - 18, 20), TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        Dim anchoEtiqueta As Integer = Math.Min(anchoMaximo, tamano.Width + 18)
        Dim area As New Rectangle(12, alto - 34, Math.Max(120, anchoEtiqueta), 24)

        Using ruta As GraphicsPath = CrearRutaRedondeada(area, 8)
            Using fondo As New SolidBrush(Color.FromArgb(If(_sobre, 185, 145), 11, 11, 13))
                g.FillPath(fondo, ruta)
            End Using
            Using borde As New Pen(Color.FromArgb(If(_sobre, 120, 55), Tema.Borde), 1.0F)
                g.DrawPath(borde, ruta)
            End Using
        End Using

        TextRenderer.DrawText(g, Credito, _fuenteCredito,
            New Rectangle(area.X + 9, area.Y, area.Width - 18, area.Height),
            Tema.TextoSecundario,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Private Sub DibujarEsquinas(g As Graphics, area As Rectangle)
        Dim color As Color = Color.FromArgb(If(_sobre, 145, 70), Tema.TextoPrincipal)
        Dim largo As Integer = 14
        Dim margen As Integer = 10

        Using lapiz As New Pen(color, 1.2F)
            g.DrawLines(lapiz, {New Point(area.Left + margen, area.Top + margen + largo),
                                New Point(area.Left + margen, area.Top + margen),
                                New Point(area.Left + margen + largo, area.Top + margen)})
            g.DrawLines(lapiz, {New Point(area.Right - margen - largo, area.Top + margen),
                                New Point(area.Right - margen, area.Top + margen),
                                New Point(area.Right - margen, area.Top + margen + largo)})
            g.DrawLines(lapiz, {New Point(area.Left + margen, area.Bottom - margen - largo),
                                New Point(area.Left + margen, area.Bottom - margen),
                                New Point(area.Left + margen + largo, area.Bottom - margen)})
            g.DrawLines(lapiz, {New Point(area.Right - margen - largo, area.Bottom - margen),
                                New Point(area.Right - margen, area.Bottom - margen),
                                New Point(area.Right - margen, area.Bottom - margen - largo)})
        End Using
    End Sub

    Private Sub DibujarIndicadorZoom(g As Graphics, ancho As Integer)
        If Not _sobre OrElse Not MostrarIndicadorZoom Then Return

        Dim area As New Rectangle(Math.Max(8, ancho - 42), 12, 30, 30)
        Using b As New SolidBrush(Color.FromArgb(160, Tema.FondoPrincipal))
            g.FillEllipse(b, area)
        End Using
        Using p As New Pen(Color.FromArgb(95, Tema.Borde), 1.0F)
            g.DrawEllipse(p, area)
        End Using
        IconosLinea.Dibujar(g, New Rectangle(area.X + 7, area.Y + 7, 16, 16),
                            IconoLinea.Lupa, Tema.TextoPrincipal, 1.4F)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _sobre = True
        Cursor = Cursors.Hand
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If Not PermitirParallax OrElse Not _sobre Then Return

        Dim ancho As Integer = Math.Max(1, ClientSize.Width)
        Dim alto As Integer = Math.Max(1, ClientSize.Height)
        Dim nx As Single = (e.X / CSng(ancho) - 0.5F) * 2.0F
        Dim ny As Single = (e.Y / CSng(alto) - 0.5F) * 2.0F
        _parallaxX = -nx * IntensidadParallax
        _parallaxY = -ny * IntensidadParallax
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _sobre = False
        _parallaxX = 0
        _parallaxY = 0
        Cursor = Cursors.Default
        Invalidate()
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        RaiseEvent ClicImagen(Me, EventArgs.Empty)
    End Sub

    Private Function CrearRutaRedondeada(rect As Rectangle, radio As Integer) As GraphicsPath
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

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso Not _disposed Then
            _disposed = True
            _animador.Dispose()
            _animZoom.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
