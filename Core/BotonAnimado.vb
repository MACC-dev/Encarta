Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Botón dibujado a mano con transiciones de color, barra de acento,
' chevron, foco visible y entrada escalonada.
Public Class BotonAnimado
    Inherits Button

    Private ReadOnly _animColor As New Animador()
    Private ReadOnly _animHover As New Animador()
    Private ReadOnly _animEntrada As New Animador()
    Private ReadOnly _animFoco As New Animador()

    Private _colorBase As Color = Tema.Vinotinto
    Private _colorHover As Color = Tema.VinotintoHover
    Private _colorPresionado As Color = Tema.VinotintoActivo
    Private _colorActual As Color = Tema.Vinotinto
    Private _colorDesde As Color = Tema.Vinotinto
    Private _colorHacia As Color = Tema.Vinotinto
    Private _colorTextoDesde As Color = Tema.TextoPrincipal

    Private _progresoHover As Double = 0.0
    Private _progresoEntrada As Double = 1.0
    Private _progresoFoco As Double = 0.0
    Private _hoverDesde As Double
    Private _hoverHacia As Double
    Private _focoDesde As Double
    Private _focoHacia As Double
    Private _sobre As Boolean
    Private _presionado As Boolean
    Private _disposed As Boolean

    <System.ComponentModel.DefaultValue(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property MostrarChevron As Boolean = False

    <System.ComponentModel.DefaultValue(6)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property DesplazamientoHover As Integer = 6

    <System.ComponentModel.DefaultValue(0)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property RadioEsquina As Integer = 0

    <System.ComponentModel.DefaultValue(IconoLinea.Ninguno)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property Icono As IconoLinea = IconoLinea.Ninguno

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)

        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        UseVisualStyleBackColor = False
        Cursor = Cursors.Hand
        BackColor = Tema.Vinotinto
        ForeColor = Tema.TextoPrincipal

        AddHandler _animColor.Frame, AddressOf AlFrameColor
        AddHandler _animHover.Frame, AddressOf AlFrameHover
        AddHandler _animEntrada.Frame, AddressOf AlFrameEntrada
        AddHandler _animFoco.Frame, AddressOf AlFrameFoco
    End Sub

    Public Sub Configurar(colorBase As Color, colorHover As Color, colorPresionado As Color)
        _colorBase = colorBase
        _colorHover = colorHover
        _colorPresionado = colorPresionado
        _colorActual = colorBase
        _colorDesde = colorBase
        _colorHacia = colorBase
        Invalidate()
    End Sub

    ' Aparición desde un color inicial. El texto también emerge desde el fondo.
    Public Sub Entrar(desde As Color, Optional retardo As Integer = 0)
        If _disposed Then Return

        _colorActual = desde
        _colorDesde = desde
        _colorHacia = _colorBase
        _colorTextoDesde = desde
        _progresoEntrada = 0.0

        If Diseno.EsDiseno(Me) Then
            _colorActual = _colorBase
            _progresoEntrada = 1.0
            Invalidate()
            Return
        End If

        If Not SystemInformation.UIEffectsEnabled Then
            _colorActual = _colorBase
            _progresoEntrada = 1.0
            Invalidate()
            Return
        End If

        _animColor.Iniciar(300, retardo, AddressOf Easing.SalidaCubica)
        _animEntrada.Iniciar(300, retardo, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AnimarHacia(color As Color, duracion As Integer)
        If _disposed Then Return

        If Not SystemInformation.UIEffectsEnabled Then
            _colorActual = color
            _colorDesde = color
            _colorHacia = color
            Invalidate()
            Return
        End If

        _colorDesde = _colorActual
        _colorHacia = color
        _animColor.Iniciar(duracion, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AnimarHover(hacia As Double, duracion As Integer)
        If _disposed Then Return

        If Not SystemInformation.UIEffectsEnabled Then
            _progresoHover = hacia
            Invalidate()
            Return
        End If

        _hoverDesde = _progresoHover
        _hoverHacia = hacia
        _animHover.Iniciar(duracion, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AnimarFoco(hacia As Double)
        If _disposed Then Return
        _focoDesde = _progresoFoco
        _focoHacia = hacia
        If Not SystemInformation.UIEffectsEnabled Then
            _progresoFoco = hacia
            Invalidate()
            Return
        End If
        _animFoco.Iniciar(140, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameColor(progreso As Double)
        _colorActual = Colores.Mezclar(_colorDesde, _colorHacia, progreso)
        Invalidate()
    End Sub

    Private Sub AlFrameHover(progreso As Double)
        _progresoHover = _hoverDesde + (_hoverHacia - _hoverDesde) * progreso
        Invalidate()
    End Sub

    Private Sub AlFrameEntrada(progreso As Double)
        _progresoEntrada = progreso
        Invalidate()
    End Sub

    Private Sub AlFrameFoco(progreso As Double)
        _progresoFoco = _focoDesde + (_focoHacia - _focoDesde) * progreso
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        If _disposed Then Return
        _sobre = True
        AnimarHover(1.0, 120)
        AnimarHacia(_colorHover, 120)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If _disposed Then Return
        _sobre = False
        AnimarHover(0.0, 160)
        If Not _presionado Then AnimarHacia(_colorBase, 160)
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _disposed OrElse e.Button <> MouseButtons.Left Then Return
        _presionado = True
        AnimarHacia(_colorPresionado, 80)
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If _disposed OrElse e.Button <> MouseButtons.Left Then Return
        _presionado = False
        AnimarHacia(If(_sobre, _colorHover, _colorBase), 140)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        AnimarFoco(1.0)
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        AnimarFoco(0.0)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        If Not Enabled Then
            _presionado = False
            _sobre = False
            _progresoHover = 0.0
        End If
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        ' El fondo se dibuja completo en OnPaint.
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If _disposed Then Return

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim colorFondo As Color = If(Enabled, _colorActual, Tema.FondoPanel)
        If RadioEsquina > 0 Then
            Using ruta As GraphicsPath = CrearRutaRedondeada(ClientRectangle, RadioEsquina)
                Using b As New SolidBrush(colorFondo)
                    g.FillPath(b, ruta)
                End Using
            End Using
        Else
            Using b As New SolidBrush(colorFondo)
                g.FillRectangle(b, ClientRectangle)
            End Using
        End If

        ' Línea superior tenue para dar volumen.
        Using lapiz As New Pen(Tema.BlancoTenue, 1.0F)
            g.DrawLine(lapiz, 0, 0, Width, 0)
        End Using

        ' Barra de acento en hover.
        Dim anchoBarra As Integer = CInt(Math.Round(3.0 * Movimiento.Acotar(_progresoHover)))
        If anchoBarra > 0 Then
            Using b As New SolidBrush(Color.FromArgb(CInt(190 * _progresoHover), 255, 255, 255))
                g.FillRectangle(b, 0, 0, anchoBarra, Height)
            End Using
        End If

        Dim colorTexto As Color
        If Not Enabled Then
            colorTexto = Tema.TextoTenue
        Else
            colorTexto = Colores.Mezclar(_colorTextoDesde, ForeColor, Movimiento.Acotar(_progresoEntrada))
        End If

        Dim tieneIcono As Boolean = Icono <> IconoLinea.Ninguno
        If tieneIcono Then
            Dim tamanoIcono As Integer = If(Width < 160, 14, 16)
            Dim xIcono As Integer = If(Width < 160, 12, 18)
            IconosLinea.Dibujar(g, New Rectangle(xIcono, (Height - tamanoIcono) \ 2,
                                                tamanoIcono, tamanoIcono),
                                Icono, colorTexto, 1.5F)
        End If

        Dim desplazamiento As Integer = CInt(Math.Round((1.0 - _progresoEntrada) * 14.0 +
                                                       _progresoHover * DesplazamientoHover))
        Dim desplazamientoY As Integer = If(_presionado, 1, 0)
        Dim ajusteIcono As Integer = If(tieneIcono, If(Width < 160, 6, 9), 0)
        Dim anchoTexto As Integer = Math.Max(0, Width - If(MostrarChevron, 22, 0) - ajusteIcono)
        Dim rectTexto As New Rectangle(desplazamiento + ajusteIcono, desplazamientoY,
                                       anchoTexto, Height)

        TextRenderer.DrawText(g, Text, Font, rectTexto, colorTexto,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)

        ' Destello diagonal muy tenue durante la transición de hover.
        If _progresoHover > 0.02 AndAlso _progresoHover < 0.98 Then
            Dim centro As Integer = CInt(-Width + Width * 2.0 * _progresoHover)
            Dim alfa As Integer = CInt(18 * Math.Sin(_progresoHover * Math.PI))
            If alfa > 0 Then
                Using b As New SolidBrush(Color.FromArgb(alfa, 255, 255, 255))
                    g.FillPolygon(b, {New Point(centro, 0), New Point(centro + 42, 0),
                                      New Point(centro + 8, Height), New Point(centro - 34, Height)})
                End Using
            End If
        End If

        If MostrarChevron AndAlso _progresoHover > 0.01 Then
            Dim alfa As Integer = CInt(210 * _progresoHover)
            Dim x As Integer = Width - 21 + CInt(Math.Round((1.0 - _progresoHover) * 5.0))
            Dim y As Integer = Height \ 2
            Using lapiz As New Pen(Color.FromArgb(alfa, colorTexto), 2.0F)
                lapiz.StartCap = LineCap.Round
                lapiz.EndCap = LineCap.Round
                g.DrawLines(lapiz, {New Point(x, y - 4), New Point(x + 5, y), New Point(x, y + 4)})
            End Using
        End If

        If _progresoFoco > 0.01 Then
            Using lapiz As New Pen(Color.FromArgb(CInt(170 * _progresoFoco), 255, 255, 255), 1.0F)
                If RadioEsquina > 0 Then
                    Using ruta As GraphicsPath = CrearRutaRedondeada(
                        New Rectangle(2, 2, Math.Max(0, Width - 5), Math.Max(0, Height - 5)),
                        Math.Max(0, RadioEsquina - 1))
                        g.DrawPath(lapiz, ruta)
                    End Using
                Else
                    g.DrawRectangle(lapiz, 2, 2, Math.Max(0, Width - 5), Math.Max(0, Height - 5))
                End If
            End Using
        End If
    End Sub

    Private Function CrearRutaRedondeada(rect As Rectangle, radio As Integer) As GraphicsPath
        Dim ruta As New GraphicsPath()
        Dim r As Integer = Math.Max(0, Math.Min(radio, Math.Min(rect.Width, rect.Height) \ 2))
        If r <= 0 Then
            ruta.AddRectangle(rect)
            Return ruta
        End If

        Dim d As Integer = r * 2
        ruta.AddArc(rect.X, rect.Y, d, d, 180, 90)
        ruta.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        ruta.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        ruta.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        ruta.CloseFigure()
        Return ruta
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso Not _disposed Then
            _disposed = True
            _animColor.Dispose()
            _animHover.Dispose()
            _animEntrada.Dispose()
            _animFoco.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
