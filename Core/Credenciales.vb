Friend Module Credenciales
    ' Credenciales de ejemplo. Cambiar aquí.
    Friend Const Usuario As String = "admin"
    Friend Const Contrasena As String = "1234"

    Friend Function Validar(usuario As String, contrasena As String) As Boolean
        Return String.Equals(usuario, Usuario, StringComparison.Ordinal) AndAlso
               String.Equals(contrasena, Contrasena, StringComparison.Ordinal)
    End Function
End Module