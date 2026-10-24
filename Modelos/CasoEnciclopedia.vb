Public Enum EstadoCaso
    Abierto
    SinResolver
    Archivado
    Condena
End Enum

Public Class CasoEnciclopedia
    Public Property Titulo As String
    Public Property Quien As String
    Public Property Como As String
    Public Property Cuando As String
    Public Property Donde As String
    Public Property Resumen As String
    Public Property Impacto As String
    Public Property Veredicto As String
    Public Property LineaTiempo As List(Of EventoLineaTiempo)
    Public Property Imagen As Image
    Public Property CreditoImagen As String
    Public Property ImagenAlias As String
    Public Property Video As VideoExpediente
    Public Property Estado As EstadoCaso = EstadoCaso.SinResolver

    Public Sub New()
        LineaTiempo = New List(Of EventoLineaTiempo)()
    End Sub
End Class

Public Class EventoLineaTiempo
    Public Property Fecha As String
    Public Property Descripcion As String
End Class
