Imports System.Windows.Forms

' Panel con doble buffer para evitar parpadeo al reconstruir el detalle
' de un caso (se agregan y quitan muchos controles de una vez).
Public Class PanelDobleBuffer
    Inherits Panel

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
    End Sub

End Class
