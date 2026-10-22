Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Friend Module Iconos

    Public Enum EstadoIcono
        Inactivo
        Activo
    End Enum

    ' Colores del tema
    Private ReadOnly colorInactivo As Color = Color.FromArgb(154, 154, 163)
    Private ReadOnly colorActivo As Color = Color.FromArgb(155, 0, 32)

    ' Cache de resultado por tipo de icono y estado
    Private _cache As New Dictionary(Of String, Image)()
    ' Cache de las imagenes de origen cargadas desde los recursos
    Private _origenes As New Dictionary(Of String, Image)()

    Friend Function ObtenerIconoUsuario(estado As EstadoIcono) As Image
        Return ObtenerIcono("usuario", "icon-usuario", estado, AddressOf DibujarUsuario)
    End Function

    Friend Function ObtenerIconoContrasena(estado As EstadoIcono) As Image
        Return ObtenerIcono("contrasena", "icon-contrasena", estado, AddressOf DibujarCandado)
    End Function

    Private Function ObtenerIcono(clave As String, nombreRecurso As String, estado As EstadoIcono,
                                  dibujar As Func(Of Color, Image)) As Image
        Dim key As String = clave & "|" & estado.ToString()
        If _cache.ContainsKey(key) Then Return _cache(key)

        Dim color As Color = If(estado = EstadoIcono.Activo, colorActivo, colorInactivo)
        Dim origen As Image = Nothing
        If Not _origenes.ContainsKey(clave) Then
            origen = CargarDesdeRecursos(nombreRecurso)
            If origen IsNot Nothing Then _origenes(clave) = origen
        Else
            origen = _origenes(clave)
        End If

        Dim resultado As Image
        If origen IsNot Nothing Then
            resultado = Colorear(origen, color)
        Else
            resultado = dibujar(color)
        End If

        _cache(key) = resultado
        Return resultado
    End Function

    ' Busca el PNG embebido por nombre (contiene la clave indicada).
    ' UtilidadesImagen devuelve una copia independiente y maneja los errores.
    Private Function CargarDesdeRecursos(busqueda As String) As Image
        Return UtilidadesImagen.CargarRecurso(busqueda)
    End Function

    ' Recolorea una imagen conservando la transparencia (alfa).
    Private Function Colorear(img As Image, color As Color) As Image
        Dim ancho As Integer = img.Width
        Dim alto As Integer = img.Height
        Dim bmp As New Bitmap(ancho, alto, PixelFormat.Format32bppArgb)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(img, 0, 0, ancho, alto)
        End Using

        Dim datos As BitmapData = bmp.LockBits(New Rectangle(0, 0, ancho, alto),
                                               ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb)
        Try
            Dim tamano As Integer = datos.Stride * alto
            Dim buffer(tamano - 1) As Byte
            Marshal.Copy(datos.Scan0, buffer, 0, tamano)

            For y As Integer = 0 To alto - 1
                For x As Integer = 0 To ancho - 1
                    Dim i As Integer = y * datos.Stride + x * 4
                    Dim a As Byte = buffer(i + 3)
                    If a > 0 Then
                        buffer(i) = color.B
                        buffer(i + 1) = color.G
                        buffer(i + 2) = color.R
                        buffer(i + 3) = a
                    End If
                Next
            Next

            Marshal.Copy(buffer, 0, datos.Scan0, tamano)
        Finally
            bmp.UnlockBits(datos)
        End Try
        Return bmp
    End Function

    ' Iconos de respaldo dibujados en tiempo de ejecucion (silueta de usuario / candado)
    Private Function DibujarUsuario(color As Color) As Image
        Dim bmp As New Bitmap(32, 32, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using b As New SolidBrush(color)
                ' Cabeza
                g.FillEllipse(b, 8, 3, 16, 16)
                ' Hombros (semicirculo)
                g.FillEllipse(b, 3, 18, 26, 16)
            End Using
        End Using
        Return bmp
    End Function

    Private Function DibujarCandado(color As Color) As Image
        Dim bmp As New Bitmap(32, 32, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias

            ' Grillete (arco)
            Using lapiz As New Pen(color, 3.0F)
                g.DrawArc(lapiz, 7, 5, 18, 18, 180.0F, 180.0F)
            End Using

            ' Cuerpo del candado con esquinas superiores redondeadas
            Using b As New SolidBrush(color)
                g.FillEllipse(b, 7, 15, 18, 8)
                g.FillRectangle(b, 7, 19, 18, 10)
            End Using

            ' Ojo de la llave (se perfora dejando alfa 0)
            Using transparente As New SolidBrush(Color.FromArgb(0, 0, 0, 0))
                g.CompositingMode = CompositingMode.SourceCopy
                g.FillEllipse(transparente, 13, 20, 6, 9)
                g.CompositingMode = CompositingMode.SourceOver
            End Using
        End Using
        Return bmp
    End Function

End Module