Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class frmImagen
    Inherits Form

    Public Sub New()
        InitializeComponent()
        PrepararVisor()
    End Sub

    Public Sub New(imagen As Image, titulo As String, credito As String)
        InitializeComponent()
        PrepararVisor()

        _visor.Imagen = imagen
        _lblTitulo.Text = If(titulo, String.Empty)
        _lblCredito.Text = If(credito, String.Empty)
    End Sub

    Private Sub PrepararVisor()
        AddHandler _btnCerrar.Click, AddressOf CerrarVisor
        AddHandler Me.KeyDown, AddressOf AlTeclear
        AddHandler Me.Resize, AddressOf ReubicarControles
        _btnCerrar.BringToFront()
        ctlAudio.BringToFront()
        ReubicarControles(Me, EventArgs.Empty)

        If Not Diseno.EnDiseno Then
            TransicionFormulario.Aplicar(Me, 180, animarCierre:=True)
        End If
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        AjustarAlDueno()
    End Sub

    Friend Sub AjustarAlDueno()
        If Diseno.EnDiseno Then Return

        Dim area As Rectangle
        If Owner IsNot Nothing Then
            area = Owner.RectangleToScreen(Owner.ClientRectangle)
        Else
            area = Screen.FromControl(Me).WorkingArea
        End If

        Dim escala As Double = Math.Max(1.0R, DeviceDpi / 96.0R)
        Dim ancho As Integer = Math.Min(CInt(Math.Round(1500 * escala)),
                                        Math.Max(CInt(Math.Round(800 * escala)),
                                                 CInt(area.Width * 0.88R)))
        Dim alto As Integer = Math.Min(CInt(Math.Round(950 * escala)),
                                       Math.Max(CInt(Math.Round(600 * escala)),
                                                CInt(area.Height * 0.88R)))

        ClientSize = New Size(Math.Max(640, ancho), Math.Max(480, alto))
        ReubicarControles(Me, EventArgs.Empty)
    End Sub

    Private Sub ReubicarControles(sender As Object, e As EventArgs)
        _btnCerrar.Left = Math.Max(8, ClientSize.Width - _btnCerrar.Width - 18)
        ctlAudio.Left = Math.Max(8, _btnCerrar.Left - ctlAudio.Width - 10)
        _lblAyuda.Left = Math.Max(0, ClientSize.Width - _lblAyuda.Width - 20)
        _lblTitulo.Width = Math.Max(100, ClientSize.Width - 80)
        _lblCredito.Width = Math.Max(100, ClientSize.Width - 80)
    End Sub

    Private Sub AlTeclear(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            e.Handled = True
            Close()
        End If
    End Sub

    Private Sub CerrarVisor(sender As Object, e As EventArgs)
        Close()
    End Sub

End Class

' Visor con zoom y arrastre, sin dependencias externas.
Public Class VisorImagen
    Inherits Control

    Private _imagen As Image
    Private _zoom As Double = 1.0
    Private _offset As PointF
    Private _arrastrando As Boolean
    Private _inicioMouse As Point
    Private _inicioOffset As PointF
    Private _margen As New Padding(20)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.Black
        Cursor = Cursors.Hand
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Imagen As Image
        Get
            Return _imagen
        End Get
        Set(value As Image)
            _imagen = value
            _zoom = 1.0
            _offset = PointF.Empty
            Invalidate()
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Margen As Padding
        Get
            Return _margen
        End Get
        Set(value As Padding)
            _margen = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Color.Black)
        If _imagen Is Nothing Then Return

        Dim area As New Rectangle(_margen.Left, _margen.Top,
                                  Math.Max(1, ClientSize.Width - _margen.Horizontal),
                                  Math.Max(1, ClientSize.Height - _margen.Vertical))
        Dim escalaBase As Double = Math.Min(area.Width / CDbl(_imagen.Width),
                                            area.Height / CDbl(_imagen.Height))
        Dim escala As Double = escalaBase * _zoom
        Dim ancho As Double = _imagen.Width * escala
        Dim alto As Double = _imagen.Height * escala
        Dim x As Double = area.X + (area.Width - ancho) / 2.0R + _offset.X
        Dim y As Double = area.Y + (area.Height - alto) / 2.0R + _offset.Y

        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality
        e.Graphics.SmoothingMode = SmoothingMode.HighQuality
        e.Graphics.DrawImage(_imagen, CSng(x), CSng(y), CSng(ancho), CSng(alto))
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        If _imagen Is Nothing Then Return

        Dim factor As Double = If(e.Delta > 0, 1.12, 1.0 / 1.12)
        Dim nuevo As Double = Math.Max(1.0, Math.Min(5.0, _zoom * factor))
        If Math.Abs(nuevo - _zoom) < 0.001 Then Return

        _zoom = nuevo
        _offset = New PointF(CSng(_offset.X * factor), CSng(_offset.Y * factor))
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left OrElse _imagen Is Nothing Then Return
        _arrastrando = True
        _inicioMouse = e.Location
        _inicioOffset = _offset
        Capture = True
        Cursor = Cursors.SizeAll
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If Not _arrastrando Then Return
        _offset = New PointF(_inicioOffset.X + (e.X - _inicioMouse.X),
                             _inicioOffset.Y + (e.Y - _inicioMouse.Y))
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If e.Button <> MouseButtons.Left Then Return
        _arrastrando = False
        Capture = False
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnMouseDoubleClick(e As MouseEventArgs)
        MyBase.OnMouseDoubleClick(e)
        _zoom = 1.0
        _offset = PointF.Empty
        Invalidate()
    End Sub

End Class
