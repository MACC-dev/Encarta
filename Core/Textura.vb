Imports System.Drawing
Imports System.Drawing.Drawing2D

' Texturas estáticas y cacheadas: grano de película y viñeta.
' No usan animación propia, así que no consumen CPU en reposo.
Friend Module Textura

    Private ReadOnly _grano As Bitmap = CrearGrano()
    Private ReadOnly _pincelGrano As New TextureBrush(_grano)

    Friend Function ObtenerGrano() As Image
        Return _grano
    End Function

    ''' <summary>
    ''' Grano de película muy sutil. Se dibuja sobre fondos y tarjetas.
    ''' </summary>
    Friend Sub DibujarGrano(g As Graphics, rect As Rectangle, Optional intensidad As Integer = 1)
        If g Is Nothing OrElse rect.Width <= 0 OrElse rect.Height <= 0 Then Return

        Dim estado As GraphicsState = g.Save()
        Try
            g.CompositingMode = CompositingMode.SourceOver
            g.FillRectangle(_pincelGrano, rect)
            If intensidad > 1 Then g.FillRectangle(_pincelGrano, rect)
        Finally
            g.Restore(estado)
        End Try
    End Sub

    ''' <summary>
    ''' Genera una viñeta radial hacia los bordes. Devuelve un bitmap que el
    ''' llamador debe liberar cuando cambie de tamaño.
    ''' </summary>
    Friend Function CrearVineta(ancho As Integer, alto As Integer,
                                Optional alfa As Integer = 120) As Bitmap
        Dim w As Integer = Math.Max(1, ancho)
        Dim h As Integer = Math.Max(1, alto)
        Dim bmp As New Bitmap(w, h)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim area As New Rectangle(-w \ 8, -h \ 8, w + w \ 4, h + h \ 4)
            Using ruta As New GraphicsPath()
                ruta.AddEllipse(area)
                Using pincel As New PathGradientBrush(ruta)
                    pincel.CenterColor = Color.Transparent
                    pincel.SurroundColors = New Color() {Color.FromArgb(alfa, 0, 0, 0)}
                    g.FillRectangle(pincel, 0, 0, w, h)
                End Using
            End Using
        End Using

        Return bmp
    End Function

    Private Function CrearGrano() As Bitmap
        Dim bmp As New Bitmap(128, 128)
        Dim rnd As New Random(1971)

        For y As Integer = 0 To bmp.Height - 1
            For x As Integer = 0 To bmp.Width - 1
                Dim alfa As Integer = rnd.Next(0, 13)
                If alfa = 0 Then
                    bmp.SetPixel(x, y, Color.Transparent)
                ElseIf rnd.NextDouble() < 0.22 Then
                    bmp.SetPixel(x, y, Color.FromArgb(alfa, 0, 0, 0))
                Else
                    bmp.SetPixel(x, y, Color.FromArgb(alfa, 255, 255, 255))
                End If
            Next
        Next

        Return bmp
    End Function

End Module
