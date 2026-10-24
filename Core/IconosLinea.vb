Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Enum IconoLinea
    Ninguno
    Carpeta
    Globo
    Apagado
    Persona
    Reloj
    Pin
    Escudo
    Mazo
    Documento
    Lupa
    FlechaIzquierda
    FlechaDerecha
    Equis
    FlechaArriba
    Altavoz
    AltavozMudo
    Reproducir
End Enum

' Iconos vectoriales de trazo fino, dibujados a medida para mantener
' la misma estética en botones y encabezados.
Friend Module IconosLinea

    Friend Sub Dibujar(g As Graphics, rect As Rectangle, tipo As IconoLinea,
                       color As Color, Optional grosor As Single = 1.6F)
        If g Is Nothing OrElse tipo = IconoLinea.Ninguno Then Return
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Return

        Dim estado As GraphicsState = g.Save()
        Try
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            Using lapiz As New Pen(color, grosor)
                lapiz.StartCap = LineCap.Round
                lapiz.EndCap = LineCap.Round
                lapiz.LineJoin = LineJoin.Round
                DibujarConLapiz(g, lapiz, rect, tipo)
            End Using
        Finally
            g.Restore(estado)
        End Try
    End Sub

    Friend Function CrearIcono(tipo As IconoLinea, tamano As Integer, color As Color) As Bitmap
        Dim bmp As New Bitmap(Math.Max(1, tamano), Math.Max(1, tamano))
        Using g As Graphics = Graphics.FromImage(bmp)
            Dibujar(g, New Rectangle(0, 0, bmp.Width, bmp.Height), tipo, color)
        End Using
        Return bmp
    End Function

    Private Sub DibujarConLapiz(g As Graphics, lapiz As Pen, rect As Rectangle, tipo As IconoLinea)
        Dim x As Single = rect.X
        Dim y As Single = rect.Y
        Dim w As Single = rect.Width
        Dim h As Single = rect.Height

        Dim px As Func(Of Single, Single) = Function(v) x + v * w / 16.0F
        Dim py As Func(Of Single, Single) = Function(v) y + v * h / 16.0F
        Dim ruta As GraphicsPath

        Select Case tipo
            Case IconoLinea.Carpeta
                ruta = New GraphicsPath()
                ruta.AddLines({New PointF(px(2), py(4.5F)), New PointF(px(6), py(4.5F)),
                               New PointF(px(7.2F), py(6)), New PointF(px(14), py(6)),
                               New PointF(px(14), py(13)), New PointF(px(2), py(13)),
                               New PointF(px(2), py(4.5F))})
                g.DrawPath(lapiz, ruta)
                ruta.Dispose()

            Case IconoLinea.Globo
                g.DrawEllipse(lapiz, px(2), py(2), w * 12.0F / 16.0F, h * 12.0F / 16.0F)
                g.DrawEllipse(lapiz, px(5.2F), py(2), w * 5.6F / 16.0F, h * 12.0F / 16.0F)
                g.DrawLine(lapiz, px(2.4F), py(6), px(13.6F), py(6))
                g.DrawLine(lapiz, px(2.4F), py(10), px(13.6F), py(10))

            Case IconoLinea.Apagado
                g.DrawArc(lapiz, px(3), py(3), w * 10.0F / 16.0F, h * 10.0F / 16.0F, 300, 300)
                g.DrawLine(lapiz, px(8), py(1.8F), px(8), py(7.5F))

            Case IconoLinea.Persona
                g.DrawEllipse(lapiz, px(5.8F), py(2.2F), w * 4.4F / 16.0F, h * 4.4F / 16.0F)
                g.DrawArc(lapiz, px(2.8F), py(8.2F), w * 10.4F / 16.0F,
                          h * 10.0F / 16.0F, 180, 180)

            Case IconoLinea.Reloj
                g.DrawEllipse(lapiz, px(2), py(2), w * 12.0F / 16.0F, h * 12.0F / 16.0F)
                g.DrawLine(lapiz, px(8), py(8), px(8), py(4.4F))
                g.DrawLine(lapiz, px(8), py(8), px(11.2F), py(9.2F))

            Case IconoLinea.Pin
                g.DrawEllipse(lapiz, px(5), py(1.6F), w * 6.0F / 16.0F, h * 6.0F / 16.0F)
                g.DrawLine(lapiz, px(5.2F), py(7.2F), px(8), py(14.2F))
                g.DrawLine(lapiz, px(10.8F), py(7.2F), px(8), py(14.2F))
                g.DrawEllipse(lapiz, px(7.4F), py(4), w * 1.2F / 16.0F, h * 1.2F / 16.0F)

            Case IconoLinea.Escudo
                ruta = New GraphicsPath()
                ruta.AddLines({New PointF(px(8), py(2)), New PointF(px(13), py(4)),
                               New PointF(px(13), py(8))})
                ruta.AddBezier(New PointF(px(13), py(8)), New PointF(px(12.4F), py(11.2F)),
                               New PointF(px(10.2F), py(13.2F)), New PointF(px(8), py(14)))
                ruta.AddBezier(New PointF(px(8), py(14)), New PointF(px(5.8F), py(13.2F)),
                               New PointF(px(3.6F), py(11.2F)), New PointF(px(3), py(8)))
                ruta.AddLine(New PointF(px(3), py(8)), New PointF(px(3), py(4)))
                ruta.CloseFigure()
                g.DrawPath(lapiz, ruta)
                ruta.Dispose()

            Case IconoLinea.Mazo
                ruta = New GraphicsPath()
                ruta.AddLines({New PointF(px(9), py(2)), New PointF(px(13.2F), py(6.2F)),
                               New PointF(px(11), py(8.4F)), New PointF(px(6.8F), py(4.2F))})
                ruta.CloseFigure()
                g.DrawPath(lapiz, ruta)
                ruta.Dispose()
                g.DrawLine(lapiz, px(8.4F), py(6.6F), px(2.4F), py(12.6F))

            Case IconoLinea.Documento
                ruta = New GraphicsPath()
                ruta.AddLines({New PointF(px(4), py(2)), New PointF(px(11), py(2)),
                               New PointF(px(12.5F), py(3.5F)), New PointF(px(12.5F), py(14)),
                               New PointF(px(4), py(14))})
                ruta.CloseFigure()
                g.DrawPath(lapiz, ruta)
                ruta.Dispose()
                g.DrawLine(lapiz, px(6.2F), py(5.5F), px(10.2F), py(5.5F))
                g.DrawLine(lapiz, px(6.2F), py(8), px(10.2F), py(8))
                g.DrawLine(lapiz, px(6.2F), py(10.5F), px(9), py(10.5F))

            Case IconoLinea.Lupa
                g.DrawEllipse(lapiz, px(2.8F), py(2.8F), w * 8.0F / 16.0F, h * 8.0F / 16.0F)
                g.DrawLine(lapiz, px(10.2F), py(10.2F), px(14), py(14))

            Case IconoLinea.FlechaIzquierda
                g.DrawLines(lapiz, {New PointF(px(10), py(3)), New PointF(px(4.2F), py(8)),
                                    New PointF(px(10), py(13))})

            Case IconoLinea.FlechaDerecha
                g.DrawLines(lapiz, {New PointF(px(6), py(3)), New PointF(px(11.8F), py(8)),
                                    New PointF(px(6), py(13))})

            Case IconoLinea.Equis
                g.DrawLine(lapiz, px(4), py(4), px(12), py(12))
                g.DrawLine(lapiz, px(12), py(4), px(4), py(12))

            Case IconoLinea.FlechaArriba
                g.DrawLines(lapiz, {New PointF(px(3), py(10)), New PointF(px(8), py(4.2F)),
                                    New PointF(px(13), py(10))})

            Case IconoLinea.Altavoz
                DibujarAltavoz(g, lapiz, rect, False)

            Case IconoLinea.AltavozMudo
                DibujarAltavoz(g, lapiz, rect, True)

            Case IconoLinea.Reproducir
                g.DrawEllipse(lapiz, px(2), py(2), w * 12.0F / 16.0F, h * 12.0F / 16.0F)
                Using relleno As New SolidBrush(lapiz.Color)
                    g.FillPolygon(relleno, {New PointF(px(6.4F), py(5)),
                                            New PointF(px(11), py(8)),
                                            New PointF(px(6.4F), py(11))})
                End Using
        End Select
    End Sub

    Private Sub DibujarAltavoz(g As Graphics, lapiz As Pen, rect As Rectangle, mudo As Boolean)
        Dim x As Single = rect.X
        Dim y As Single = rect.Y
        Dim w As Single = rect.Width
        Dim h As Single = rect.Height

        Dim px As Func(Of Single, Single) = Function(v) x + v * w / 16.0F
        Dim py As Func(Of Single, Single) = Function(v) y + v * h / 16.0F

        Using ruta As New GraphicsPath()
            ruta.AddLines({New PointF(px(2), py(6)), New PointF(px(5.5F), py(6)),
                           New PointF(px(9.5F), py(2.5F)), New PointF(px(9.5F), py(13.5F)),
                           New PointF(px(5.5F), py(10)), New PointF(px(2), py(10))})
            ruta.CloseFigure()
            g.DrawPath(lapiz, ruta)
        End Using

        If mudo Then
            g.DrawLine(lapiz, px(11), py(5.5F), px(14.5F), py(10.5F))
            g.DrawLine(lapiz, px(14.5F), py(5.5F), px(11), py(10.5F))
        Else
            g.DrawArc(lapiz, px(9), py(5.5F), w * 3.5F / 16.0F, h * 5.0F / 16.0F, -55, 110)
            g.DrawArc(lapiz, px(9), py(3.5F), w * 6.0F / 16.0F, h * 9.0F / 16.0F, -55, 110)
        End If
    End Sub

End Module
