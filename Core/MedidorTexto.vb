Imports System.Drawing
Imports System.Windows.Forms

' Utilidades para medir texto con el mismo motor que usan los controles Label
' (GDI / TextRenderer), evitando que las alturas calculadas queden cortas.
Friend Module MedidorTexto

    ''' <summary>
    ''' Devuelve el alto necesario para mostrar el texto completo en el ancho indicado.
    ''' </summary>
    Friend Function MedirAlto(texto As String, fuente As Font, ancho As Integer) As Integer
        If String.IsNullOrEmpty(texto) Then Return 0

        Dim anchoSeguro As Integer = Math.Max(ancho, 1)
        Dim tamano As Size = TextRenderer.MeasureText(
            texto,
            fuente,
            New Size(anchoSeguro, Integer.MaxValue),
            TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl)

        Return tamano.Height
    End Function

End Module
