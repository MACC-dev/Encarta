Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Tarjeta flotante que anticipa el expediente al pasar por la lista.
Friend Class PanelPreviewCaso
    Inherits Control

    Private Shared ReadOnly _fuenteTitulo As New Font("Segoe UI", 11.5F, FontStyle.Bold)
    Private Shared ReadOnly _fuenteEtiqueta As New Font("Segoe UI", 8.0F, FontStyle.Bold)
    Private Shared ReadOnly _fuenteTexto As New Font("Segoe UI", 8.5F, FontStyle.Regular)

    Private ReadOnly _animador As New Animador()
    Private _imagen As Image
    Private _titulo As String = String.Empty
    Private _categoria As String = String.Empty
    Private _estado As EstadoCaso = EstadoCaso.SinResolver
    Private _numero As Integer
    Private _progreso As Double = 1.0
    Private _ocultando As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoPanel
        Size = New Size(284, 224)
        Visible = False
        AddHandler _animador.Frame, AddressOf AlFrame
        AddHandler _animador.Finalizado, AddressOf AlFinalizar
    End Sub

    Public Sub Mostrar(caso As CasoEnciclopedia, numero As Integer, categoria As String)
        If caso Is Nothing Then Return
        _imagen = caso.Imagen
        _titulo = caso.Titulo
        _categoria = categoria
        _estado = caso.Estado
        _numero = numero
        _ocultando = False
        Visible = True
        BringToFront()
        _progreso = 0.0
        If SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno Then
            _animador.Iniciar(150, 0, AddressOf Easing.SalidaCubica)
        Else
            _progreso = 1.0
            Invalidate()
        End If
    End Sub

    Public Sub Ocultar()
        If Not Visible OrElse _ocultando Then Return
        _ocultando = True
        _animador.Detener()
        If SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno Then
            _animador.Iniciar(120, 0, AddressOf Easing.SalidaCubica)
        Else
            _progreso = 0.0
            Visible = False
        End If
    End Sub

    Public Sub OcultarInmediato()
        _ocultando = True
        _animador.Detener()
        _progreso = 0.0
        Visible = False
        Invalidate()
    End Sub

    Private Sub AlFrame(progreso As Double)
        _progreso = If(_ocultando, 1.0 - progreso, progreso)
        Invalidate()
    End Sub

    Private Sub AlFinalizar()
        _progreso = If(_ocultando, 0.0, 1.0)
        If _ocultando Then Visible = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.Clear(Tema.FondoPrincipal)

        Dim p As Double = Movimiento.Acotar(_progreso)
        If p <= 0.01 Then Return

        Dim area As New Rectangle(0, CInt((1.0 - p) * 8.0), Width - 1, Height - 1)
        Using ruta As GraphicsPath = CrearRuta(area, 10)
            Using fondo As New SolidBrush(Color.FromArgb(CInt(245 * p), Tema.FondoPanel))
                g.FillPath(fondo, ruta)
            End Using

            Dim altoImagen As Integer = 116
            Dim estadoClip As GraphicsState = g.Save()
            Try
                g.SetClip(ruta)
                If _imagen IsNot Nothing Then
                    Dim escala As Double = Math.Max(area.Width / CDbl(_imagen.Width),
                                                    altoImagen / CDbl(_imagen.Height))
                    Dim ancho As Double = _imagen.Width * escala
                    Dim alto As Double = _imagen.Height * escala
                    Dim x As Double = area.X + (area.Width - ancho) / 2.0R
                    Dim yImagen As Double = area.Y + (altoImagen - alto) / 2.0R
                    g.DrawImage(_imagen, CSng(x), CSng(yImagen), CSng(ancho), CSng(alto))
                Else
                    Using b As New SolidBrush(Tema.FondoLista)
                        g.FillRectangle(b, area.X, area.Y, area.Width, altoImagen)
                    End Using
                End If
                Using degradado As New LinearGradientBrush(
                    New Rectangle(area.X, area.Y + 42, area.Width, altoImagen - 42),
                    Color.Transparent, Color.FromArgb(245, 9, 9, 12), LinearGradientMode.Vertical)
                    g.FillRectangle(degradado, area.X, area.Y + 42, area.Width, altoImagen - 42)
                End Using
            Finally
                g.Restore(estadoClip)
            End Try

            Using borde As New Pen(Color.FromArgb(CInt(110 * p), Tema.Borde), 1.0F)
                g.DrawPath(borde, ruta)
            End Using
        End Using

        Dim xTexto As Integer = 14
        Dim y As Integer = 126
        TextRenderer.DrawText(g, _titulo, _fuenteTitulo,
            New Rectangle(xTexto, y, Width - 28, 42), Color.FromArgb(CInt(255 * p), Tema.TextoPrincipal),
            TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)

        Using b As New SolidBrush(Color.FromArgb(CInt(255 * p), Tema.TextoTenue))
            Dim detalle As String = String.Format("EXP. {0:00}  ·  {1}", _numero, _categoria)
            g.DrawString(detalle, _fuenteTexto, b, xTexto, y + 46)
        End Using

        DibujarEstado(g, xTexto, Height - 35, p)
    End Sub

    Private Sub DibujarEstado(g As Graphics, x As Integer, y As Integer, p As Double)
        Dim texto As String = EtiquetaChip.TextoEstado(_estado)
        Dim ancho As Integer = TextRenderer.MeasureText(texto, _fuenteEtiqueta).Width + 18
        Dim rect As New Rectangle(x, y, ancho, 22)
        Dim color As Color = Color.FromArgb(CInt(42 * p), Tema.VinotintoActivo)
        Using ruta As GraphicsPath = CrearRuta(rect, 11)
            Using b As New SolidBrush(color)
                g.FillPath(b, ruta)
            End Using
            Using lapiz As New Pen(Color.FromArgb(CInt(120 * p), Tema.VinotintoActivo), 1.0F)
                g.DrawPath(lapiz, ruta)
            End Using
        End Using
        TextRenderer.DrawText(g, texto, _fuenteEtiqueta, rect,
            Color.FromArgb(CInt(255 * p), Tema.TextoPrincipal),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub

    Private Shared Function CrearRuta(rect As Rectangle, radio As Integer) As GraphicsPath
        Dim ruta As New GraphicsPath()
        Dim r As Integer = Math.Max(0, Math.Min(radio, Math.Min(rect.Width, rect.Height) \ 2))
        Dim d As Integer = r * 2
        ruta.AddArc(rect.X, rect.Y, d, d, 180, 90)
        ruta.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        ruta.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        ruta.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        ruta.CloseFigure()
        Return ruta
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _animador.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
