Friend Module Credenciales
    ' Credenciales de ejemplo. Cambiar aquí.
    Friend Const UsuarioEsperado As String = "admin"
    Friend Const ContrasenaEsperada As String = "1234"

    Friend Function Validar(usuario As String, contrasena As String) As Boolean
        ' VB no distingue mayúsculas de minúsculas: los nombres de los
        ' parámetros no deben coincidir con los de las constantes.
        Return String.Equals(usuario, UsuarioEsperado, StringComparison.Ordinal) AndAlso
               String.Equals(contrasena, ContrasenaEsperada, StringComparison.Ordinal)
    End Function
End Module
