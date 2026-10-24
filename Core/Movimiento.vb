Imports System.Windows.Forms

' Duraciones y utilidades compartidas por todo el sistema de movimiento.
Friend Module Movimiento

    Friend Const Rapido As Integer = 120
    Friend Const Normal As Integer = 200
    Friend Const Lento As Integer = 320
    Friend Const Entrada As Integer = 420

    Friend Function Activo() As Boolean
        Return SystemInformation.UIEffectsEnabled
    End Function

    Friend Function Acotar(valor As Double, Optional minimo As Double = 0.0,
                           Optional maximo As Double = 1.0) As Double
        If Double.IsNaN(valor) OrElse Double.IsInfinity(valor) Then Return minimo
        Return Math.Max(minimo, Math.Min(maximo, valor))
    End Function

    Friend Function Interpolar(desde As Double, hacia As Double, progreso As Double) As Double
        Return desde + (hacia - desde) * Acotar(progreso)
    End Function

    ' Progreso local de un elemento dentro de una animación escalonada.
    Friend Function Escalonado(progresoGlobal As Double, retardoMs As Integer,
                               duracionMs As Integer, totalMs As Integer) As Double
        Dim t As Double = (progresoGlobal * totalMs - retardoMs) / Math.Max(duracionMs, 1)
        Return Acotar(t)
    End Function

End Module
