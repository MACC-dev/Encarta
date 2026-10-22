Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' PictureBox que revela la imagen con un barrido horizontal y una línea
' de acento vinotinto en el borde del revelado.
Friend Class PictureBoxReveal
    Inherits PictureBox

    Private ReadOnly _animador As New Animador()
    Private _progreso As Double = 1.0
    Private _disposed As Boolean

    Public Sub New()
        DoubleBuffered = True
        AddHandler _animador.Frame, AddressOf AlFrame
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

    Public Sub Revelar(Optional duracion As Integer = 350)
        If Not SystemInformation.UIEffectsEnabled Then
            Progreso = 1.0
            Return
        End If

        Progreso = 0.0
        _animador.Iniciar(duracion)
    End Sub

    Private Sub AlFrame(valor As Double)
        Me.Progreso = valor
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Me.BackColor)

        Dim imagen As Image = Me.Image
        If imagen Is Nothing Then Return

        Dim ancho As Integer = Me.ClientSize.Width
        Dim alto As Integer = Me.ClientSize.Height
        If ancho <= 0 OrElse alto <= 0 Then Return

        Dim g As Graphics = e.Graphics
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.SmoothingMode = SmoothingMode.HighQuality

        Dim escala As Double = Math.Min(ancho / CDbl(imagen.Width), alto / CDbl(imagen.Height))
        Dim anchoDibujo As Double = imagen.Width * escala
        Dim altoDibujo As Double = imagen.Height * escala
        Dim x As Double = (ancho - anchoDibujo) / 2.0R
        Dim y As Double = (alto - altoDibujo) / 2.0R

        Dim anchoVisible As Integer = Math.Max(1, CInt(Math.Round(anchoDibujo * _progreso)))
        Dim recorte As New Rectangle(CInt(x), CInt(y), anchoVisible, CInt(altoDibujo))

        Dim estado As GraphicsState = g.Save()
        Try
            g.SetClip(recorte)
            g.DrawImage(imagen, CSng(x), CSng(y), CSng(anchoDibujo), CSng(altoDibujo))
        Finally
            g.Restore(estado)
        End Try

        If _progreso > 0.0 AndAlso _progreso < 1.0 Then
            Using lapiz As New Pen(Tema.VinotintoActivo, 2.0F)
                g.DrawLine(lapiz, CSng(x + anchoVisible), CSng(y),
                           CSng(x + anchoVisible), CSng(y + altoDibujo))
            End Using
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso Not _disposed Then
            _disposed = True
            _animador.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
