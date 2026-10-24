Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing.Drawing2D

Public Class ctlCasos

    ' Fuentes compartidas: se crean una sola vez para no generar objetos GDI
    ' nuevos cada vez que se reconstruye el detalle de un caso.
    Private Shared ReadOnly _fuenteTitulo As New Font("Segoe UI", 17.0F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteSeccion As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCampo As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCuerpo As New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCredito As New Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteLista As New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteListaSeleccionada As New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteIndice As New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteFantasma As New Font("Segoe UI", 42.0F, FontStyle.Bold, GraphicsUnit.Point)

    Private _casos As List(Of CasoEnciclopedia)
    Private _casoActual As CasoEnciclopedia
    Private _anchoRenderizado As Integer
    Private _renderizando As Boolean

    ' Espera a que termine el redimensionamiento antes de reconstruir el detalle.
    Private WithEvents _temporizador As New Timer()

    ' Lista animada
    Private ReadOnly _animadorHover As New Animador()
    Private ReadOnly _animadorSeleccion As New Animador()
    Private ReadOnly _animadorEntradaLista As New Animador()
    Private ReadOnly _tooltip As New TooltipOscuro()
    Private ReadOnly _preview As New PanelPreviewCaso()
    Private ReadOnly _hero As New PanelHeroTransicion()
    Private ReadOnly _animHero As New Animador()
    Private _heroDesde As Rectangle
    Private _heroHasta As Rectangle
    Private _heroActivo As Boolean
    Private _previewBloqueadaHasta As DateTime
    Private ReadOnly _btnArriba As New BotonAnimado()
    Private ReadOnly _temporizadorMapa As New Timer() With {.Interval = 160}
    Private _faseMapa As Double

    Private Const AnchoMaximoDetalleBase As Integer = 1040
    Private Const MargenDetalleBase As Integer = 24

    Private _indiceHover As Integer = -1
    Private _indiceHoverAnterior As Integer = -1
    Private _progresoHover As Double = 1.0
    Private _indiceSeleccion As Integer = -1
    Private _indiceSeleccionAnterior As Integer = -1
    Private _progresoSeleccion As Double = 1.0
    Private _progresoEntradaLista As Double = 1.0
    Private _ultimoIndiceTooltip As Integer = -1
    Private _entradaListaPendiente As Boolean

    ' Detalle animado
    Private ReadOnly _animadorDetalle As New Animador()
    Private ReadOnly _controlesAnimados As New List(Of Control)()
    Private ReadOnly _topsFinales As New List(Of Integer)()
    Private ReadOnly _retardosDetalle As New List(Of Integer)()
    Private ReadOnly _separadoresAnimados As New List(Of Panel)()
    Private ReadOnly _anchosSeparadores As New List(Of Integer)()
    Private ReadOnly _etiquetasAnimadas As New List(Of Label)()
    Private ReadOnly _coloresBaseEtiquetas As New List(Of Color)()
    Private ReadOnly _coloresFinalesEtiquetas As New List(Of Color)()
    Private _progresoDetalle As Double = 1.0
    Private _animarDetalleActual As Boolean
    Private _direccionDetalle As Integer = 1
    Private _detallePendiente As Boolean
    Private _pictureActual As PictureBoxReveal

    ' Ficha, mini-cabecera y navegación de secciones
    Private _categoria As String = "NACIONAL"
    Private _diseno As Boolean
    Private _mapa As Image
    Private _numeroCasoActual As Integer = 1
    Private ReadOnly _secciones As New List(Of SeccionDetalle)()
    Private ReadOnly _miniCabecera As New PanelMiniCabecera()
    Private ReadOnly _navSecciones As New ControlNavegacionSecciones()
    Private ReadOnly _animMiniCabecera As New Animador()
    Private _miniDesde As Integer
    Private _miniHacia As Integer

    ' Brillo de cabecera
    Private ReadOnly _animadorBrillo As New Animador()
    Private _progresoBrillo As Double = 1.0
    Private _brilloIniciado As Boolean

    <Browsable(True)>
    <DefaultValue("NACIONAL")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CategoriaDiseno As String = "NACIONAL"

    Public Sub New()
        InitializeComponent()
        DoubleBuffered = True
        _temporizador.Interval = 160

        ' Altura de dos líneas, adaptada al DPI actual.
        lstCasos.ItemHeight = Math.Max(54, CInt(Math.Round(lstCasos.Font.GetHeight() * 2.0R)) + 16)
        TemaOscuro.Aplicar(lstCasos)

        btnVolver.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        btnVolver.MostrarChevron = False
        btnVolver.DesplazamientoHover = 4
        btnVolver.Text = "Volver"
        btnVolver.Icono = IconoLinea.FlechaIzquierda

        _miniCabecera.Visible = False
        _miniCabecera.Top = -_miniCabecera.Height
        pnlScroll.Controls.Add(_miniCabecera)
        _miniCabecera.BringToFront()

        _navSecciones.Visible = False
        pnlScroll.Controls.Add(_navSecciones)
        _navSecciones.BringToFront()

        AddHandler Me.Disposed, AddressOf LiberarRecursos
        AddHandler _animadorHover.Frame, AddressOf AlFrameHover
        AddHandler _animadorSeleccion.Frame, AddressOf AlFrameSeleccion
        AddHandler _animadorEntradaLista.Frame, AddressOf AlFrameEntradaLista
        AddHandler _animadorDetalle.Frame, AddressOf AlFrameDetalle
        AddHandler _animadorBrillo.Frame, AddressOf AlFrameBrillo
        AddHandler _animMiniCabecera.Frame, AddressOf AlFrameMiniCabecera
        AddHandler _animMiniCabecera.Finalizado, AddressOf AlFinMiniCabecera
        AddHandler _navSecciones.SeccionSeleccionada, AddressOf AlSeccionSeleccionada
        AddHandler _animHero.Frame, AddressOf AlFrameHero
        AddHandler _animHero.Finalizado, AddressOf AlFinHero

        _preview.Visible = False
        _hero.Visible = False
        Controls.Add(_preview)
        Controls.Add(_hero)
        _preview.BringToFront()
        _hero.BringToFront()

        _btnArriba.Size = New Size(36, 36)
        _btnArriba.Text = String.Empty
        _btnArriba.MostrarChevron = False
        _btnArriba.Icono = IconoLinea.FlechaArriba
        _btnArriba.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
        _btnArriba.Visible = False
        AddHandler _btnArriba.Click, AddressOf AlPulsarArriba
        Controls.Add(_btnArriba)
        _btnArriba.BringToFront()
        UbicarBotonArriba()

        AddHandler _temporizadorMapa.Tick, AddressOf AlTicMapa
        AddHandler Me.Resize, AddressOf AjustarLista
        AjustarLista(Me, EventArgs.Empty)
    End Sub

    Private Sub AjustarLista(sender As Object, e As EventArgs)
        If Diseno.EnDiseno OrElse splCasos Is Nothing Then Return

        Dim escala As Double = EscalaDpi()
        Dim minimo As Integer = CInt(Math.Round(300 * escala))
        Dim maximo As Integer = CInt(Math.Round(360 * escala))
        Dim objetivo As Integer = CInt(ClientSize.Width * 0.18R)
        Dim ancho As Integer = Math.Min(maximo, Math.Max(minimo, objetivo))

        If splCasos.SplitterDistance <> ancho Then
            splCasos.SplitterDistance = ancho
        End If
        AjustarMargenDetalle()
    End Sub

    Private Sub AlTicMapa(sender As Object, e As EventArgs)
        If Diseno.EnDiseno Then Return
        _faseMapa += 0.18
        If _faseMapa > Math.PI * 2.0 Then _faseMapa -= Math.PI * 2.0
        pnlCabecera.Invalidate()
    End Sub

    Private Sub AlPulsarArriba(sender As Object, e As EventArgs)
        pnlScroll.DesplazarA(0, animar:=True)
    End Sub

    Private Sub UbicarBotonArriba()
        If _btnArriba Is Nothing Then Return
        Dim pantalla As Point = pnlScroll.PointToScreen(New Point(
            Math.Max(0, pnlScroll.ClientSize.Width - _btnArriba.Width - 22),
            Math.Max(0, pnlScroll.ClientSize.Height - _btnArriba.Height - 22)))
        _btnArriba.Location = PointToClient(pantalla)
    End Sub

    Protected Overrides Sub OnCreateControl()
        MyBase.OnCreateControl()

        If Diseno.EsDiseno(Me) AndAlso lstCasos.Items.Count = 0 Then
            Try
                Dim internacional As Boolean = CategoriaDiseno.ToUpperInvariant().Contains("INTERNACIONAL")
                Dim lista As List(Of CasoEnciclopedia) =
                    If(internacional, DatosEncarta.Internacionales(), DatosEncarta.Nacionales())
                Dim titulo As String =
                    If(internacional, "Casos Internacionales Famosos", "Casos Nacionales de Colombia")
                Configurar(titulo, lista, CategoriaDiseno)
            Catch
                ' Una previsualización fallida no debe romper el diseñador.
            End Try
        End If
    End Sub

    Private Sub LiberarRecursos(sender As Object, e As EventArgs)
        _temporizador.Stop()
        _temporizador.Dispose()

        _animadorHover.Dispose()
        _animadorSeleccion.Dispose()
        _animadorEntradaLista.Dispose()
        _animadorDetalle.Dispose()
        _animadorBrillo.Dispose()
        _animMiniCabecera.Dispose()
        _animHero.Dispose()
        _temporizadorMapa.Stop()
        _temporizadorMapa.Dispose()
        _tooltip.Dispose()

        _secciones.Clear()
        If _mapa IsNot Nothing Then
            _mapa.Dispose()
            _mapa = Nothing
        End If

        _controlesAnimados.Clear()
        _topsFinales.Clear()
        _retardosDetalle.Clear()
        _separadoresAnimados.Clear()
        _anchosSeparadores.Clear()
        _etiquetasAnimadas.Clear()
        _coloresBaseEtiquetas.Clear()
        _coloresFinalesEtiquetas.Clear()
        _pictureActual = Nothing

        ' Las imágenes de los casos las carga y las posee este control,
        ' así que se liberan al cerrar el formulario que lo contiene.
        If _casos IsNot Nothing Then
            For Each caso In _casos
                If caso IsNot Nothing AndAlso caso.Imagen IsNot Nothing Then
                    caso.Imagen.Dispose()
                    caso.Imagen = Nothing
                End If
            Next
            _casos = Nothing
        End If

        _casoActual = Nothing
    End Sub

    Public Sub Configurar(titulo As String, casos As List(Of CasoEnciclopedia),
                          Optional categoria As String = "NACIONAL")
        lblCabecera.Text = titulo
        _casos = casos
        _casoActual = Nothing
        _diseno = Diseno.EsDiseno(Me)
        _direccionDetalle = 1
        _detallePendiente = False
        _entradaListaPendiente = False
        _categoria = If(String.IsNullOrWhiteSpace(categoria), "NACIONAL", categoria.ToUpperInvariant())

        If _mapa IsNot Nothing Then
            _mapa.Dispose()
            _mapa = Nothing
        End If
        Dim recursoMapa As String = If(_categoria.Contains("INTERNACIONAL"),
                                       "mapa-mundo.png", "mapa-colombia.png")
        _mapa = UtilidadesImagen.CargarRecurso(recursoMapa)

        _secciones.Clear()
        _navSecciones.Visible = False
        _miniCabecera.Visible = False
        _miniCabecera.Top = -_miniCabecera.Height
        pnlCabecera.Invalidate()

        _animadorEntradaLista.Detener()
        _progresoEntradaLista = 1.0

        lstCasos.BeginUpdate()
        Try
            lstCasos.Items.Clear()
            lstCasos.DisplayMember = "Titulo"
            lstCasos.ValueMember = Nothing

            If _casos IsNot Nothing Then
                For Each caso In _casos
                    lstCasos.Items.Add(caso)
                Next
            End If
        Finally
            lstCasos.EndUpdate()
        End Try

        If SystemInformation.UIEffectsEnabled AndAlso lstCasos.Items.Count > 0 AndAlso Not _diseno Then
            If Me.Visible Then
                _progresoEntradaLista = 0.0
                _animadorEntradaLista.Iniciar(340)
            Else
                _progresoEntradaLista = 1.0
                _entradaListaPendiente = True
            End If
        Else
            _progresoEntradaLista = 1.0
        End If

        If lstCasos.Items.Count > 0 Then
            lstCasos.SelectedIndex = 0
        Else
            _indiceSeleccion = -1
            _indiceSeleccionAnterior = -1
            LimpiarDetalle()
            pnlScroll.ActualizarContenido()
        End If

        pnlScroll.DesplazarA(0, animar:=False)
        IniciarBrillo()
    End Sub

    Private Sub lstCasos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCasos.SelectedIndexChanged
        Dim anterior As Integer = _indiceSeleccion
        Dim nuevo As Integer = lstCasos.SelectedIndex

        If nuevo >= 0 AndAlso anterior >= 0 Then
            _direccionDetalle = If(nuevo >= anterior, 1, -1)
        Else
            _direccionDetalle = 1
        End If

        _indiceSeleccion = nuevo
        _indiceSeleccionAnterior = anterior

        If SystemInformation.UIEffectsEnabled Then
            _progresoSeleccion = 0.0
            _animadorSeleccion.Iniciar(170)
        Else
            _progresoSeleccion = 1.0
        End If
        lstCasos.Invalidate()
        DestelloCabecera()

        MostrarCaso(TryCast(lstCasos.SelectedItem, CasoEnciclopedia))
    End Sub

    ' ------------------------------------------------------------------
    ' Lista de casos: dibujo, hover y selección animados
    ' ------------------------------------------------------------------

    Private Sub lstCasos_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstCasos.DrawItem
        If e.Index < 0 OrElse e.Index >= lstCasos.Items.Count Then Return

        Dim caso As CasoEnciclopedia = TryCast(lstCasos.Items(e.Index), CasoEnciclopedia)
        Dim titulo As String = If(caso IsNot Nothing, caso.Titulo, lstCasos.Items(e.Index).ToString())

        Dim seleccion As Double = FactorSeleccion(e.Index)
        Dim hover As Double = FactorHover(e.Index)
        Dim entrada As Double = FactorEntradaLista(e.Index)
        Dim intensidad As Double = Math.Max(hover, seleccion)

        Dim fondo As Color = Colores.Mezclar(Tema.FondoLista, Tema.FondoItemHover, hover)
        fondo = Colores.Mezclar(fondo, Tema.FondoItemSeleccionado, seleccion)

        Using b As New SolidBrush(fondo)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using

        ' Barra de acento vertical con un rebote apenas perceptible.
        Dim progresoBarra As Double = If(seleccion > 0.0, Math.Min(1.0, Easing.SalidaBack(seleccion)), 0.0)
        Dim anchoBarra As Integer = CInt(Math.Round(4.0 * Math.Max(hover * 0.75, progresoBarra)))
        If anchoBarra > 0 Then
            Dim colorBarra As Color = If(seleccion >= 0.5, Tema.VinotintoActivo, Tema.VinotintoHover)
            Using b As New SolidBrush(colorBarra)
                e.Graphics.FillRectangle(b, e.Bounds.X, e.Bounds.Y, anchoBarra, e.Bounds.Height)
            End Using
        End If

        ' Separador inferior tenue
        Using p As New Pen(Color.FromArgb(28, Tema.Borde), 1.0F)
            e.Graphics.DrawLine(p, e.Bounds.X + 14, e.Bounds.Bottom - 1,
                                e.Bounds.Right - 8, e.Bounds.Bottom - 1)
        End Using

        Dim desplazamientoEntrada As Integer = CInt(Math.Round((1.0 - entrada) * 8.0))

        ' Índice del caso
        Dim colorIndice As Color = Colores.Mezclar(Tema.TextoTenue, Tema.TextoPrincipal, intensidad)
        colorIndice = Colores.Mezclar(Tema.FondoLista, colorIndice, entrada)
        Dim rectIndice As New Rectangle(e.Bounds.X + 16, e.Bounds.Y + 5 + desplazamientoEntrada,
                                        28, e.Bounds.Height - 10)
        TextRenderer.DrawText(e.Graphics, (e.Index + 1).ToString("00"), _fuenteIndice, rectIndice,
            colorIndice, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)

        ' Punto de estado
        If caso IsNot Nothing Then
            Dim colorPunto As Color = Colores.Mezclar(ColorEstado(caso.Estado), Color.White, intensidad * 0.25)
            colorPunto = Colores.Mezclar(Tema.FondoLista, colorPunto, entrada)
            Dim yPunto As Integer = e.Bounds.Y + e.Bounds.Height \ 2
            Dim modoPunto As SmoothingMode = e.Graphics.SmoothingMode
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using b As New SolidBrush(colorPunto)
                e.Graphics.FillEllipse(b, e.Bounds.X + 46, yPunto - 3, 7, 7)
            End Using
            e.Graphics.SmoothingMode = modoPunto
        End If

        ' Esquina doblada del expediente seleccionado.
        If seleccion > 0.25 Then
            Dim xTab As Integer = e.Bounds.Right - 17
            Dim yTab As Integer = e.Bounds.Y + 6
            Using b As New SolidBrush(Colores.Mezclar(Tema.FondoItemSeleccionado,
                                                      Tema.VinotintoActivo, seleccion * 0.9))
                e.Graphics.FillPolygon(b, {New Point(xTab, yTab),
                                           New Point(e.Bounds.Right - 2, yTab),
                                           New Point(e.Bounds.Right - 2, yTab + 15)})
            End Using
            Using p As New Pen(Color.FromArgb(80, Tema.VinotintoActivo), 1.0F)
                e.Graphics.DrawLine(p, xTab, yTab, e.Bounds.Right - 2, yTab + 15)
            End Using
        End If

        ' Título
        Dim colorTexto As Color = Colores.Mezclar(Tema.TextoPrincipal, Color.White, intensidad)
        colorTexto = Colores.Mezclar(Tema.FondoLista, colorTexto, entrada)

        Dim fuente As Font = If(seleccion >= 0.5, _fuenteListaSeleccionada, _fuenteLista)
        Dim rectTexto As New Rectangle(
            e.Bounds.X + 58,
            e.Bounds.Y + 5 + desplazamientoEntrada,
            Math.Max(e.Bounds.Width - 92, 20),
            e.Bounds.Height - 10)

        Dim estado As GraphicsState = e.Graphics.Save()
        Try
            e.Graphics.SetClip(e.Bounds)
            TextRenderer.DrawText(e.Graphics, titulo, fuente, rectTexto, colorTexto,
                TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis Or
                TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        Finally
            e.Graphics.Restore(estado)
        End Try

        ' Chevron que aparece al pasar o seleccionar.
        If intensidad > 0.02 Then
            Dim alfa As Integer = CInt(220 * intensidad)
            Dim x As Integer = e.Bounds.Right - 20 + CInt(Math.Round((1.0 - intensidad) * 5.0))
            Dim y As Integer = e.Bounds.Y + e.Bounds.Height \ 2
            Dim estadoChevron As SmoothingMode = e.Graphics.SmoothingMode
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using lapiz As New Pen(Color.FromArgb(alfa, colorTexto), 1.8F)
                lapiz.StartCap = LineCap.Round
                lapiz.EndCap = LineCap.Round
                e.Graphics.DrawLines(lapiz, {New Point(x, y - 4), New Point(x + 5, y), New Point(x, y + 4)})
            End Using
            e.Graphics.SmoothingMode = estadoChevron
        End If

        ' Foco de teclado
        If (e.State And DrawItemState.Focus) = DrawItemState.Focus AndAlso lstCasos.Focused Then
            Using lapiz As New Pen(Color.FromArgb(70, Tema.VinotintoActivo), 1.0F)
                e.Graphics.DrawRectangle(lapiz, e.Bounds.X + 2, e.Bounds.Y + 2,
                                         e.Bounds.Width - 5, e.Bounds.Height - 5)
            End Using
        End If
    End Sub

    Private Sub lstCasos_MouseMove(sender As Object, e As MouseEventArgs) Handles lstCasos.MouseMove
        Dim indice As Integer = lstCasos.IndexFromPoint(e.Location)
        If indice = _indiceHover Then Return

        _indiceHoverAnterior = _indiceHover
        _indiceHover = indice
        ActualizarTooltip(indice)

        If SystemInformation.UIEffectsEnabled Then
            _progresoHover = 0.0
            _animadorHover.Iniciar(120)
        Else
            _progresoHover = 1.0
        End If
        MostrarPreview(indice)
        lstCasos.Invalidate()
    End Sub

    Private Sub lstCasos_MouseLeave(sender As Object, e As EventArgs) Handles lstCasos.MouseLeave
        If _indiceHover = -1 Then Return

        _indiceHoverAnterior = _indiceHover
        _indiceHover = -1
        ActualizarTooltip(-1)
        _preview.Ocultar()

        If SystemInformation.UIEffectsEnabled Then
            _progresoHover = 0.0
            _animadorHover.Iniciar(140)
        Else
            _progresoHover = 1.0
        End If
        lstCasos.Invalidate()
    End Sub

    Private Sub MostrarPreview(indice As Integer)
        If _diseno OrElse DateTime.Now < _previewBloqueadaHasta OrElse
           indice < 0 OrElse indice >= lstCasos.Items.Count Then
            _preview.Ocultar()
            Return
        End If

        Dim caso As CasoEnciclopedia = TryCast(lstCasos.Items(indice), CasoEnciclopedia)
        If caso Is Nothing Then Return

        If caso.Imagen Is Nothing Then
            caso.Imagen = UtilidadesImagen.CargarImagenCaso(caso.ImagenAlias)
        End If

        Dim item As Rectangle = lstCasos.GetItemRectangle(indice)
        Dim pantalla As Point = lstCasos.PointToScreen(item.Location)
        Dim local As Point = PointToClient(pantalla)
        Dim x As Integer = Math.Min(ClientSize.Width - _preview.Width - 8,
                                    lstCasos.Right + 10)
        Dim y As Integer = Math.Max(8, Math.Min(ClientSize.Height - _preview.Height - 8,
                                                local.Y - 24))
        _preview.Location = New Point(Math.Max(8, x), y)
        _preview.Mostrar(caso, indice + 1, _categoria)
        _preview.BringToFront()
    End Sub

    Private Sub OcultarPreview(Optional inmediato As Boolean = False)
        If inmediato Then
            _preview.OcultarInmediato()
        Else
            _preview.Ocultar()
        End If
    End Sub

    Private Sub ActualizarTooltip(indice As Integer)
        If indice = _ultimoIndiceTooltip Then Return
        _ultimoIndiceTooltip = indice

        If indice >= 0 AndAlso indice < lstCasos.Items.Count Then
            Dim caso As CasoEnciclopedia = TryCast(lstCasos.Items(indice), CasoEnciclopedia)
            _tooltip.SetToolTip(lstCasos, If(caso IsNot Nothing, caso.Titulo, String.Empty))
        Else
            _tooltip.SetToolTip(lstCasos, String.Empty)
        End If
    End Sub

    Private Function ColorEstado(estado As EstadoCaso) As Color
        Select Case estado
            Case EstadoCaso.Condena
                Return Tema.VinotintoActivo
            Case EstadoCaso.Abierto
                Return Tema.VinotintoHover
            Case EstadoCaso.Archivado
                Return Tema.TextoTenue
            Case Else
                Return Tema.TextoSecundario
        End Select
    End Function

    Private Function FactorSeleccion(indice As Integer) As Double
        If indice = _indiceSeleccion Then Return _progresoSeleccion
        If indice = _indiceSeleccionAnterior Then Return 1.0 - _progresoSeleccion
        Return 0.0
    End Function

    Private Function FactorHover(indice As Integer) As Double
        If indice = _indiceHover Then Return _progresoHover
        If indice = _indiceHoverAnterior Then Return 1.0 - _progresoHover
        Return 0.0
    End Function

    Private Function FactorEntradaLista(indice As Integer) As Double
        Dim total As Integer = lstCasos.Items.Count
        If total <= 0 Then Return _progresoEntradaLista

        Dim inicio As Double = indice / (total + 3.0R)
        Dim duracionItem As Double = 3.0R / (total + 3.0R)
        Dim local As Double = (_progresoEntradaLista - inicio) / duracionItem
        Return Math.Max(0.0, Math.Min(1.0, local))
    End Function

    Private Sub AlFrameHover(progreso As Double)
        _progresoHover = progreso
        lstCasos.Invalidate()
    End Sub

    Private Sub AlFrameSeleccion(progreso As Double)
        _progresoSeleccion = progreso
        lstCasos.Invalidate()
    End Sub

    Private Sub AlFrameEntradaLista(progreso As Double)
        _progresoEntradaLista = progreso
        lstCasos.Invalidate()
    End Sub

    ' ------------------------------------------------------------------
    ' Detalle
    ' ------------------------------------------------------------------

    ' Reconstruye las secciones del expediente dentro del panel con scroll.
    Private Sub MostrarCaso(caso As CasoEnciclopedia)
        If caso Is Nothing Then
            _casoActual = Nothing
            _detallePendiente = False
            LimpiarDetalle()
            pnlScroll.ActualizarContenido()
            Return
        End If

        OcultarPreview(inmediato:=True)
        _previewBloqueadaHasta = DateTime.Now.AddMilliseconds(350)
        If _heroActivo Then
            _animHero.Detener()
            _hero.Visible = False
            _heroActivo = False
        End If

        Dim inicioHero As Rectangle = Rectangle.Empty
        If _casoActual IsNot Nothing AndAlso lstCasos.SelectedIndex >= 0 AndAlso
           Not _diseno AndAlso SystemInformation.UIEffectsEnabled Then
            Dim item As Rectangle = lstCasos.GetItemRectangle(lstCasos.SelectedIndex)
            Dim pantalla As Point = lstCasos.PointToScreen(item.Location)
            inicioHero = New Rectangle(PointToClient(pantalla), item.Size)
        End If

        _casoActual = caso
        _numeroCasoActual = If(lstCasos.SelectedIndex >= 0, lstCasos.SelectedIndex + 1, 1)

        _animMiniCabecera.Detener()
        _miniCabecera.Visible = False
        _miniCabecera.Top = -_miniCabecera.Height
        _miniCabecera.Progreso = 0.0
        _miniCabecera.Configurar(caso.Titulo, _numeroCasoActual, caso.Estado)
        _navSecciones.Activa = 0

        _detallePendiente = SystemInformation.UIEffectsEnabled AndAlso Not Me.Visible AndAlso Not _diseno
        RenderizarCaso(preservarScroll:=False, animar:=Not _detallePendiente)

        If inicioHero.Width > 0 AndAlso _pictureActual IsNot Nothing AndAlso
           SystemInformation.UIEffectsEnabled AndAlso Not _diseno Then
            Dim pantalla As Point = _pictureActual.PointToScreen(Point.Empty)
            Dim destino As New Rectangle(PointToClient(pantalla), _pictureActual.Size)
            If destino.Width > 0 AndAlso destino.Height > 0 Then
                _pictureActual.Progreso = 1.0
                _pictureActual.Visible = False
                IniciarHero(inicioHero, destino)
            End If
        End If
    End Sub

    Private Sub IniciarHero(desde As Rectangle, hasta As Rectangle)
        If _pictureActual Is Nothing OrElse _pictureActual.Image Is Nothing Then Return

        _heroDesde = desde
        _heroHasta = hasta
        _hero.Imagen = _pictureActual.Image
        _hero.Bounds = desde
        _hero.Visible = True
        _heroActivo = True
        _hero.BringToFront()
        _animHero.Detener()
        _animHero.Iniciar(260, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameHero(progreso As Double)
        If Not _heroActivo Then Return
        Dim p As Double = Movimiento.Acotar(progreso)
        Dim x As Integer = CInt(Math.Round(_heroDesde.X + (_heroHasta.X - _heroDesde.X) * p))
        Dim y As Integer = CInt(Math.Round(_heroDesde.Y + (_heroHasta.Y - _heroDesde.Y) * p))
        Dim w As Integer = CInt(Math.Round(_heroDesde.Width + (_heroHasta.Width - _heroDesde.Width) * p))
        Dim h As Integer = CInt(Math.Round(_heroDesde.Height + (_heroHasta.Height - _heroDesde.Height) * p))
        _hero.Bounds = New Rectangle(x, y, Math.Max(1, w), Math.Max(1, h))
    End Sub

    Private Sub AlFinHero()
        If Not _heroActivo Then Return
        _heroActivo = False
        _hero.Visible = False
        If _pictureActual IsNot Nothing AndAlso Not _pictureActual.IsDisposed Then
            _pictureActual.Visible = True
            _pictureActual.Invalidate()
        End If
    End Sub

    Private Function EscalaDpi() As Double
        Return Math.Max(1.0R, DeviceDpi / 96.0R)
    End Function

    Private Sub AjustarMargenDetalle()
        If Diseno.EnDiseno OrElse pnlScroll Is Nothing Then Return

        Dim escala As Double = EscalaDpi()
        Dim margenBase As Integer = CInt(Math.Round(MargenDetalleBase * escala))
        Dim anchoMaximo As Integer = CInt(Math.Round(AnchoMaximoDetalleBase * escala))
        Dim disponible As Integer = Math.Max(1, pnlScroll.ClientSize.Width - pnlScroll.AnchoBarraReservado)
        Dim margen As Integer = Math.Max(margenBase, (disponible - anchoMaximo) \ 2)
        Dim actual As Padding = pnlScroll.Padding

        If actual.Left <> margen OrElse actual.Right <> margen Then
            pnlScroll.Padding = New Padding(margen, actual.Top, margen, actual.Bottom)
        End If
    End Sub

    Private Function CalcularAncho() As Integer
        Dim disponible As Integer = pnlScroll.ClientSize.Width - pnlScroll.Padding.Horizontal -
                                    pnlScroll.AnchoBarraReservado
        Dim anchoMaximo As Integer = CInt(Math.Round(AnchoMaximoDetalleBase * EscalaDpi()))
        Return Math.Max(Math.Min(disponible, anchoMaximo), 280)
    End Function

    Private Sub RenderizarCaso(preservarScroll As Boolean, animar As Boolean)
        If _casoActual Is Nothing Then Return

        AjustarMargenDetalle()
        Dim ancho As Integer = CalcularAncho()
        If ancho <= 0 Then Return

        Dim scrollAnterior As Integer = 0
        If preservarScroll Then scrollAnterior = pnlScroll.Desplazamiento

        _renderizando = True
        _animadorDetalle.Detener()
        pnlScroll.SuspendLayout()
        pnlScroll.Contenido.SuspendLayout()
        Try
            LimpiarDetalle()
            _anchoRenderizado = ancho
            ConstruirDetalle(_casoActual, ancho, animar)
            pnlScroll.ActualizarContenido()
            ConfigurarNavegacion()
            UbicarMiniCabecera()
        Finally
            pnlScroll.Contenido.ResumeLayout(True)
            pnlScroll.ResumeLayout(True)
            _renderizando = False
        End Try

        If preservarScroll Then
            pnlScroll.DesplazarA(scrollAnterior, animar:=False)
        Else
            pnlScroll.DesplazarA(0, animar:=animar AndAlso Not _detallePendiente)
        End If
    End Sub

    ' Quita y libera los controles anteriores. Las imagenes del modelo son
    ' compartidas y no se liberan aquí.
    Private Sub LimpiarDetalle()
        OcultarPreview()
        _hero.Visible = False
        _heroActivo = False
        _animadorDetalle.Detener()
        _controlesAnimados.Clear()
        _topsFinales.Clear()
        _retardosDetalle.Clear()
        _separadoresAnimados.Clear()
        _anchosSeparadores.Clear()
        _etiquetasAnimadas.Clear()
        _coloresBaseEtiquetas.Clear()
        _coloresFinalesEtiquetas.Clear()
        _secciones.Clear()
        _pictureActual = Nothing
        _progresoDetalle = 1.0
        _navSecciones.Visible = False

        For i As Integer = pnlScroll.Contenido.Controls.Count - 1 To 0 Step -1
            Dim control As Control = pnlScroll.Contenido.Controls(i)
            pnlScroll.Contenido.Controls.RemoveAt(i)

            Dim picture As PictureBox = TryCast(control, PictureBox)
            If picture IsNot Nothing Then picture.Image = Nothing

            control.Dispose()
        Next
    End Sub

    Private Sub ConstruirDetalle(caso As CasoEnciclopedia, ancho As Integer, animar As Boolean)
        animar = animar AndAlso SystemInformation.UIEffectsEnabled AndAlso Not _diseno
        _animarDetalleActual = animar
        _separadoresAnimados.Clear()
        _anchosSeparadores.Clear()

        Dim y As Integer = 0

        ' Imagen
        If caso.Imagen Is Nothing Then
            caso.Imagen = UtilidadesImagen.CargarImagenCaso(caso.ImagenAlias)
        End If
        If caso.Imagen Is Nothing Then
            caso.Imagen = UtilidadesImagen.CrearPlaceholder(caso.Titulo, 1200, 675)
        End If

        Dim escala As Double = EscalaDpi()
        Dim altoImagen As Integer = CInt(ancho * 9.0R / 16.0R)
        altoImagen = Math.Min(Math.Max(altoImagen, CInt(Math.Round(220 * escala))),
                              CInt(Math.Round(620 * escala)))

        Dim pic As New PictureBoxReveal()
        pic.Image = caso.Imagen
        pic.BackColor = Color.FromArgb(17, 17, 20)
        pic.RadioEsquina = 8
        pic.Size = New Size(ancho, altoImagen)
        pic.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pic.Credito = caso.CreditoImagen
        pnlScroll.Contenido.Controls.Add(pic)
        _pictureActual = pic

        _tooltip.SetToolTip(pic, caso.CreditoImagen)
        AddHandler pic.ClicImagen, Sub(sender As Object, e As EventArgs) AbrirImagen(caso)

        If animar Then
            pic.Revelar(350)
        Else
            pic.Progreso = 1.0
        End If
        y += altoImagen + 14

        ' Titulo y ficha de expediente
        y = AgregarTitulo(caso, _numeroCasoActual, ancho, y)
        y = AgregarMetadatos(caso, _numeroCasoActual, ancho, y)

        ' Seccion: Datos basicos
        _secciones.Add(New SeccionDetalle("Datos", y))
        y = AgregarEncabezadoSeccion("Datos básicos", ancho, y, IconoLinea.Documento)
        y = AgregarCampo("Quién:", caso.Quien, ancho, y)
        y = AgregarCampo("Cómo:", caso.Como, ancho, y)
        y = AgregarCampo("Cuándo:", caso.Cuando, ancho, y)
        y = AgregarCampo("Dónde:", caso.Donde, ancho, y)

        ' Seccion: Resumen
        _secciones.Add(New SeccionDetalle("Resumen", y))
        y = AgregarEncabezadoSeccion("Resumen del caso", ancho, y, IconoLinea.Documento)
        y = AgregarParrafo(caso.Resumen, ancho, y)

        ' Seccion: Video
        _secciones.Add(New SeccionDetalle("Video", y))
        y = AgregarEncabezadoSeccion("Video del caso", ancho, y, IconoLinea.Reproducir)
        y = AgregarVideo(caso, ancho, y)

        ' Seccion: Linea de tiempo
        _secciones.Add(New SeccionDetalle("Cronología", y))
        y = AgregarEncabezadoSeccion("Línea de tiempo", ancho, y, IconoLinea.Reloj)
        If caso.LineaTiempo IsNot Nothing AndAlso caso.LineaTiempo.Count > 0 Then
            y = AgregarLineaTiempo(caso.LineaTiempo, ancho, y)
        Else
            y = AgregarParrafo("Sin fechas registradas.", ancho, y)
        End If

        ' Seccion: Impacto
        _secciones.Add(New SeccionDetalle("Impacto", y))
        y = AgregarEncabezadoSeccion("Impacto", ancho, y, IconoLinea.Escudo)
        y = AgregarParrafo(caso.Impacto, ancho, y)

        ' Seccion: Veredicto
        _secciones.Add(New SeccionDetalle("Veredicto", y))
        y = AgregarEncabezadoSeccion("Veredicto", ancho, y, IconoLinea.Mazo)
        y = AgregarParrafoVeredicto(caso, ancho, y)

        ' Margen inferior
        y += 16

        If animar Then
            PrepararAnimacionDetalle()
        Else
            _progresoDetalle = 1.0
            For i As Integer = 0 To _separadoresAnimados.Count - 1
                _separadoresAnimados(i).Width = _anchosSeparadores(i)
            Next
        End If
    End Sub

    Private Sub PrepararAnimacionDetalle()
        _controlesAnimados.Clear()
        _topsFinales.Clear()
        _retardosDetalle.Clear()
        _etiquetasAnimadas.Clear()
        _coloresBaseEtiquetas.Clear()
        _coloresFinalesEtiquetas.Clear()

        Dim indice As Integer = 0
        For Each control As Control In pnlScroll.Contenido.Controls
            _controlesAnimados.Add(control)
            _topsFinales.Add(control.Top)
            _retardosDetalle.Add(Math.Min(indice * 16, 220))
            control.Top += 18 * _direccionDetalle

            Dim linea As ControlLineaTiempo = TryCast(control, ControlLineaTiempo)
            If linea IsNot Nothing Then linea.Progreso = 0.0

            Dim veredicto As PanelVeredicto = TryCast(control, PanelVeredicto)
            If veredicto IsNot Nothing Then veredicto.Progreso = 0.0

            indice += 1
        Next

        RecopilarEtiquetas(pnlScroll.Contenido)

        For Each separador As Panel In _separadoresAnimados
            If separador IsNot Nothing AndAlso Not separador.IsDisposed Then separador.Width = 1
        Next

        _progresoDetalle = 0.0
        _animadorDetalle.Iniciar(520, 0, AddressOf Easing.Lineal)
    End Sub

    Private Sub RecopilarEtiquetas(contenedor As Control)
        For Each hijo As Control In contenedor.Controls
            Dim lbl As Label = TryCast(hijo, Label)
            If lbl IsNot Nothing Then
                _etiquetasAnimadas.Add(lbl)
                Dim colorBase As Color = Tema.FondoDetalle
                If lbl.Parent IsNot Nothing AndAlso lbl.Parent.BackColor.A > 0 Then
                    colorBase = lbl.Parent.BackColor
                End If
                _coloresBaseEtiquetas.Add(colorBase)
                _coloresFinalesEtiquetas.Add(lbl.ForeColor)
            End If

            If hijo.HasChildren Then RecopilarEtiquetas(hijo)
        Next
    End Sub

    Private Sub AlFrameDetalle(progreso As Double)
        _progresoDetalle = progreso
        Dim t As Double = progreso * 520.0

        For i As Integer = 0 To _controlesAnimados.Count - 1
            Dim control As Control = _controlesAnimados(i)
            If control Is Nothing OrElse control.IsDisposed Then Continue For

            Dim local As Double = Movimiento.Acotar((t - _retardosDetalle(i)) / 200.0)
            Dim suave As Double = Easing.SalidaCubica(local)
            Dim desplazamiento As Integer = CInt(Math.Round((1.0 - suave) * 18.0 * _direccionDetalle))
            control.Top = _topsFinales(i) + desplazamiento

            Dim linea As ControlLineaTiempo = TryCast(control, ControlLineaTiempo)
            If linea IsNot Nothing Then
                linea.Progreso = Easing.SalidaCubica(Movimiento.Acotar((t - 140.0) / 340.0))
            End If

            Dim veredicto As PanelVeredicto = TryCast(control, PanelVeredicto)
            If veredicto IsNot Nothing Then
                veredicto.Progreso = Easing.SalidaCubica(Movimiento.Acotar((t - 160.0) / 300.0))
            End If
        Next

        Dim fade As Double = Easing.SalidaCubica(progreso)
        For i As Integer = 0 To _etiquetasAnimadas.Count - 1
            Dim lbl As Label = _etiquetasAnimadas(i)
            If lbl Is Nothing OrElse lbl.IsDisposed Then Continue For
            lbl.ForeColor = Colores.Mezclar(_coloresBaseEtiquetas(i), _coloresFinalesEtiquetas(i), fade)
        Next

        For i As Integer = 0 To _separadoresAnimados.Count - 1
            Dim separador As Panel = _separadoresAnimados(i)
            If separador Is Nothing OrElse separador.IsDisposed Then Continue For
            Dim local As Double = Movimiento.Acotar((t - i * 30.0) / 220.0)
            separador.Width = Math.Max(1, CInt(Math.Round(_anchosSeparadores(i) * Easing.SalidaCubica(local))))
        Next
    End Sub

    Private Function AgregarTitulo(caso As CasoEnciclopedia, numero As Integer,
                                   ancho As Integer, y As Integer) As Integer
        Dim anchoTitulo As Integer = Math.Max(ancho - 112, 200)
        Dim alto As Integer = Math.Max(MedidorTexto.MedirAlto(caso.Titulo, _fuenteTitulo, anchoTitulo) + 8, 64)

        Dim fantasma As New Panel()
        fantasma.BackColor = Tema.FondoDetalle
        fantasma.Size = New Size(104, alto)
        fantasma.Location = New Point(pnlScroll.Padding.Left + ancho - 104,
                                      pnlScroll.Padding.Top + y)
        AddHandler fantasma.Paint, Sub(sender As Object, e As PaintEventArgs)
                                       Using b As New SolidBrush(Color.FromArgb(20, Tema.TextoPrincipal))
                                           Using formato As New StringFormat()
                                               formato.Alignment = StringAlignment.Far
                                               formato.LineAlignment = StringAlignment.Center
                                               e.Graphics.DrawString(numero.ToString("00"), _fuenteFantasma,
                                                   b, New RectangleF(0, 0, fantasma.Width, fantasma.Height), formato)
                                           End Using
                                       End Using
                                   End Sub
        pnlScroll.Contenido.Controls.Add(fantasma)

        Dim lbl As New Label()
        lbl.Text = caso.Titulo
        lbl.Font = _fuenteTitulo
        lbl.ForeColor = Color.FromArgb(237, 237, 240)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(anchoTitulo, alto)
        lbl.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        lbl.TextAlign = ContentAlignment.MiddleLeft
        pnlScroll.Contenido.Controls.Add(lbl)

        Dim acento As New Panel()
        acento.BackColor = Tema.VinotintoActivo
        acento.Size = New Size(46, 2)
        acento.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y + alto + 1)
        pnlScroll.Contenido.Controls.Add(acento)

        Return y + alto + 9
    End Function

    Private Function AgregarMetadatos(caso As CasoEnciclopedia, numero As Integer,
                                      ancho As Integer, y As Integer) As Integer
        Dim alto As Integer = 30
        Dim contenedor As New Panel()
        contenedor.BackColor = Color.Transparent
        contenedor.Size = New Size(ancho, alto)
        contenedor.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)

        Dim lblExpediente As New Label()
        lblExpediente.Text = "EXPEDIENTE " & numero.ToString("00") & " / " &
                             Math.Max(_casos.Count, 1).ToString("00")
        lblExpediente.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)
        lblExpediente.ForeColor = Tema.TextoTenue
        lblExpediente.BackColor = Color.Transparent
        lblExpediente.AutoSize = False
        lblExpediente.Size = New Size(180, 24)
        lblExpediente.Location = New Point(8, 2)
        lblExpediente.TextAlign = ContentAlignment.MiddleLeft
        contenedor.Controls.Add(lblExpediente)

        Dim chip As New EtiquetaChip()
        chip.Configurar(caso.Estado)
        chip.Location = New Point(190, 3)
        contenedor.Controls.Add(chip)

        Dim lblCategoria As New Label()
        lblCategoria.Text = _categoria
        lblCategoria.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point)
        lblCategoria.ForeColor = Tema.TextoTenue
        lblCategoria.BackColor = Color.Transparent
        lblCategoria.AutoSize = False
        lblCategoria.Size = New Size(130, 24)
        lblCategoria.Location = New Point(chip.Right + 12, 2)
        lblCategoria.TextAlign = ContentAlignment.MiddleLeft
        lblCategoria.Visible = ancho >= 420
        contenedor.Controls.Add(lblCategoria)

        pnlScroll.Contenido.Controls.Add(contenedor)
        Return y + alto + 8
    End Function

    Private Function AgregarEncabezadoSeccion(titulo As String, ancho As Integer, y As Integer,
                                              icono As IconoLinea) As Integer
        Dim contenedor As New Panel()
        contenedor.BackColor = Color.Transparent
        contenedor.Size = New Size(ancho, 24)
        contenedor.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        AddHandler contenedor.Paint, Sub(sender As Object, e As PaintEventArgs)
                                         IconosLinea.Dibujar(e.Graphics, New Rectangle(1, 5, 14, 14),
                                                             icono, Tema.VinotintoHover, 1.4F)
                                     End Sub

        Dim lbl As New Label()
        lbl.Text = titulo.ToUpper()
        lbl.Font = _fuenteSeccion
        lbl.ForeColor = Color.FromArgb(155, 0, 32)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(Math.Max(ancho - 22, 80), 22)
        lbl.Location = New Point(22, 1)
        lbl.TextAlign = ContentAlignment.MiddleLeft
        contenedor.Controls.Add(lbl)
        pnlScroll.Contenido.Controls.Add(contenedor)
        y += 28

        ' Linea separadora (crece durante la entrada del detalle)
        Dim sep As New Panel()
        sep.BackColor = Color.FromArgb(46, 46, 52)
        sep.Size = New Size(If(_animarDetalleActual, 1, ancho), 1)
        sep.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pnlScroll.Contenido.Controls.Add(sep)

        _separadoresAnimados.Add(sep)
        _anchosSeparadores.Add(ancho)

        Return y + 14
    End Function

    ' Campo en dos columnas: nombre resaltado + valor con altura calculada.
    Private Function AgregarCampo(nombre As String, valor As String, ancho As Integer, y As Integer) As Integer
        Const anchoNombre As Integer = 108
        Const separacion As Integer = 8

        Dim textoValor As String = If(String.IsNullOrWhiteSpace(valor), "Sin información disponible.", valor)
        Dim anchoValor As Integer = Math.Max(ancho - anchoNombre - separacion - 8, 120)

        Dim altoNombre As Integer = MedidorTexto.MedirAlto(nombre, _fuenteCampo, anchoNombre)
        Dim altoValor As Integer = MedidorTexto.MedirAlto(textoValor, _fuenteCuerpo, anchoValor)
        Dim alto As Integer = Math.Max(Math.Max(altoNombre, altoValor) + 10, 32)

        Dim contenedor As New Panel()
        contenedor.BackColor = Color.Transparent
        contenedor.Size = New Size(ancho, alto)
        contenedor.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)

        Dim lblNombre As New Label()
        lblNombre.Text = nombre
        lblNombre.Font = _fuenteCampo
        lblNombre.ForeColor = Color.FromArgb(155, 0, 32)
        lblNombre.BackColor = Color.Transparent
        lblNombre.AutoSize = False
        lblNombre.Size = New Size(anchoNombre, alto)
        lblNombre.Location = New Point(8, 0)
        lblNombre.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblNombre)

        Dim lblValor As New Label()
        lblValor.Text = textoValor
        lblValor.Font = _fuenteCuerpo
        lblValor.ForeColor = Color.FromArgb(222, 222, 226)
        lblValor.BackColor = Color.Transparent
        lblValor.AutoSize = False
        lblValor.Size = New Size(anchoValor, Math.Max(altoValor, 20))
        lblValor.Location = New Point(anchoNombre + separacion, 0)
        lblValor.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblValor)

        pnlScroll.Contenido.Controls.Add(contenedor)
        Return y + alto + 4
    End Function

    Private Function AgregarParrafo(texto As String, ancho As Integer, y As Integer) As Integer
        Dim contenido As String = If(String.IsNullOrWhiteSpace(texto), "Sin información disponible.", texto)
        Dim anchoTexto As Integer = Math.Max(ancho - 16, 120)
        Dim alto As Integer = Math.Max(MedidorTexto.MedirAlto(contenido, _fuenteCuerpo, anchoTexto) + 8, 34)

        Dim lbl As New Label()
        lbl.Text = contenido
        lbl.Font = _fuenteCuerpo
        lbl.ForeColor = Color.FromArgb(222, 222, 226)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(anchoTexto, alto)
        lbl.Location = New Point(pnlScroll.Padding.Left + 8, pnlScroll.Padding.Top + y)
        lbl.TextAlign = ContentAlignment.TopLeft
        pnlScroll.Contenido.Controls.Add(lbl)

        Return y + alto + 10
    End Function

    Private Function AgregarVideo(caso As CasoEnciclopedia, ancho As Integer, y As Integer) As Integer
        Dim video As VideoExpediente = caso.Video
        Dim disponible As Boolean = video IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(video.Id)

        Dim panel As New PanelVideoCaso()
        panel.Imagen = caso.Imagen
        If disponible Then
            panel.Titulo = video.Titulo
            panel.Duracion = video.Duracion
            panel.Credito = video.Credito
        Else
            panel.Titulo = "Video no disponible"
            panel.Duracion = String.Empty
            panel.Credito = "No hay un video completo disponible en YouTube."
            panel.UrlBusqueda = DatosVideos.UrlBusqueda(caso.Titulo)
        End If
        panel.Disponible = disponible
        panel.Size = New Size(ancho, PanelVideoCaso.CalcularAlto(ancho, EscalaDpi()))
        panel.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        AddHandler panel.ReproducirSolicitado, Sub() AbrirVideo(caso)
        AddHandler panel.BuscarSolicitado, Sub() AbrirBusquedaVideo(caso)
        pnlScroll.Contenido.Controls.Add(panel)

        Dim ayuda As String = If(disponible, video.Credito, "Buscar este caso en YouTube.")
        _tooltip.SetToolTip(panel, ayuda)
        Return y + panel.Height + 10
    End Function

    ' Linea de tiempo dibujada a medida para animar la línea y los puntos.
    Private Function AgregarLineaTiempo(eventos As List(Of EventoLineaTiempo), ancho As Integer, y As Integer) As Integer
        Dim linea As New ControlLineaTiempo()
        linea.Configurar(eventos, ancho)
        linea.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pnlScroll.Contenido.Controls.Add(linea)

        Return y + linea.Height + 8
    End Function

    Private Function AgregarParrafoVeredicto(caso As CasoEnciclopedia,
                                             ancho As Integer, y As Integer) As Integer
        Dim contenido As String = If(String.IsNullOrWhiteSpace(caso.Veredicto),
                                     "Sin información disponible.", caso.Veredicto)
        Dim anchoTexto As Integer = Math.Max(ancho - 132, 120)
        Dim altoTexto As Integer = MedidorTexto.MedirAlto(contenido, _fuenteCuerpo, anchoTexto)
        Dim alto As Integer = Math.Max(altoTexto + 20, 84)

        Dim pnl As New PanelVeredicto()
        pnl.Configurar(contenido, caso.Estado)
        pnl.Size = New Size(ancho, alto)
        pnl.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pnlScroll.Contenido.Controls.Add(pnl)

        Return y + alto + 12
    End Function

    ' ------------------------------------------------------------------
    ' Brillo de entrada de la cabecera
    ' ------------------------------------------------------------------

    Private Sub IniciarBrillo()
        If _diseno Then
            _progresoBrillo = 1.0
            pnlCabecera.Invalidate()
            Return
        End If

        If _brilloIniciado OrElse Not Me.Visible Then Return
        _brilloIniciado = True

        If Not SystemInformation.UIEffectsEnabled Then
            _progresoBrillo = 1.0
            pnlCabecera.Invalidate()
            Return
        End If

        _progresoBrillo = 0.0
        _animadorBrillo.Iniciar(600, 0, AddressOf Easing.EntradaSalidaCubica)
    End Sub

    Private Sub ctlCasos_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then
            IniciarBrillo()
            IniciarListaPendiente()
            IniciarDetallePendiente()
            If Not _diseno AndAlso Not Diseno.EnDiseno AndAlso
               SystemInformation.UIEffectsEnabled Then _temporizadorMapa.Start()
        Else
            _temporizadorMapa.Stop()
        End If
    End Sub

    Private Sub IniciarListaPendiente()
        If _diseno Then
            _progresoEntradaLista = 1.0
            lstCasos.Invalidate()
            Return
        End If

        If Not _entradaListaPendiente Then Return
        _entradaListaPendiente = False

        If Not SystemInformation.UIEffectsEnabled OrElse lstCasos.Items.Count = 0 Then
            _progresoEntradaLista = 1.0
            lstCasos.Invalidate()
            Return
        End If

        _progresoEntradaLista = 0.0
        _animadorEntradaLista.Iniciar(340)
    End Sub

    Private Sub IniciarDetallePendiente()
        If _diseno OrElse Not _detallePendiente Then Return
        _detallePendiente = False
        If _casoActual Is Nothing Then Return

        If _pictureActual IsNot Nothing AndAlso Not _pictureActual.IsDisposed Then
            _pictureActual.Revelar(350)
        End If

        PrepararAnimacionDetalle()
    End Sub

    Private Sub ConfigurarNavegacion()
        _navSecciones.Configurar(_secciones)
        _navSecciones.Visible = _secciones.Count > 1
        _navSecciones.Activa = 0
        UbicarNavegacion()
    End Sub

    Private Sub UbicarMiniCabecera()
        If _miniCabecera Is Nothing Then Return
        _miniCabecera.Left = 0
        _miniCabecera.Width = Math.Max(100, pnlScroll.ClientSize.Width -
                                            pnlScroll.AnchoBarraReservado - 2)
        If Not _miniCabecera.Visible Then _miniCabecera.Top = -_miniCabecera.Height
    End Sub

    Private Sub UbicarNavegacion()
        If _navSecciones Is Nothing Then Return
        _navSecciones.Left = Math.Max(0, pnlScroll.ClientSize.Width -
                                         pnlScroll.AnchoBarraReservado - _navSecciones.Width)
        _navSecciones.Top = Math.Max(8, (pnlScroll.ClientSize.Height - _navSecciones.Height) \ 2)
    End Sub

    Private Sub pnlScroll_DesplazamientoCambiado(desplazamiento As Integer,
                                                 maximo As Integer) Handles pnlScroll.DesplazamientoCambiado
        If _casoActual Is Nothing Then Return

        _miniCabecera.Progreso = If(maximo > 0, desplazamiento / CDbl(maximo), 0.0)
        _navSecciones.Progreso = _miniCabecera.Progreso
        If _btnArriba IsNot Nothing Then
            _btnArriba.Visible = desplazamiento > 260 AndAlso Not _diseno
        End If
        ActualizarSeccionActiva(desplazamiento)

        Dim mostrar As Boolean = desplazamiento > 56
        Dim destino As Integer = If(mostrar, 0, -_miniCabecera.Height)
        If Math.Abs(_miniCabecera.Top - destino) > 2 Then
            If mostrar AndAlso Not _miniCabecera.Visible Then
                _miniCabecera.Visible = True
                _miniCabecera.Top = -_miniCabecera.Height
            End If
            AnimarMiniCabecera(destino)
        End If
    End Sub

    Private Sub AnimarMiniCabecera(destino As Integer)
        _animMiniCabecera.Detener()
        _miniDesde = _miniCabecera.Top
        _miniHacia = destino

        If Not SystemInformation.UIEffectsEnabled Then
            _miniCabecera.Top = destino
            If destino < 0 Then _miniCabecera.Visible = False
            Return
        End If

        _animMiniCabecera.Iniciar(180, 0, AddressOf Easing.SalidaCubica)
    End Sub

    Private Sub AlFrameMiniCabecera(progreso As Double)
        _miniCabecera.Top = _miniDesde + CInt(Math.Round((_miniHacia - _miniDesde) * progreso))
    End Sub

    Private Sub AlFinMiniCabecera()
        _miniCabecera.Top = _miniHacia
        If _miniHacia < 0 Then _miniCabecera.Visible = False
    End Sub

    Private Sub ActualizarSeccionActiva(desplazamiento As Integer)
        If _secciones.Count = 0 Then Return

        Dim activa As Integer = 0
        For i As Integer = 0 To _secciones.Count - 1
            If desplazamiento + 70 >= _secciones(i).Y Then activa = i
        Next
        _navSecciones.Activa = activa
    End Sub

    Private Sub AlSeccionSeleccionada(indice As Integer)
        If indice < 0 OrElse indice >= _secciones.Count Then Return
        ' La mini-cabecera ocupa la parte superior del panel cuando hay scroll.
        Dim margen As Integer = _miniCabecera.Height + 10
        pnlScroll.DesplazarA(Math.Max(0, _secciones(indice).Y - margen), animar:=True)
    End Sub

    Private Sub AbrirImagen(caso As CasoEnciclopedia)
        If caso Is Nothing OrElse caso.Imagen Is Nothing Then Return

        Dim dueno As Form = Me.FindForm()
        Using frm As New frmImagen(caso.Imagen, caso.Titulo, caso.CreditoImagen)
            If dueno IsNot Nothing Then frm.Owner = dueno
            frm.AjustarAlDueno()
            If dueno IsNot Nothing Then
                frm.ShowDialog(dueno)
            Else
                frm.ShowDialog()
            End If
        End Using
    End Sub

    Private Sub AbrirVideo(caso As CasoEnciclopedia)
        If caso Is Nothing OrElse caso.Video Is Nothing OrElse
           String.IsNullOrWhiteSpace(caso.Video.Id) Then Return

        Dim dueno As Form = Me.FindForm()
        AudioEncarta.PausarMusicaParaVideo()
        Try
            Using frm As New frmVideo(caso.Video, caso.Titulo)
                If dueno IsNot Nothing Then frm.Owner = dueno
                frm.AjustarTamanoInicial()
                If dueno IsNot Nothing Then
                    frm.ShowDialog(dueno)
                Else
                    frm.ShowDialog()
                End If
            End Using
        Finally
            AudioEncarta.ReanudarMusicaDespuesDeVideo()
        End Try
    End Sub

    Private Sub AbrirBusquedaVideo(caso As CasoEnciclopedia)
        If caso Is Nothing Then Return
        Try
            Process.Start(New ProcessStartInfo(DatosVideos.UrlBusqueda(caso.Titulo)) With {
                .UseShellExecute = True
            })
        Catch
        End Try
    End Sub

    Private Sub DestelloCabecera()
        If _diseno Then
            _progresoBrillo = 1.0
            pnlCabecera.Invalidate()
            Return
        End If

        If Not SystemInformation.UIEffectsEnabled Then
            _progresoBrillo = 1.0
            pnlCabecera.Invalidate()
            Return
        End If

        _progresoBrillo = 0.0
        _animadorBrillo.Iniciar(520, 0, AddressOf Easing.EntradaSalidaCubica)
    End Sub

    Private Sub AlFrameBrillo(progreso As Double)
        _progresoBrillo = progreso
        pnlCabecera.Invalidate()
    End Sub

    Private Sub DibujarPulsoMapa(g As Graphics, x As Integer, y As Integer,
                                 ancho As Integer, alto As Integer)
        If _diseno Then Return

        Dim centroX As Integer = x + CInt(ancho * 0.52)
        Dim centroY As Integer = y + CInt(alto * 0.52)
        Dim pulso As Double = (Math.Sin(_faseMapa) + 1.0) / 2.0
        Dim radio As Integer = 2 + CInt(4 * pulso)

        Using halo As New Pen(Color.FromArgb(CInt(70 * (1.0 - pulso)), Tema.VinotintoActivo), 1.0F)
            g.DrawEllipse(halo, centroX - radio - 3, centroY - radio - 3,
                          (radio + 3) * 2, (radio + 3) * 2)
        End Using
        Using b As New SolidBrush(Tema.VinotintoActivo)
            g.FillEllipse(b, centroX - 2, centroY - 2, 5, 5)
        End Using
        Using b As New SolidBrush(Color.FromArgb(180, Tema.TextoPrincipal))
            g.FillEllipse(b, centroX - 1, centroY - 1, 2, 2)
        End Using
    End Sub

    Private Sub pnlCabecera_Paint(sender As Object, e As PaintEventArgs) Handles pnlCabecera.Paint
        Dim ancho As Integer = pnlCabecera.ClientSize.Width
        Dim alto As Integer = pnlCabecera.ClientSize.Height
        If ancho <= 0 OrElse alto <= 0 Then Return

        Using borde As New Pen(Color.FromArgb(40, Tema.Borde), 1.0F)
            e.Graphics.DrawLine(borde, 0, alto - 1, ancho, alto - 1)
        End Using

        If _mapa IsNot Nothing Then
            Dim altoMapa As Integer = 46
            Dim anchoMapa As Integer = CInt(altoMapa * _mapa.Width / CDbl(_mapa.Height))
            If anchoMapa > 120 Then
                anchoMapa = 120
                altoMapa = CInt(anchoMapa * _mapa.Height / CDbl(_mapa.Width))
            End If
            Dim xMapa As Integer = Math.Max(380, ancho - 340)
            Dim yMapa As Integer = (alto - altoMapa) \ 2
            e.Graphics.DrawImage(_mapa, New Rectangle(xMapa, yMapa,
                                                      anchoMapa, altoMapa))
            DibujarPulsoMapa(e.Graphics, xMapa, yMapa, anchoMapa, altoMapa)
        End If

        If _progresoBrillo >= 1.0 Then Return

        Dim centro As Integer = CInt(-180 + (ancho + 360) * _progresoBrillo)
        Dim puntos As Point() = {
            New Point(centro - 70, 0),
            New Point(centro + 10, 0),
            New Point(centro + 90, alto),
            New Point(centro + 10, alto)
        }

        Using b As New SolidBrush(Color.FromArgb(32, 255, 255, 255))
            e.Graphics.FillPolygon(b, puntos)
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Redimensionamiento
    ' ------------------------------------------------------------------

    ' Al cambiar el ancho (ventana o splitter) se reconstruye el detalle con
    ' el nuevo ancho para que ningun texto quede cortado.
    Private Sub pnlScroll_ClientSizeChanged(sender As Object, e As EventArgs) Handles pnlScroll.ClientSizeChanged
        AjustarMargenDetalle()
        UbicarMiniCabecera()
        UbicarNavegacion()
        UbicarBotonArriba()

        If _renderizando OrElse _casoActual Is Nothing Then Return
        If Math.Abs(CalcularAncho() - _anchoRenderizado) < 24 Then Return

        _temporizador.Stop()
        _temporizador.Start()
    End Sub

    Private Sub _temporizador_Tick(sender As Object, e As EventArgs) Handles _temporizador.Tick
        _temporizador.Stop()

        If _casoActual Is Nothing Then Return
        If Math.Abs(CalcularAncho() - _anchoRenderizado) < 24 Then Return

        RenderizarCaso(preservarScroll:=True, animar:=False)
    End Sub

    Private Sub btnVolver_Click(sender As Object, e As EventArgs) Handles btnVolver.Click
        'Notifica al formulario que lo contiene
        OnVolverSolicitado(EventArgs.Empty)
    End Sub

    Public Event VolverSolicitado As EventHandler

    Protected Overridable Sub OnVolverSolicitado(e As EventArgs)
        RaiseEvent VolverSolicitado(Me, e)
    End Sub

End Class
