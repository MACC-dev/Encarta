Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Panel con desplazamiento propio: barra oscura dibujada a mano,
' rueda suave, arrastre del thumb y scroll programático animado.
Public Class PanelScrollAnimado
    Inherits Panel
    Implements IMessageFilter

    Private Const AnchoBarra As Integer = 10
    Private Const MargenBarra As Integer = 2

    Private ReadOnly _contenido As New Panel()
    Private ReadOnly _animScroll As New Animador()
    Private ReadOnly _animBarra As New Animador()
    Private ReadOnly _temporizadorBarra As New Timer()

    Private _desplazamiento As Double
    Private _maxScroll As Double
    Private _scrollDesde As Double
    Private _scrollHacia As Double
    Private _progresoBarra As Double = 0.45
    Private _barraDesde As Double
    Private _barraHacia As Double
    Private _arrastrando As Boolean
    Private _arrastreInicioY As Integer
    Private _arrastreInicioScroll As Double
    Private _filtroRegistrado As Boolean
    Private _disposed As Boolean

    Public Event DesplazamientoCambiado(desplazamiento As Integer, maximo As Integer)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable, True)
        DoubleBuffered = True
        BackColor = Tema.FondoDetalle
        AutoScroll = False
        TabStop = True

        _contenido.BackColor = Tema.FondoDetalle
        _contenido.Location = New Point(0, 0)
        Controls.Add(_contenido)

        _temporizadorBarra.Interval = 1100
        AddHandler _temporizadorBarra.Tick, AddressOf AlOcultarBarra
        AddHandler _animScroll.Frame, AddressOf AlFrameScroll
        AddHandler _animBarra.Frame, AddressOf AlFrameBarra
    End Sub

    <System.ComponentModel.Browsable(False)>
    Public ReadOnly Property Contenido As Panel
        Get
            Return _contenido
        End Get
    End Property

    <System.ComponentModel.Browsable(False)>
    Public ReadOnly Property Desplazamiento As Integer
        Get
            Return CInt(Math.Round(_desplazamiento))
        End Get
    End Property

    <System.ComponentModel.Browsable(False)>
    Public ReadOnly Property AnchoBarraReservado As Integer
        Get
            Return AnchoBarra + 4
        End Get
    End Property

    Public Sub ActualizarContenido()
        If _disposed Then Return

        Dim altoMax As Integer = 0
        For Each control As Control In _contenido.Controls
            If control Is Nothing OrElse control.IsDisposed Then Continue For
            altoMax = Math.Max(altoMax, control.Bottom)
        Next

        Dim altoContenido As Integer = Math.Max(altoMax + Padding.Bottom, ClientSize.Height)
        _contenido.SuspendLayout()
        Try
            _contenido.Width = Math.Max(1, ClientSize.Width - AnchoBarra)
            _contenido.Height = altoContenido
        Finally
            _contenido.ResumeLayout(False)
        End Try

        _maxScroll = Math.Max(0, altoContenido - ClientSize.Height)
        _desplazamiento = Math.Max(0, Math.Min(_desplazamiento, _maxScroll))
        AplicarScroll()
        Invalidate()
    End Sub

    Public Sub DesplazarA(valor As Double, Optional animar As Boolean = True)
        Dim destino As Double = Math.Max(0, Math.Min(_maxScroll, valor))
        _animScroll.Detener()

        If Not animar OrElse Not SystemInformation.UIEffectsEnabled OrElse Diseno.EnDiseno OrElse
           Math.Abs(destino - _desplazamiento) < 0.5 Then
            _desplazamiento = destino
            AplicarScroll()
            MostrarBarra()
            Return
        End If

        _scrollDesde = _desplazamiento
        _scrollHacia = destino
        Dim duracion As Integer = Math.Min(260, Math.Max(120, CInt(Math.Abs(destino - _scrollDesde) / 2.5)))
        _animScroll.Iniciar(duracion, 0, AddressOf Easing.SalidaCubica)
        MostrarBarra()
    End Sub

    Private Sub AplicarScroll()
        If _contenido Is Nothing Then Return
        _contenido.Location = New Point(0, -CInt(Math.Round(_desplazamiento)))
        Invalidate(New Rectangle(Math.Max(0, ClientSize.Width - AnchoBarraReservado), 0,
                                 AnchoBarraReservado, ClientSize.Height))
        RaiseEvent DesplazamientoCambiado(CInt(Math.Round(_desplazamiento)),
                                          CInt(Math.Round(_maxScroll)))
    End Sub

    Private Sub AlFrameScroll(progreso As Double)
        _desplazamiento = _scrollDesde + (_scrollHacia - _scrollDesde) * progreso
        AplicarScroll()
    End Sub

    Private Sub MostrarBarra()
        _temporizadorBarra.Stop()
        _temporizadorBarra.Start()
        AnimarBarra(1.0, 140)
    End Sub

    Private Sub AnimarBarra(hacia As Double, duracion As Integer)
        If Not SystemInformation.UIEffectsEnabled OrElse Diseno.EnDiseno Then
            _progresoBarra = hacia
            Invalidate()
            Return
        End If

        If Math.Abs(hacia - _progresoBarra) < 0.01 Then Return
        _barraDesde = _progresoBarra
        _barraHacia = hacia
        _animBarra.Iniciar(duracion, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameBarra(progreso As Double)
        _progresoBarra = _barraDesde + (_barraHacia - _barraDesde) * progreso
        Invalidate(New Rectangle(Math.Max(0, ClientSize.Width - AnchoBarraReservado), 0,
                                 AnchoBarraReservado, ClientSize.Height))
    End Sub

    Private Sub AlOcultarBarra(sender As Object, e As EventArgs)
        _temporizadorBarra.Stop()
        If _arrastrando Then Return
        AnimarBarra(0.45, 300)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Diseno.EnDiseno Then Return
        If Not _filtroRegistrado Then
            Application.AddMessageFilter(Me)
            _filtroRegistrado = True
        End If
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        If _filtroRegistrado Then
            Application.RemoveMessageFilter(Me)
            _filtroRegistrado = False
        End If
        MyBase.OnHandleDestroyed(e)
    End Sub

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg <> &H20A Then Return False ' WM_MOUSEWHEEL
        If _disposed OrElse Not Me.Visible OrElse Not Me.IsHandleCreated Then Return False
        If _maxScroll <= 0 Then Return False
        If Not Me.RectangleToScreen(Me.ClientRectangle).Contains(Cursor.Position) Then Return False

        Dim delta As Integer = CInt((m.WParam.ToInt64() >> 16) And &HFFFF)
        If delta > 32767 Then delta -= 65536
        DesplazarA(_desplazamiento - delta, animar:=True)
        Return True
    End Function

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        If _maxScroll <= 0 Then Return
        DesplazarA(_desplazamiento - e.Delta, animar:=True)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        MostrarBarra()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If Not _arrastrando Then
            _temporizadorBarra.Stop()
            _temporizadorBarra.Start()
        End If
        Cursor = Cursors.Default
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        MostrarBarra()

        If _arrastrando Then
            Dim thumb As Rectangle = ObtenerRectanguloThumb()
            Dim pista As Integer = Math.Max(1, ClientSize.Height - 8)
            Dim recorrido As Integer = Math.Max(1, pista - thumb.Height)
            Dim deltaY As Integer = e.Y - _arrastreInicioY
            Dim nuevo As Double = _arrastreInicioScroll + deltaY * (_maxScroll / recorrido)
            _desplazamiento = Math.Max(0, Math.Min(_maxScroll, nuevo))
            AplicarScroll()
            Invalidate()
            Return
        End If

        If _maxScroll > 0 AndAlso e.X >= ClientSize.Width - AnchoBarraReservado Then
            Dim thumb As Rectangle = ObtenerRectanguloThumb()
            Cursor = If(thumb.Contains(e.Location), Cursors.SizeNS, Cursors.Hand)
        Else
            Cursor = Cursors.Default
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Focus()
        If e.Button <> MouseButtons.Left OrElse _maxScroll <= 0 Then Return
        If e.X < ClientSize.Width - AnchoBarraReservado Then Return

        Dim thumb As Rectangle = ObtenerRectanguloThumb()
        If thumb.Contains(e.Location) Then
            _arrastrando = True
            _arrastreInicioY = e.Y
            _arrastreInicioScroll = _desplazamiento
            Capture = True
            MostrarBarra()
        Else
            Dim direccion As Integer = If(e.Y < thumb.Top, -1, 1)
            DesplazarA(_desplazamiento + direccion * ClientSize.Height * 0.8, animar:=True)
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If e.Button <> MouseButtons.Left Then Return
        _arrastrando = False
        Capture = False
        MostrarBarra()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        Select Case e.KeyCode
            Case Keys.PageDown
                DesplazarA(_desplazamiento + ClientSize.Height * 0.85)
                e.Handled = True
            Case Keys.PageUp
                DesplazarA(_desplazamiento - ClientSize.Height * 0.85)
                e.Handled = True
            Case Keys.Home
                DesplazarA(0)
                e.Handled = True
            Case Keys.End
                DesplazarA(_maxScroll)
                e.Handled = True
        End Select
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If _contenido Is Nothing Then Return
        ActualizarContenido()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Me.BackColor)
        If _maxScroll <= 0 Then Return

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim xPista As Integer = ClientSize.Width - AnchoBarra + MargenBarra + (AnchoBarra - MargenBarra * 2) \ 2
        Using pista As New Pen(Color.FromArgb(30, Tema.Borde), 2.0F)
            g.DrawLine(pista, xPista, 6, xPista, Math.Max(6, ClientSize.Height - 6))
        End Using

        Dim thumb As Rectangle = ObtenerRectanguloThumb()
        If thumb.Width <= 0 OrElse thumb.Height <= 0 Then Return

        Dim colorThumb As Color = Colores.Mezclar(Tema.Borde, Tema.VinotintoHover, _progresoBarra)
        Using ruta As GraphicsPath = CrearRutaRedondeada(thumb, thumb.Width \ 2)
            Using b As New SolidBrush(colorThumb)
                g.FillPath(b, ruta)
            End Using
        End Using
    End Sub

    Private Function ObtenerRectanguloThumb() As Rectangle
        If _maxScroll <= 0 OrElse ClientSize.Height <= 0 Then Return Rectangle.Empty

        Dim altoPista As Integer = Math.Max(1, ClientSize.Height - 8)
        Dim altoThumb As Integer = CInt(Math.Round(altoPista * (ClientSize.Height / Math.Max(1.0, _contenido.Height))))
        altoThumb = Math.Max(28, Math.Min(altoPista, altoThumb))
        Dim recorrido As Integer = Math.Max(1, altoPista - altoThumb)
        Dim proporcion As Double = _desplazamiento / Math.Max(1.0, _maxScroll)
        Dim y As Integer = 4 + CInt(Math.Round(recorrido * proporcion))

        Dim x As Integer = ClientSize.Width - AnchoBarra + 2
        Return New Rectangle(x, y, Math.Max(1, AnchoBarra - 4), altoThumb)
    End Function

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
            If _filtroRegistrado Then
                Application.RemoveMessageFilter(Me)
                _filtroRegistrado = False
            End If
            _temporizadorBarra.Stop()
            _temporizadorBarra.Dispose()
            _animScroll.Dispose()
            _animBarra.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
