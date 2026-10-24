Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Instantánea que vuela desde la lista hasta la imagen principal de la ficha.
Friend Class PanelHeroTransicion
    Inherits Control

    Private _imagen As Image

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoDetalle
        Visible = False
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

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.Clear(Tema.FondoDetalle)

        Dim area As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using ruta As GraphicsPath = CrearRuta(area, 8)
            Dim estado As GraphicsState = g.Save()
            Try
                g.SetClip(ruta)
                If _imagen IsNot Nothing Then
                    Dim escala As Double = Math.Max(area.Width / CDbl(_imagen.Width),
                                                    area.Height / CDbl(_imagen.Height))
                    Dim ancho As Double = _imagen.Width * escala
                    Dim alto As Double = _imagen.Height * escala
                    Dim x As Double = area.X + (area.Width - ancho) / 2.0R
                    Dim y As Double = area.Y + (area.Height - alto) / 2.0R
                    g.DrawImage(_imagen, CSng(x), CSng(y), CSng(ancho), CSng(alto))
                End If
                Using velo As New SolidBrush(Color.FromArgb(45, 11, 11, 13))
                    g.FillRectangle(velo, area)
                End Using
            Finally
                g.Restore(estado)
            End Try

            Using borde As New Pen(Color.FromArgb(150, Tema.VinotintoActivo), 1.0F)
                g.DrawPath(borde, ruta)
            End Using
        End Using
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

End Class
