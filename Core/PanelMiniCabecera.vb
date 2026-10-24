Imports System.Drawing
Imports System.Windows.Forms

' Barra fija que aparece al hacer scroll en el detalle. Muestra el caso
' activo, su número, el estado y el progreso de lectura.
Friend Class PanelMiniCabecera
    Inherits Panel

    Private ReadOnly _lblTitulo As New Label()
    Private ReadOnly _lblNumero As New Label()
    Private ReadOnly _lblProgreso As New Label()
    Private ReadOnly _chip As New EtiquetaChip()
    Private _progreso As Double

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Tema.FondoPanel
        Height = 42

        _lblTitulo.AutoSize = False
        _lblTitulo.AutoEllipsis = True
        _lblTitulo.BackColor = Color.Transparent
        _lblTitulo.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        _lblTitulo.ForeColor = Tema.TextoPrincipal
        _lblTitulo.TextAlign = ContentAlignment.MiddleLeft
        _lblTitulo.Height = 42

        _lblNumero.AutoSize = False
        _lblNumero.BackColor = Color.Transparent
        _lblNumero.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)
        _lblNumero.ForeColor = Tema.TextoTenue
        _lblNumero.TextAlign = ContentAlignment.MiddleRight
        _lblNumero.Height = 42

        _lblProgreso.AutoSize = False
        _lblProgreso.BackColor = Color.Transparent
        _lblProgreso.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold, GraphicsUnit.Point)
        _lblProgreso.ForeColor = Tema.VinotintoHover
        _lblProgreso.TextAlign = ContentAlignment.MiddleRight
        _lblProgreso.Height = 42
        _lblProgreso.Text = "0%"

        Controls.Add(_lblTitulo)
        Controls.Add(_lblNumero)
        Controls.Add(_lblProgreso)
        Controls.Add(_chip)
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Progreso As Double
        Get
            Return _progreso
        End Get
        Set(value As Double)
            _progreso = Movimiento.Acotar(value)
            If _lblProgreso IsNot Nothing Then
                _lblProgreso.Text = CInt(Math.Round(_progreso * 100.0)).ToString("0") & "%"
            End If
            Invalidate()
        End Set
    End Property

    Public Sub Configurar(titulo As String, numero As Integer, estado As EstadoCaso)
        _lblTitulo.Text = If(titulo, String.Empty)
        _lblNumero.Text = "EXP. " & numero.ToString("00")
        _chip.Configurar(estado)
        Reposicionar()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Reposicionar()
    End Sub

    Private Sub Reposicionar()
        If _chip Is Nothing Then Return

        Dim margenDerecho As Integer = 12
        _chip.Left = Math.Max(0, ClientSize.Width - _chip.Width - margenDerecho)
        _chip.Top = (Height - _chip.Height) \ 2

        Dim anchoProgreso As Integer = 34
        _lblProgreso.Width = anchoProgreso
        _lblProgreso.Left = Math.Max(0, _chip.Left - anchoProgreso - 4)
        _lblProgreso.Top = 0

        Dim anchoNumero As Integer = 66
        _lblNumero.Width = anchoNumero
        _lblNumero.Left = Math.Max(0, _lblProgreso.Left - anchoNumero - 6)
        _lblNumero.Top = 0

        Dim xTitulo As Integer = 38
        Dim anchoTitulo As Integer = Math.Max(40, _lblNumero.Left - xTitulo - 8)
        _lblTitulo.Left = xTitulo
        _lblTitulo.Top = 0
        _lblTitulo.Width = anchoTitulo
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        IconosLinea.Dibujar(g, New Rectangle(14, (Height - 16) \ 2, 16, 16),
                            IconoLinea.Carpeta, Tema.VinotintoHover, 1.4F)

        Using borde As New Pen(Color.FromArgb(55, Tema.Borde), 1.0F)
            g.DrawLine(borde, 0, Height - 1, Width, Height - 1)
        End Using

        If _progreso > 0 Then
            Dim ancho As Integer = CInt(Math.Round(Width * _progreso))
            Using avance As New SolidBrush(Tema.VinotintoActivo)
                g.FillRectangle(avance, 0, Height - 2, Math.Max(1, ancho), 2)
            End Using
        End If
    End Sub

End Class
