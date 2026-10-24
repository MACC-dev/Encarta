Imports System.ComponentModel
Imports System.Windows.Forms

' Ayuda para saber si el código se está ejecutando dentro del diseñador
' de Visual Studio, de modo que las vistas se vean igual que en runtime.
Friend Module Diseno

    ''' <summary>
    ''' True cuando el proceso actual es el host del diseñador.
    ''' </summary>
    Friend ReadOnly Property EnDiseno As Boolean
        Get
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime
        End Get
    End Property

    ''' <summary>
    ''' True cuando el control está siendo mostrado por el diseñador.
    ''' </summary>
    Friend Function EsDiseno(control As Control) As Boolean
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return True
        If control IsNot Nothing Then
            Try
                If control.Site IsNot Nothing AndAlso control.Site.DesignMode Then Return True
            Catch
            End Try
        End If
        Return False
    End Function

End Module
