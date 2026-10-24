Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Control de audio reutilizable: botón de altavoz que abre un popup
' vertical con el slider de volumen.
Public Class ControlAudio
    Inherits UserControl

    Private ReadOnly _btn As New BotonAnimado()
    Private ReadOnly _slider As New ControlVolumen()
    Private ReadOnly _popupPanel As New Panel()
    Private ReadOnly _host As ToolStripControlHost
    Private ReadOnly _drop As New ToolStripDropDown()
    Private ReadOnly _tooltip As New TooltipOscuro()
    Private ReadOnly _eqTimer As New Timer() With {.Interval = 130}
    Private _eqFase As Integer
    Private _ultimoCierre As DateTime

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Color.Transparent
        Size = New Size(44, 30)

        _btn.Size = New Size(32, 30)
        _btn.Text = String.Empty
        _btn.MostrarChevron = False
        _btn.Icono = IconoLinea.Altavoz
        _btn.Configurar(Tema.Borde, Tema.VinotintoHover, Tema.Vinotinto)
        AddHandler _btn.Click, AddressOf AlPulsarBoton

        _slider.Dock = DockStyle.Fill
        _slider.BackColor = Tema.FondoPanel
        AddHandler _slider.VolumenCambiado, AddressOf AlCambiarVolumen

        _popupPanel.BackColor = Tema.FondoPanel
        _popupPanel.Padding = New Padding(8, 8, 8, 8)
        _popupPanel.Size = New Size(188, 46)
        _popupPanel.MinimumSize = New Size(188, 46)
        _popupPanel.MaximumSize = New Size(188, 46)
        _popupPanel.Controls.Add(_slider)
        AddHandler _popupPanel.Paint, AddressOf AlPintarPopup

        _host = New ToolStripControlHost(_popupPanel)
        _host.AutoSize = False
        _host.Size = New Size(188, 46)
        _host.Margin = Padding.Empty
        _host.Padding = Padding.Empty

        _drop.AutoSize = False
        _drop.Size = New Size(190, 48)
        _drop.Padding = Padding.Empty
        _drop.BackColor = Tema.FondoPanel
        _drop.DropShadowEnabled = True
        _drop.Items.Add(_host)
        AddHandler _drop.Closed, AddressOf AlCerrarPopup
        AddHandler _drop.KeyDown, AddressOf AlTeclaPopup

        Controls.Add(_btn)
        AddHandler AudioEncarta.EstadoAudioCambiado, AddressOf Sincronizar
        AddHandler _eqTimer.Tick, AddressOf AlTicEcualizador
        AddHandler Me.VisibleChanged, AddressOf AlCambiarVisibilidadEcualizador

        Sincronizar()
        Reubicar()
    End Sub

    Private Sub AlTicEcualizador(sender As Object, e As EventArgs)
        _eqFase = (_eqFase + 1) Mod 12
        Invalidate(New Rectangle(0, 0, 12, Height))
    End Sub

    Private Sub AlCambiarVisibilidadEcualizador(sender As Object, e As EventArgs)
        ActualizarEcualizador()
    End Sub

    Private Sub ActualizarEcualizador()
        Dim activo As Boolean = AudioEncarta.MusicaActiva AndAlso Visible AndAlso
                                SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno
        If activo Then
            If Not _eqTimer.Enabled Then _eqTimer.Start()
        Else
            _eqTimer.Stop()
        End If
        Invalidate(New Rectangle(0, 0, 12, Height))
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not AudioEncarta.MusicaActiva Then Return

        Dim baseY As Integer = Height - 7
        For i As Integer = 0 To 3
            Dim fase As Integer = (_eqFase + i * 3) Mod 12
            Dim alto As Integer = 3 + (Math.Abs(6 - fase) * 7 \ 6)
            Using b As New SolidBrush(Color.FromArgb(150, Tema.VinotintoHover))
                e.Graphics.FillRectangle(b, 1 + i * 3, baseY - alto, 2, alto)
            End Using
        Next
    End Sub

    Private Sub Reubicar()
        _btn.Left = Math.Max(0, Width - _btn.Width)
        _btn.Top = 0
    End Sub

    Private Sub AlPulsarBoton(sender As Object, e As EventArgs)
        If _drop.Visible Then
            _drop.Close()
            _ultimoCierre = DateTime.Now
            Return
        End If

        If (DateTime.Now - _ultimoCierre).TotalMilliseconds < 250 Then Return
        MostrarPopup()
    End Sub

    Private Sub MostrarPopup()
        _slider.Volumen = AudioEncarta.VolumenMusica
        Dim x As Integer = _btn.Width - _drop.Width
        _drop.Show(_btn, New Point(x, _btn.Height + 6))
    End Sub

    Private Sub AlCerrarPopup(sender As Object, e As ToolStripDropDownClosedEventArgs)
        _ultimoCierre = DateTime.Now
        Sincronizar()
    End Sub

    Private Sub AlTeclaPopup(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            e.Handled = True
            _drop.Close()
        End If
    End Sub

    Private Sub AlPintarPopup(sender As Object, e As PaintEventArgs)
        Using borde As New Pen(Tema.Borde, 1.0F)
            e.Graphics.DrawRectangle(borde, 0, 0,
                                     Math.Max(0, _popupPanel.Width - 1),
                                     Math.Max(0, _popupPanel.Height - 1))
        End Using
    End Sub

    Private Sub AlCambiarVolumen(valor As Single)
        AudioEncarta.EstablecerVolumen(valor)
    End Sub

    Private Sub Sincronizar()
        If IsDisposed Then Return

        _btn.Icono = If(AudioEncarta.MusicaActiva, IconoLinea.Altavoz, IconoLinea.AltavozMudo)
        _btn.Invalidate()

        If Not _slider.IsDisposed AndAlso Not _slider.EstoyArrastrando Then
            _slider.Volumen = AudioEncarta.VolumenMusica
        End If

        _tooltip.SetToolTip(_btn,
            If(AudioEncarta.MusicaActiva,
               "Música: clic para ajustar el volumen · M · +/-",
               "Música silenciada · clic para ajustar · M · +/-"))
        ActualizarEcualizador()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Reubicar()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            RemoveHandler AudioEncarta.EstadoAudioCambiado, AddressOf Sincronizar
            RemoveHandler _eqTimer.Tick, AddressOf AlTicEcualizador
            _eqTimer.Stop()
            _eqTimer.Dispose()
            _drop.Dispose()
            _tooltip.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

' Slider de volumen dibujado a mano para mantener la estética del tema.
Public Class ControlVolumen
    Inherits Control

    Private _volumen As Single
    Private _arrastrando As Boolean
    Private _sobre As Boolean

    Public Event VolumenCambiado(valor As Single)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Tema.FondoPanel
        Cursor = Cursors.Hand
        Height = 30
    End Sub

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Volumen As Single
        Get
            Return _volumen
        End Get
        Set(value As Single)
            _volumen = Math.Max(0.0F, Math.Min(1.0F, value))
            Invalidate()
        End Set
    End Property

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property EstoyArrastrando As Boolean
        Get
            Return _arrastrando
        End Get
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim margen As Integer = 8
        Dim yCentro As Integer = Height \ 2
        Dim ancho As Integer = Math.Max(1, Width - margen * 2)
        Dim x As Integer = margen

        Using pista As New Pen(Color.FromArgb(175, Tema.Borde), 3.0F)
            pista.StartCap = LineCap.Round
            pista.EndCap = LineCap.Round
            g.DrawLine(pista, x, yCentro, x + ancho, yCentro)
        End Using

        Dim progreso As Single = _volumen
        If progreso > 0 Then
            Using avance As New Pen(Tema.VinotintoHover, 3.0F)
                avance.StartCap = LineCap.Round
                avance.EndCap = LineCap.Round
                g.DrawLine(avance, x, yCentro, x + CInt(ancho * progreso), yCentro)
            End Using
        End If

        Dim xThumb As Integer = x + CInt(ancho * progreso)
        Dim radio As Integer = If(_sobre OrElse _arrastrando, 7, 5)
        Using b As New SolidBrush(If(_sobre OrElse _arrastrando, Tema.VinotintoActivo, Tema.VinotintoHover))
            g.FillEllipse(b, xThumb - radio, yCentro - radio, radio * 2, radio * 2)
        End Using
        Using borde As New Pen(Color.FromArgb(160, Tema.TextoPrincipal), 1.0F)
            g.DrawEllipse(borde, xThumb - radio, yCentro - radio, radio * 2, radio * 2)
        End Using
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _sobre = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _sobre = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left Then Return
        _arrastrando = True
        Capture = True
        AplicarDesdeX(e.X)
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If _arrastrando Then AplicarDesdeX(e.X)
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If e.Button <> MouseButtons.Left Then Return
        _arrastrando = False
        Capture = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        Dim delta As Single = If(e.Delta > 0, 0.05F, -0.05F)
        Volumen = Math.Max(0.0F, Math.Min(1.0F, _volumen + delta))
        RaiseEvent VolumenCambiado(_volumen)
    End Sub

    Private Sub AplicarDesdeX(x As Integer)
        Dim margen As Integer = 8
        Dim ancho As Integer = Math.Max(1, Width - margen * 2)
        Dim valor As Single = CSng(x - margen) / ancho
        Volumen = Math.Max(0.0F, Math.Min(1.0F, valor))
        RaiseEvent VolumenCambiado(_volumen)
    End Sub

End Class
