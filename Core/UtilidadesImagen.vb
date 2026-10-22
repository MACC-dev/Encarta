Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO
Imports System.Reflection

Friend Module UtilidadesImagen

    ' Carga una imagen embebida en el ensamblado buscando su nombre (ej. "background").
    ' Devuelve una copia independiente del stream para poder cerrarlo sin romper la imagen.
    Friend Function CargarRecurso(busqueda As String) As Image
        If String.IsNullOrWhiteSpace(busqueda) Then Return Nothing

        Try
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            For Each nombre As String In asm.GetManifestResourceNames()
                If nombre.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    Using s As Stream = asm.GetManifestResourceStream(nombre)
                        If s IsNot Nothing Then
                            Using original As Image = Image.FromStream(s)
                                Return New Bitmap(original)
                            End Using
                        End If
                    End Using
                End If
            Next
        Catch
            ' Un recurso ausente o dañado no debe cerrar la aplicación.
        End Try

        Return Nothing
    End Function

    ' Busca la imagen de referencia de un caso en los recursos embebidos
    ' (Resources\Casos\caso-<alias>.jpg). Si no existe, devuelve Nothing.
    Friend Function CargarImagenCaso(aliasImagen As String) As Image
        If String.IsNullOrWhiteSpace(aliasImagen) Then Return Nothing
        Dim clave As String = aliasImagen.ToLowerInvariant().Replace(" ", "-")
        Return CargarRecurso("caso-" & clave & ".")
    End Function

    ' Genera una imagen placeholder en runtime con los colores del tema oscuro.
    ' El título se ajusta en varias líneas y reduce su tamaño si es necesario.
    Friend Function CrearPlaceholder(titulo As String, ancho As Integer, alto As Integer) As Image
        If String.IsNullOrWhiteSpace(titulo) Then titulo = "Caso sin título"

        Dim bmp As New Bitmap(Math.Max(ancho, 100), Math.Max(alto, 100))
        Dim anchoReal As Integer = bmp.Width
        Dim altoReal As Integer = bmp.Height

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit

            ' Fondo oscuro con degradado vinotinto
            Using fondo As New LinearGradientBrush(
                New Rectangle(0, 0, anchoReal, altoReal),
                Color.FromArgb(28, 28, 33),
                Color.FromArgb(11, 11, 13),
                LinearGradientMode.ForwardDiagonal)
                g.FillRectangle(fondo, 0, 0, anchoReal, altoReal)
            End Using

            ' Banda vinotinto inferior
            Using banda As New SolidBrush(Color.FromArgb(110, 0, 21))
                g.FillRectangle(banda, 0, altoReal - 56, anchoReal, 56)
            End Using

            ' Línea decorativa
            Using lapiz As New Pen(Color.FromArgb(155, 0, 32), 3.0F)
                g.DrawLine(lapiz, 24, 24, Math.Min(160, anchoReal - 24), 24)
            End Using

            ' Título ajustado al área disponible
            Dim areaTitulo As New RectangleF(
                24.0F,
                80.0F,
                Math.Max(anchoReal - 48.0F, 100.0F),
                Math.Max(altoReal - 190.0F, 80.0F))

            Dim tamanoFuente As Single = 26.0F
            Dim fuente As New Font("Segoe UI", tamanoFuente, FontStyle.Bold, GraphicsUnit.Point)

            Using formato As New StringFormat()
                formato.Alignment = StringAlignment.Near
                formato.LineAlignment = StringAlignment.Near
                formato.Trimming = StringTrimming.EllipsisWord
                formato.FormatFlags = StringFormatFlags.LineLimit

                Do While tamanoFuente > 14.0F
                    Dim medido As SizeF = g.MeasureString(titulo, fuente, areaTitulo.Size, formato)
                    If medido.Height <= areaTitulo.Height Then Exit Do

                    fuente.Dispose()
                    tamanoFuente -= 2.0F
                    fuente = New Font("Segoe UI", tamanoFuente, FontStyle.Bold, GraphicsUnit.Point)
                Loop

                Using fuente
                    Using pincel As New SolidBrush(Color.FromArgb(237, 237, 240))
                        g.DrawString(titulo, fuente, pincel, areaTitulo, formato)
                    End Using
                End Using
            End Using

            ' Texto de referencia
            Using fuentePie As New Font("Segoe UI", 10.0F, FontStyle.Italic, GraphicsUnit.Point)
                Using pincel As New SolidBrush(Color.FromArgb(154, 154, 163))
                    g.DrawString("Imagen no disponible", fuentePie, pincel, 24.0F, CSng(altoReal - 40))
                End Using
            End Using
        End Using

        Return bmp
    End Function

End Module
