Imports System.Runtime.InteropServices
Imports System.Windows.Forms

' Oscurece las barras de desplazamiento nativas que sigan usándose
' (por ejemplo, la del ListBox de casos).
Friend Module TemaOscuro

    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Function SetWindowTheme(hwnd As IntPtr, subAplicacion As String,
                                    subIdentificadores As String) As Integer
    End Function

    Friend Sub Aplicar(control As Control)
        If control Is Nothing Then Return

        If control.IsHandleCreated Then
            AplicarHandle(control.Handle)
        Else
            AddHandler control.HandleCreated, AddressOf AlCrearHandle
        End If
    End Sub

    Private Sub AlCrearHandle(sender As Object, e As EventArgs)
        Dim control As Control = TryCast(sender, Control)
        If control Is Nothing Then Return

        RemoveHandler control.HandleCreated, AddressOf AlCrearHandle
        AplicarHandle(control.Handle)
    End Sub

    Private Sub AplicarHandle(handle As IntPtr)
        Try
            SetWindowTheme(handle, "DarkMode_Explorer", Nothing)
        Catch
            ' Sin soporte en el sistema: se conserva el aspecto nativo.
        End Try
    End Sub

End Module
