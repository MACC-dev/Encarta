Imports System.Drawing
Imports System.Runtime.InteropServices

' Integra la barra de título de Windows con el tema oscuro de la aplicación.
Friend Module BarraTituloOscura

    Private Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20
    Private Const DWMWA_USE_IMMERSIVE_DARK_MODE_OLD As Integer = 19
    Private Const DWMWA_BORDER_COLOR As Integer = 34
    Private Const DWMWA_CAPTION_COLOR As Integer = 35
    Private Const DWMWA_TEXT_COLOR As Integer = 36

    <DllImport("dwmapi.dll", CharSet:=CharSet.Unicode)>
    Private Function DwmSetWindowAttribute(hwnd As IntPtr, atributo As Integer,
                                           ByRef valor As Integer, tamano As Integer) As Integer
    End Function

    Friend Sub Aplicar(form As Form)
        If form Is Nothing OrElse Not form.IsHandleCreated Then Return

        Try
            Dim activo As Integer = 1
            Dim resultado As Integer = DwmSetWindowAttribute(form.Handle,
                DWMWA_USE_IMMERSIVE_DARK_MODE, activo, 4)
            If resultado <> 0 Then
                DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, activo, 4)
            End If

            Dim colorFondo As Integer = ColorRef(Tema.FondoPrincipal)
            DwmSetWindowAttribute(form.Handle, DWMWA_CAPTION_COLOR, colorFondo, 4)

            Dim colorTexto As Integer = ColorRef(Tema.TextoPrincipal)
            DwmSetWindowAttribute(form.Handle, DWMWA_TEXT_COLOR, colorTexto, 4)

            Dim colorBorde As Integer = ColorRef(Tema.Borde)
            DwmSetWindowAttribute(form.Handle, DWMWA_BORDER_COLOR, colorBorde, 4)
        Catch
            ' En versiones de Windows sin soporte simplemente se conserva la barra nativa.
        End Try
    End Sub

    Private Function ColorRef(color As Color) As Integer
        Return CInt(color.R) Or (CInt(color.G) << 8) Or (CInt(color.B) << 16)
    End Function

End Module
