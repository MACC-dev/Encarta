Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Friend Class SeccionDetalle
    Public Property Nombre As String
    Public Property Y As Integer

    Public Sub New(nombre As String, y As Integer)
        Me.Nombre = nombre
        Me.Y = y
    End Sub
End Class

' Puntos de navegación vertical para las secciones del expediente.
Friend Class ControlNavegacionSecciones
    Inherits Control

    Private ReadOnly _secciones As New List(Of SeccionDetalle)()
    Private ReadOnly _tooltip As New TooltipOscuro()
    Private _activa As Integer = -1
    Private _hover As Integer = -1
    Private _progreso As Double

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoDetalle
        Width = 18
        TabStop = False
        Cursor = Cursors.Hand
        _tooltip.InitialDelay = 0
        _tooltip.ReshowDelay = 0
        _tooltip.AutoPopDelay = 4000
    End Sub

    Public Sub Configurar(secciones As List(Of SeccionDetalle))
        _secciones.Clear()
        If secciones IsNot Nothing Then _secciones.AddRange(secciones)
        Height = Math.Max(40, _secciones.Count * 28 + 16)
        _activa = If(_secciones.Count > 0, 0, -1)
        _hover = -1
        Invalidate()
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Activa As Integer
        Get
            Return _activa
        End Get
        Set(value As Integer)
            Dim nuevo As Integer = value
            If nuevo < -1 Then nuevo = -1
            If nuevo >= _secciones.Count Then nuevo = _secciones.Count - 1
            If nuevo = _activa Then Return
            _activa = nuevo
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Progreso As Double
        Get
            Return _progreso
        End Get
        Set(value As Double)
            Dim nuevo As Double = Movimiento.Acotar(value)
            If Math.Abs(nuevo - _progreso) < 0.001 Then Return
            _progreso = nuevo
            Invalidate()
        End Set
    End Property

    Public Event SeccionSeleccionada(indice As Integer)

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        If _secciones.Count = 0 Then Return

        Using borde As New Pen(Color.FromArgb(28, Tema.Borde), 1.0F)
            g.DrawLine(borde, 0, 0, 0, Height)
        End Using

        Dim xCentro As Integer = Width \ 2
        Using linea As New Pen(Color.FromArgb(45, Tema.Borde), 1.0F)
            g.DrawLine(linea, xCentro, 10, xCentro, Math.Max(10, Height - 10))
        End Using

        For i As Integer = 0 To _secciones.Count - 1
            Dim y As Integer = 10 + i * 28
            Dim esActiva As Boolean = (i = _activa)
            Dim esHover As Boolean = (i = _hover)
            Dim radio As Integer = If(esActiva, 4, If(esHover, 3, 2))
            Dim color As Color = If(esActiva, Tema.VinotintoActivo,
                                    If(esHover, Tema.VinotintoHover, Color.FromArgb(120, Tema.Borde)))

            If esActiva Then
                Using halo As New SolidBrush(Color.FromArgb(35, Tema.VinotintoActivo))
                    g.FillEllipse(halo, xCentro - 7, y - 7, 15, 15)
                End Using

                Using pista As New Pen(Color.FromArgb(45, Tema.Borde), 1.2F)
                    g.DrawArc(pista, xCentro - 10, y - 10, 20, 20, -90, 360)
                End Using
                Using avance As New Pen(Color.FromArgb(180, Tema.VinotintoActivo), 1.6F)
                    g.DrawArc(avance, xCentro - 10, y - 10, 20, 20, -90,
                              CSng(360.0 * _progreso))
                End Using
            End If

            Using b As New SolidBrush(color)
                g.FillEllipse(b, xCentro - radio, y - radio, radio * 2 + 1, radio * 2 + 1)
            End Using
        Next
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim indice As Integer = IndiceDesdeY(e.Y)
        If indice = _hover Then Return

        _hover = indice
        Invalidate()
        If indice >= 0 AndAlso indice < _secciones.Count Then
            _tooltip.SetToolTip(Me, _secciones(indice).Nombre)
        Else
            _tooltip.SetToolTip(Me, String.Empty)
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If _hover = -1 Then Return
        _hover = -1
        _tooltip.SetToolTip(Me, String.Empty)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left Then Return
        Dim indice As Integer = IndiceDesdeY(e.Y)
        If indice >= 0 AndAlso indice < _secciones.Count Then
            RaiseEvent SeccionSeleccionada(indice)
        End If
    End Sub

    Private Function IndiceDesdeY(y As Integer) As Integer
        If _secciones.Count = 0 Then Return -1
        Dim indice As Integer = (y - 10 + 14) \ 28
        If indice < 0 OrElse indice >= _secciones.Count Then Return -1
        Return indice
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _tooltip.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
