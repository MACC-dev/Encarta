Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Tarjeta del veredicto con barra de acento, grano y sello de estado.
Friend Class PanelVeredicto
    Inherits Panel

    Private Shared ReadOnly _fuenteCuerpo As New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteSello As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)

    Private _texto As String = String.Empty
    Private _estado As EstadoCaso = EstadoCaso.SinResolver
    Private _progreso As Double = 1.0

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoPanel
    End Sub

    Public Sub Configurar(texto As String, estado As EstadoCaso)
        _texto = If(texto, String.Empty)
        _estado = estado
        Invalidate()
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Progreso As Double
        Get
            Return _progreso
        End Get
        Set(value As Double)
            _progreso = Movimiento.Acotar(value)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Textura.DibujarGrano(g, ClientRectangle)

        Dim anchoBarra As Integer = Math.Max(1, CInt(Math.Round(3.0 * _progreso)))
        Using barra As New SolidBrush(Tema.VinotintoActivo)
            g.FillRectangle(barra, 0, 0, anchoBarra, Height)
        End Using

        Dim colorTexto As Color = Colores.Mezclar(Tema.FondoPanel, Tema.TextoPrincipal, _progreso)
        TextRenderer.DrawText(g, _texto, _fuenteCuerpo,
            New Rectangle(13, 8, Math.Max(40, Width - 132), Math.Max(20, Height - 16)),
            colorTexto, TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)

        If _progreso > 0.04 Then DibujarSello(g)
        If _progreso > 0.72 Then DibujarTinta(g)
    End Sub

    Private Sub DibujarSello(g As Graphics)
        Dim texto As String = EtiquetaChip.TextoSello(_estado)
        Dim ancho As Integer = 112
        Dim alto As Integer = 30
        Dim centroX As Single = Width - 68.0F
        Dim centroY As Single = 38.0F
        Dim escala As Double = 1.22 - 0.22 * _progreso
        Dim alfa As Integer = CInt(58 * _progreso)

        Dim estadoGrafico As GraphicsState = g.Save()
        Try
            g.TranslateTransform(centroX, centroY)
            g.RotateTransform(-12.0F)
            g.ScaleTransform(CSng(escala), CSng(escala))

            Dim area As New Rectangle(-ancho \ 2, -alto \ 2, ancho, alto)
            Using lapiz As New Pen(Color.FromArgb(CInt(alfa * 0.45), Tema.VinotintoActivo), 1.0F)
                g.DrawRectangle(lapiz, area.X + 2, area.Y - 1, area.Width, area.Height)
            End Using
            Using lapiz As New Pen(Color.FromArgb(alfa, Tema.VinotintoActivo), 2.0F)
                g.DrawRectangle(lapiz, area)
            End Using
            Using lapiz As New Pen(Color.FromArgb(CInt(alfa * 0.65), Tema.VinotintoActivo), 1.0F)
                g.DrawRectangle(lapiz, area.X + 3, area.Y + 3, area.Width - 6, area.Height - 6)
            End Using

            Using formato As New StringFormat()
                formato.Alignment = StringAlignment.Center
                formato.LineAlignment = StringAlignment.Center
                Using pincel As New SolidBrush(Color.FromArgb(CInt(alfa * 1.4), Tema.VinotintoActivo))
                    g.DrawString(texto, _fuenteSello, pincel,
                                 New RectangleF(area.X, area.Y, area.Width, area.Height), formato)
                End Using
            End Using
        Finally
            g.Restore(estadoGrafico)
        End Try
    End Sub

    Private Sub DibujarTinta(g As Graphics)
        Dim alfa As Integer = CInt(42 * _progreso)
        If alfa <= 0 Then Return

        Using b As New SolidBrush(Color.FromArgb(alfa, Tema.VinotintoActivo))
            For i As Integer = 0 To 13
                Dim x As Integer = Width - 124 + ((i * 37 + 11) Mod 112)
                Dim y As Integer = 22 + ((i * 19 + 7) Mod 34)
                Dim r As Integer = If(i Mod 4 = 0, 2, 1)
                g.FillEllipse(b, x, y, r, r)
            Next
        End Using
    End Sub

End Class
