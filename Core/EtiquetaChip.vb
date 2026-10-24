Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Chip de estado para la ficha y la mini-cabecera.
Friend Class EtiquetaChip
    Inherits Control

    Private Shared ReadOnly _fuente As New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)

    Private _estado As EstadoCaso = EstadoCaso.SinResolver
    Private _texto As String = "SIN RESOLVER"
    Private _relleno As Color
    Private _borde As Color
    Private _colorTexto As Color
    Private ReadOnly _animBrillo As New Animador()
    Private _progresoBrillo As Double = 1.0

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Color.Transparent
        Height = 22
        CalcularColores()
        AddHandler _animBrillo.Frame, AddressOf AlFrameBrillo
    End Sub

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property AnimarBrillo As Boolean = True

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Estado As EstadoCaso
        Get
            Return _estado
        End Get
        Set(value As EstadoCaso)
            Configurar(value)
        End Set
    End Property

    Public Sub Configurar(estado As EstadoCaso, Optional texto As String = Nothing)
        _estado = estado
        _texto = If(String.IsNullOrWhiteSpace(texto), TextoEstado(estado), texto.ToUpperInvariant())
        CalcularColores()
        Width = Math.Max(TextRenderer.MeasureText(_texto, _fuente).Width + 18, 48)
        Height = 22
        If AnimarBrillo AndAlso SystemInformation.UIEffectsEnabled AndAlso Not Diseno.EnDiseno Then
            _progresoBrillo = 0.0
            _animBrillo.Iniciar(420, 0, AddressOf Easing.SalidaCubica)
        Else
            _progresoBrillo = 1.0
        End If
        Invalidate()
    End Sub

    Private Sub AlFrameBrillo(progreso As Double)
        _progresoBrillo = progreso
        Invalidate()
    End Sub

    Friend Shared Function TextoEstado(estado As EstadoCaso) As String
        Select Case estado
            Case EstadoCaso.Condena
                Return "CONDENA"
            Case EstadoCaso.Abierto
                Return "ABIERTO"
            Case EstadoCaso.Archivado
                Return "ARCHIVADO"
            Case Else
                Return "SIN RESOLVER"
        End Select
    End Function

    Friend Shared Function TextoSello(estado As EstadoCaso) As String
        Select Case estado
            Case EstadoCaso.Condena
                Return "CONDENA"
            Case EstadoCaso.Abierto
                Return "CASO ABIERTO"
            Case EstadoCaso.Archivado
                Return "ARCHIVADO"
            Case Else
                Return "SIN RESOLVER"
        End Select
    End Function

    Private Sub CalcularColores()
        Select Case _estado
            Case EstadoCaso.Condena
                _relleno = Color.FromArgb(55, Tema.VinotintoActivo)
                _borde = Color.FromArgb(135, Tema.VinotintoActivo)
                _colorTexto = Color.FromArgb(245, 245, 247)
            Case EstadoCaso.Abierto
                _relleno = Color.FromArgb(32, Tema.VinotintoHover)
                _borde = Color.FromArgb(95, Tema.VinotintoHover)
                _colorTexto = Tema.TextoPrincipal
            Case EstadoCaso.Archivado
                _relleno = Color.FromArgb(18, Tema.Borde)
                _borde = Color.FromArgb(65, Tema.Borde)
                _colorTexto = Tema.TextoTenue
            Case Else
                _relleno = Color.FromArgb(26, Tema.Borde)
                _borde = Color.FromArgb(90, Tema.Borde)
                _colorTexto = Tema.TextoSecundario
        End Select
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim area As New Rectangle(0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1))
        Using ruta As GraphicsPath = CrearRutaRedondeada(area, Height \ 2)
            Using b As New SolidBrush(_relleno)
                g.FillPath(b, ruta)
            End Using
            Using p As New Pen(_borde, 1.0F)
                g.DrawPath(p, ruta)
            End Using

            If _progresoBrillo < 1.0 Then
                Dim estadoClip As GraphicsState = g.Save()
                Try
                    g.SetClip(ruta)
                    Dim centro As Integer = CInt(-Width + Width * 2.0 * _progresoBrillo)
                    Using b As New SolidBrush(Color.FromArgb(34, 255, 255, 255))
                        g.FillPolygon(b, {New Point(centro - 28, 0), New Point(centro, 0),
                                          New Point(centro + 24, Height), New Point(centro - 4, Height)})
                    End Using
                Finally
                    g.Restore(estadoClip)
                End Try
            End If
        End Using

        TextRenderer.DrawText(g, _texto, _fuente,
            New Rectangle(0, 0, Width, Height), _colorTexto,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _animBrillo.Dispose()
        MyBase.Dispose(disposing)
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

End Class
