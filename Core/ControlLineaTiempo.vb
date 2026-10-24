Imports System.Drawing
Imports System.Windows.Forms

' Línea de tiempo dibujada a medida: la línea crece, los puntos aparecen
' y cada texto entra con un pequeño desplazamiento.
Friend Class ControlLineaTiempo
    Inherits Control

    Private ReadOnly _eventos As New List(Of EventoLineaTiempo)()
    Private _progreso As Double = 1.0

    Private Shared ReadOnly _fuenteFecha As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteTexto As New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoDetalle
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Progreso As Double
        Get
            Return _progreso
        End Get
        Set(value As Double)
            _progreso = Movimiento.Acotar(value)
            Invalidate()
        End Set
    End Property

    Public Sub Configurar(eventos As List(Of EventoLineaTiempo), ancho As Integer)
        _eventos.Clear()
        If eventos IsNot Nothing Then _eventos.AddRange(eventos)

        Width = Math.Max(ancho, 120)
        Height = CalcularAlto(ancho)
        Invalidate()
    End Sub

    Friend Function CalcularAlto(ancho As Integer) As Integer
        Dim anchoTexto As Integer = Math.Max(ancho - 160, 120)
        Dim alto As Integer = 0

        For Each evento As EventoLineaTiempo In _eventos
            Dim altoFecha As Integer = Math.Max(MedidorTexto.MedirAlto(evento.Fecha, _fuenteFecha, 128), 20)
            Dim altoDescripcion As Integer = Math.Max(MedidorTexto.MedirAlto(evento.Descripcion, _fuenteTexto, anchoTexto), 20)
            alto += Math.Max(altoFecha, altoDescripcion) + 16
        Next

        Return Math.Max(alto + 8, 30)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Tema.FondoDetalle)

        If _eventos.Count = 0 Then
            Using b As New SolidBrush(Tema.TextoSecundario)
                e.Graphics.DrawString("Sin fechas registradas.", _fuenteTexto, b, 24.0F, 6.0F)
            End Using
            Return
        End If

        Dim g As Graphics = e.Graphics
        Dim altoTotal As Integer = Math.Max(1, Height - 16)
        Dim xLinea As Integer = 7

        ' Línea base y línea de progreso.
        Using pista As New Pen(Tema.Borde, 2.0F)
            g.DrawLine(pista, xLinea, 10, xLinea, Math.Max(10, Height - 10))
        End Using

        If _progreso > 0 Then
            Dim finLinea As Integer = 10 + CInt(Math.Round((Height - 20) * _progreso))
            Using avance As New Pen(Tema.VinotintoHover, 2.0F)
                g.DrawLine(avance, xLinea, 10, xLinea, finLinea)
            End Using
        End If

        Dim y As Integer = 8
        Dim anchoTexto As Integer = Math.Max(Width - 160, 120)
        Dim xFecha As Integer = 26
        Dim xTexto As Integer = 154

        For Each evento As EventoLineaTiempo In _eventos
            Dim altoFecha As Integer = Math.Max(MedidorTexto.MedirAlto(evento.Fecha, _fuenteFecha, 128), 20)
            Dim altoDescripcion As Integer = Math.Max(MedidorTexto.MedirAlto(evento.Descripcion, _fuenteTexto, anchoTexto), 20)
            Dim altoFila As Integer = Math.Max(Math.Max(altoFecha, altoDescripcion), 20)

            Dim inicio As Double = (y - 8) / CDbl(altoTotal)
            Dim fin As Double = (y + altoFila - 8) / CDbl(altoTotal)
            Dim local As Double = Movimiento.Acotar((_progreso - inicio) / Math.Max(fin - inicio, 0.12))
            Dim suave As Double = Easing.SalidaCubica(local)
            Dim rebote As Double = Movimiento.Acotar(Easing.SalidaBack(local))
            Dim yCentro As Integer = y + Math.Min(altoFila, 22) \ 2

            Dim colorPunto As Color = Colores.Mezclar(Tema.FondoDetalle, Tema.VinotintoActivo, suave)
            Dim radio As Integer = CInt(Math.Round(3.0 + 2.0 * rebote))
            If radio > 0 Then
                Using b As New SolidBrush(colorPunto)
                    g.FillEllipse(b, xLinea - radio, yCentro - radio, radio * 2 + 1, radio * 2 + 1)
                End Using
            End If

            If suave > 0.01 Then
                Using conector As New Pen(Colores.Mezclar(Tema.FondoDetalle, Tema.Borde, suave), 1.0F)
                    g.DrawLine(conector, xLinea + 5, yCentro, xFecha - 4, yCentro)
                End Using
            End If

            Dim desplazamiento As Integer = CInt(Math.Round((1.0 - suave) * 8.0))
            Dim colorFecha As Color = Colores.Mezclar(Tema.FondoDetalle, Tema.VinotintoHover, suave)
            Dim colorTexto As Color = Colores.Mezclar(Tema.FondoDetalle, Color.FromArgb(222, 222, 226), suave)

            TextRenderer.DrawText(g, evento.Fecha, _fuenteFecha,
                New Rectangle(xFecha + desplazamiento, y, 128, altoFila), colorFecha,
                TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)

            TextRenderer.DrawText(g, evento.Descripcion, _fuenteTexto,
                New Rectangle(xTexto + desplazamiento, y, anchoTexto, altoFila), colorTexto,
                TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)

            y += altoFila + 16
        Next
    End Sub

End Class
