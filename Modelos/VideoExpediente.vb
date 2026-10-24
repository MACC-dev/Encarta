Public Class VideoExpediente
    Public Property Id As String
    Public Property Titulo As String
    Public Property Canal As String
    Public Property Vistas As Long
    Public Property Duracion As String
    Public Property Idioma As String = "Español"
    Public Property Proveedor As String = "YouTube"

    Public ReadOnly Property Url As String
        Get
            If String.IsNullOrWhiteSpace(Id) Then Return String.Empty
            Return "https://www.youtube.com/watch?v=" & Id
        End Get
    End Property

    Public ReadOnly Property VistasTexto As String
        Get
            If Vistas >= 1000000 Then
                Return (Vistas / 1000000.0R).ToString("0.0", Globalization.CultureInfo.InvariantCulture) & " M vistas"
            End If
            If Vistas >= 1000 Then
                Return (Vistas / 1000.0R).ToString("0", Globalization.CultureInfo.InvariantCulture) & " mil vistas"
            End If
            Return Vistas.ToString("N0", Globalization.CultureInfo.InvariantCulture) & " vistas"
        End Get
    End Property

    Public ReadOnly Property Credito As String
        Get
            Return "YouTube · " & Canal & " · " & VistasTexto
        End Get
    End Property
End Class
